#!/usr/bin/env python3
"""Direct ElevenLabs Sound Generation & Vintage Story 1.22.8 Ogg Vorbis Pipeline.

Generates multi-mood Aetherkin creature vocalizations (10 families x 5 moods) and
Fang & Forge combat/ordnance SFX directly via ElevenLabs' Sound Generation API
(`POST https://api.elevenlabs.io/v1/sound-generation`, `eleven_text_to_sound_v2`),
auto-transcodes returned MP3 audio via `ffmpeg` to Vintage Story's exact mono
44.1 kHz Ogg Vorbis format with leading silence trim and loudness normalization,
and can synchronize `assets/aetherkin/config/aetherkin/vocalizations.json` for
every `.ogg` present on disk.

Zero third-party Python dependencies (standard library only). Zero hardcoded
local machine paths. Requires `ELEVENLABS_API_KEY` only when generating audio
(not required for `--dry-run` or `--sync-vocalizations`).
"""

from __future__ import annotations

import argparse
import json
import os
import shutil
import subprocess
import sys
import tempfile
import time
import urllib.error
import urllib.parse
import urllib.request
from pathlib import Path
from typing import Any


SCRIPT_DIR = Path(__file__).resolve().parent
AETHERKIN_ROOT = SCRIPT_DIR.parent
DEFAULT_MANIFEST = SCRIPT_DIR / "sfx_manifest.json"
VOCALIZATIONS_REL = Path("assets/aetherkin/config/aetherkin/vocalizations.json")
MOOD_KEYS = ("angry", "sad", "happy", "mating", "random")
ELEVENLABS_URL = "https://api.elevenlabs.io/v1/sound-generation"


def resolve_fangforge_root(cli_override: str | None) -> Path:
    if cli_override:
        return Path(cli_override).expanduser().resolve()
    env_dir = os.environ.get("FANGFORGE_DIR", "").strip()
    if env_dir:
        return Path(env_dir).expanduser().resolve()
    return (AETHERKIN_ROOT.parent / "FangAndForge").resolve()


def load_manifest(path: Path) -> dict[str, Any]:
    with path.open("r", encoding="utf-8") as fh:
        data = json.load(fh)
    if not isinstance(data, dict) or not isinstance(data.get("clips"), list):
        raise ValueError(f"Invalid manifest structure in {path.name}: expected top-level 'clips' list.")
    return data


def target_root_for(target: str, fangforge_root: Path) -> Path:
    if target == "aetherkin":
        return AETHERKIN_ROOT
    if target == "fangforge":
        return fangforge_root
    raise ValueError(f"Unknown clip target '{target}' (expected 'aetherkin' or 'fangforge').")


def resolve_clip_path(clip: dict[str, Any], fangforge_root: Path) -> Path:
    rel = Path(clip["relative_path"])
    if rel.is_absolute():
        raise ValueError(f"Clip '{clip.get('id')}' has an absolute relative_path; paths must be repo-relative.")
    return target_root_for(clip["target"], fangforge_root) / rel


def display_rel_path(clip: dict[str, Any]) -> str:
    prefix = "Aetherkin" if clip["target"] == "aetherkin" else "FangAndForge"
    return f"{prefix}/{clip['relative_path']}"


def filter_clips(
    clips: list[dict[str, Any]],
    target: str,
    family: str | None,
    mood: str | None,
    only_ids: set[str] | None,
) -> list[dict[str, Any]]:
    result: list[dict[str, Any]] = []
    for clip in clips:
        if target != "all" and clip.get("target") != target:
            continue
        if family and clip.get("family") != family:
            continue
        if mood and clip.get("mood") != mood:
            continue
        if only_ids and clip.get("id") not in only_ids:
            continue
        result.append(clip)
    return result


def estimate_clip_credits(clip: dict[str, Any], credits_per_sec: float) -> int:
    duration = float(clip.get("duration_seconds", 2.0))
    return max(1, round(duration * credits_per_sec))


def call_elevenlabs_sound_generation(
    api_key: str,
    endpoint: str,
    output_format: str,
    model_id: str,
    clip: dict[str, Any],
    max_retries: int = 3,
) -> bytes:
    query = urllib.parse.urlencode({"output_format": output_format})
    url = f"{endpoint}?{query}"
    payload = {
        "text": clip["prompt"],
        "duration_seconds": float(clip.get("duration_seconds", 2.0)),
        "prompt_influence": float(clip.get("prompt_influence", 0.55)),
        "model_id": model_id,
    }
    body = json.dumps(payload).encode("utf-8")
    headers = {
        "xi-api-key": api_key,
        "Content-Type": "application/json",
        "Accept": "audio/mpeg",
        "User-Agent": "Aetherkin-SFX-Pipeline/1.0",
    }

    last_err: Exception | None = None
    for attempt in range(1, max_retries + 1):
        req = urllib.request.Request(url, data=body, headers=headers, method="POST")
        try:
            with urllib.request.urlopen(req, timeout=90) as resp:
                audio = resp.read()
                if not audio:
                    raise RuntimeError("ElevenLabs API returned an empty audio payload.")
                return audio
        except urllib.error.HTTPError as exc:
            err_body = exc.read().decode("utf-8", errors="replace")[:300]
            last_err = RuntimeError(f"HTTP {exc.code} from ElevenLabs: {err_body}")
            if exc.code in (429, 500, 502, 503, 504) and attempt < max_retries:
                wait_s = 2.0 * attempt
                print(f"  [retry {attempt}/{max_retries}] HTTP {exc.code}, sleeping {wait_s:.0f}s...", file=sys.stderr)
                time.sleep(wait_s)
                continue
            raise last_err from exc
        except urllib.error.URLError as exc:
            last_err = RuntimeError(f"Network error contacting ElevenLabs: {exc.reason}")
            if attempt < max_retries:
                wait_s = 2.0 * attempt
                print(f"  [retry {attempt}/{max_retries}] Network error, sleeping {wait_s:.0f}s...", file=sys.stderr)
                time.sleep(wait_s)
                continue
            raise last_err from exc

    raise last_err or RuntimeError("ElevenLabs request failed.")


def transcode_mp3_to_vs_ogg(
    mp3_bytes: bytes,
    out_ogg: Path,
    transcode_profile: dict[str, Any],
) -> None:
    ffmpeg = shutil.which("ffmpeg")
    if not ffmpeg:
        raise RuntimeError("ffmpeg not found on PATH. Install ffmpeg to transcode MP3 -> Vintage Story .ogg.")

    audio_filter = transcode_profile.get(
        "audio_filter",
        "silenceremove=start_periods=1:start_duration=0:start_threshold=-45dB,loudnorm=I=-16:TP=-1.5:LRA=11",
    )
    channels = str(transcode_profile.get("channels", 1))
    sample_rate = str(transcode_profile.get("sample_rate", 44100))
    codec = str(transcode_profile.get("codec", "libvorbis"))
    quality = str(transcode_profile.get("quality", 5))

    with tempfile.TemporaryDirectory(prefix="aetherkin_sfx_") as tmpdir:
        tmp_mp3 = Path(tmpdir) / "source.mp3"
        tmp_ogg = Path(tmpdir) / "output.ogg"
        tmp_mp3.write_bytes(mp3_bytes)

        cmd = [
            ffmpeg,
            "-y",
            "-hide_banner",
            "-loglevel",
            "error",
            "-i",
            str(tmp_mp3),
            "-af",
            audio_filter,
            "-ac",
            channels,
            "-ar",
            sample_rate,
            "-c:a",
            codec,
            "-q:a",
            quality,
            str(tmp_ogg),
        ]
        proc = subprocess.run(cmd, capture_output=True, text=True, check=False)
        if proc.returncode != 0:
            raise RuntimeError(f"ffmpeg transcode failed ({proc.returncode}): {proc.stderr.strip()}")
        if not tmp_ogg.exists() or tmp_ogg.stat().st_size == 0:
            raise RuntimeError("ffmpeg produced an empty .ogg file.")

        out_ogg.parent.mkdir(parents=True, exist_ok=True)
        shutil.move(str(tmp_ogg), str(out_ogg))


def sync_vocalizations_config(
    manifest: dict[str, Any],
    fangforge_root: Path,
    dry_run: bool = False,
) -> tuple[int, int]:
    """Updates assets/aetherkin/config/aetherkin/vocalizations.json for every existing .ogg on disk.

    Preserves existing vanilla `game:` fallbacks for any mood whose custom `.ogg` has not yet been
    generated on disk so partial runs never break live audio.
    """
    vocal_path = AETHERKIN_ROOT / VOCALIZATIONS_REL
    if not vocal_path.exists():
        raise FileNotFoundError(f"Vocalizations config not found: {VOCALIZATIONS_REL.as_posix()}")

    with vocal_path.open("r", encoding="utf-8") as fh:
        cfg = json.load(fh)

    families_cfg: dict[str, Any] = cfg.get("families", {})
    by_family_mood: dict[tuple[str, str], list[str]] = {}

    for clip in manifest["clips"]:
        if clip.get("target") != "aetherkin":
            continue
        fam = clip.get("family")
        mood = clip.get("mood")
        if not fam or mood not in MOOD_KEYS:
            continue
        ogg_path = resolve_clip_path(clip, fangforge_root)
        if ogg_path.exists():
            asset_loc = clip["asset_location"]
            by_family_mood.setdefault((fam, mood), [])
            if asset_loc not in by_family_mood[(fam, mood)]:
                by_family_mood[(fam, mood)].append(asset_loc)

    slots_wired = 0
    slots_changed = 0

    for fam, fam_entry in families_cfg.items():
        for mood in MOOD_KEYS:
            disk_assets = by_family_mood.get((fam, mood), [])
            if not disk_assets:
                continue
            slots_wired += 1
            # Prefer dedicated vocalization clips first, keeping any additional on-disk family clip (e.g. pilot storm/fire).
            ordered = sorted(
                disk_assets,
                key=lambda a: (0 if "/vocal/" in a else 1, a),
            )
            if fam_entry.get(mood) != ordered:
                fam_entry[mood] = ordered
                slots_changed += 1

        # Wire kin `contact` call-and-response to custom `random` (plus `happy` if present) once on disk.
        contact_assets: list[str] = []
        for src_mood in ("random", "happy"):
            for asset in by_family_mood.get((fam, src_mood), []):
                if "/vocal/" in asset and asset not in contact_assets:
                    contact_assets.append(asset)
        if contact_assets:
            slots_wired += 1
            if fam_entry.get("contact") != contact_assets:
                fam_entry["contact"] = contact_assets
                slots_changed += 1

    action = "Would update" if dry_run else "Updated"
    if not dry_run and slots_changed > 0:
        with vocal_path.open("w", encoding="utf-8", newline="\n") as fh:
            json.dump(cfg, fh, indent=2)
            fh.write("\n")

    print(
        f"[sync-vocalizations] {action} {VOCALIZATIONS_REL.as_posix()}: "
        f"{slots_wired} mood slot(s) backed by on-disk .ogg files ({slots_changed} slot(s) changed)."
    )
    return slots_wired, slots_changed


def build_parser() -> argparse.ArgumentParser:
    parser = argparse.ArgumentParser(
        description="Direct ElevenLabs sound-generation & Vintage Story 1.22.8 Ogg Vorbis SFX pipeline."
    )
    parser.add_argument(
        "--manifest",
        type=Path,
        default=DEFAULT_MANIFEST,
        help="Path to sfx_manifest.json (defaults to adjacent tools/sfx_manifest.json).",
    )
    parser.add_argument(
        "--fangforge-dir",
        type=str,
        default=None,
        help="Optional path to sibling FangAndForge repository (or set FANGFORGE_DIR env var).",
    )
    parser.add_argument(
        "--target",
        choices=("aetherkin", "fangforge", "all"),
        default="all",
        help="Filter clips by mod target (default: all).",
    )
    parser.add_argument(
        "--family",
        type=str,
        default=None,
        help="Filter Aetherkin vocalizations by family id (e.g. zephyr-lungidae).",
    )
    parser.add_argument(
        "--mood",
        choices=MOOD_KEYS,
        default=None,
        help="Optional filter by vocalization mood.",
    )
    parser.add_argument(
        "--only",
        nargs="+",
        default=None,
        help="Optional list of specific clip IDs to process.",
    )
    parser.add_argument(
        "--limit",
        type=int,
        default=None,
        help="Maximum number of pending clips to generate in this run.",
    )
    parser.add_argument(
        "--overwrite",
        action="store_true",
        help="Regenerate clips even if target .ogg already exists or status is 'wired'.",
    )
    parser.add_argument(
        "--dry-run",
        action="store_true",
        help="Print planned clips, target .ogg paths, and estimated ElevenLabs credits without calling the API.",
    )
    parser.add_argument(
        "--sync-vocalizations",
        action="store_true",
        help="Sync assets/aetherkin/config/aetherkin/vocalizations.json to every .ogg present on disk.",
    )
    return parser


def main(argv: list[str] | None = None) -> int:
    parser = build_parser()
    args = parser.parse_args(argv)

    manifest_path = args.manifest.expanduser().resolve()
    manifest = load_manifest(manifest_path)
    fangforge_root = resolve_fangforge_root(args.fangforge_dir)

    all_clips: list[dict[str, Any]] = manifest["clips"]
    known_families = sorted({c["family"] for c in all_clips if c.get("family")})
    if args.family and args.family not in known_families:
        print(
            f"Error: unknown family '{args.family}'. Known families: {', '.join(known_families)}",
            file=sys.stderr,
        )
        return 2

    only_ids = set(args.only) if args.only else None
    selected = filter_clips(all_clips, args.target, args.family, args.mood, only_ids)
    credits_per_sec = float(manifest.get("estimated_credits_per_second", 40))

    to_generate: list[dict[str, Any]] = []
    skipped_wired: list[dict[str, Any]] = []
    skipped_existing: list[dict[str, Any]] = []

    for clip in selected:
        out_path = resolve_clip_path(clip, fangforge_root)
        is_wired = clip.get("status") == "wired"
        exists = out_path.exists()
        if not args.overwrite and (exists or is_wired):
            if is_wired:
                skipped_wired.append(clip)
            else:
                skipped_existing.append(clip)
            continue
        to_generate.append(clip)

    if args.limit is not None:
        if args.limit < 0:
            print("Error: --limit must be >= 0.", file=sys.stderr)
            return 2
        to_generate = to_generate[: args.limit]

    total_sec = sum(float(c.get("duration_seconds", 2.0)) for c in to_generate)
    total_credits = sum(estimate_clip_credits(c, credits_per_sec) for c in to_generate)
    endpoint = str(manifest.get("endpoint", ELEVENLABS_URL))
    model_id = str(manifest.get("model_id", "eleven_text_to_sound_v2"))
    output_format = str(manifest.get("output_format", "mp3_44100_128"))
    transcode_profile = manifest.get("transcode_profile", {})

    print(
        f"ElevenLabs SFX Pipeline | model={model_id} | matched={len(selected)} | "
        f"generate={len(to_generate)} | skip_wired={len(skipped_wired)} | skip_existing={len(skipped_existing)}"
    )

    if args.dry_run:
        if skipped_wired:
            print("\nSkipped (already wired; pass --overwrite to regenerate):")
            for clip in skipped_wired:
                exists_tag = "exists" if resolve_clip_path(clip, fangforge_root).exists() else "missing"
                print(f"  [SKIP wired/{exists_tag}] {clip['id']:32s} -> {display_rel_path(clip)}")
        if skipped_existing:
            print("\nSkipped (already on disk; pass --overwrite to regenerate):")
            for clip in skipped_existing:
                print(f"  [SKIP exists]       {clip['id']:32s} -> {display_rel_path(clip)}")
        if to_generate:
            print("\nPlanned generations:")
            for idx, clip in enumerate(to_generate, 1):
                dur = float(clip.get("duration_seconds", 2.0))
                cr = estimate_clip_credits(clip, credits_per_sec)
                print(
                    f"  [{idx:02d}/{len(to_generate):02d}] {clip['id']:32s} "
                    f"({dur:3.1f}s, ~{cr:3d} cr) -> {display_rel_path(clip)}"
                )
        else:
            print("\nNo clips queued for generation.")

        ffmpeg_state = "found" if shutil.which("ffmpeg") else "MISSING (install ffmpeg before generating)"
        key_state = "set" if os.environ.get("ELEVENLABS_API_KEY", "").strip() else "not set"
        print(
            f"\nDry-run summary: {len(to_generate)} clip(s), {total_sec:.1f}s audio, "
            f"~{total_credits:,} estimated ElevenLabs credits (@ {credits_per_sec:.0f} cr/s)."
        )
        print(f"Environment check: ffmpeg={ffmpeg_state} | ELEVENLABS_API_KEY={key_state}")
        if args.sync_vocalizations:
            sync_vocalizations_config(manifest, fangforge_root, dry_run=True)
        return 0

    if to_generate:
        api_key = os.environ.get("ELEVENLABS_API_KEY", "").strip()
        if not api_key:
            print(
                "Error: ELEVENLABS_API_KEY environment variable is not set. "
                "Export ELEVENLABS_API_KEY or run with --dry-run.",
                file=sys.stderr,
            )
            return 1
        if not shutil.which("ffmpeg"):
            print("Error: ffmpeg not found on PATH. Install ffmpeg to transcode to .ogg.", file=sys.stderr)
            return 1

        generated = 0
        for idx, clip in enumerate(to_generate, 1):
            out_path = resolve_clip_path(clip, fangforge_root)
            dur = float(clip.get("duration_seconds", 2.0))
            print(f"[{idx:02d}/{len(to_generate):02d}] Generating {clip['id']} ({dur:.1f}s) -> {display_rel_path(clip)}")
            mp3_bytes = call_elevenlabs_sound_generation(
                api_key=api_key,
                endpoint=endpoint,
                output_format=output_format,
                model_id=model_id,
                clip=clip,
            )
            transcode_mp3_to_vs_ogg(mp3_bytes, out_path, transcode_profile)
            kb = out_path.stat().st_size / 1024.0
            print(f"  [OK] Wrote {display_rel_path(clip)} ({kb:.1f} KiB, mono 44.1kHz Ogg Vorbis)")
            generated += 1

        print(f"\nCompleted {generated}/{len(to_generate)} sound clip(s).")
    else:
        print("All selected clips already exist or are marked wired. Nothing to generate.")

    if args.sync_vocalizations:
        sync_vocalizations_config(manifest, fangforge_root, dry_run=False)

    return 0


if __name__ == "__main__":
    raise SystemExit(main())
