#!/usr/bin/env python3
"""Validates Aetherkin's zero-DLL Biomes mod compatibility data (patches/biomes-compat.json and config/biomes/blockconfig/aetherkin.json)."""
from __future__ import annotations

import fnmatch
import json
from pathlib import Path

import yaml

ROOT = Path(__file__).resolve().parents[1]

# Canonical 12 biogeographic realms from Biomes (biomes:config/realms.json)
VALID_REALMS = {
    "pacific nearctic",
    "atlantic nearctic",
    "atlantic palearctic",
    "central palearctic",
    "eastern palearctic",
    "pacific palearctic",
    "pacific neotropic",
    "atlantic neotropic",
    "atlantic afrotropic",
    "eastern afrotropic",
    "australasian",
    "oceanic",
}

VALID_RIVERS = {"both", "riveronly", "noriver"}


def main() -> int:
    errors: list[str] = []

    entities = {
        p.stem: json.loads(p.read_text(encoding="utf-8-sig"))
        for p in sorted((ROOT / "assets/aetherkin/entities").glob("*.json"))
    }

    patch_path = ROOT / "assets/aetherkin/patches/biomes-compat.json"
    if not patch_path.exists():
        errors.append("Missing assets/aetherkin/patches/biomes-compat.json")
        patches = []
    else:
        patches = json.loads(patch_path.read_text(encoding="utf-8-sig"))

    patched_realms: dict[str, set[str]] = {}
    for idx, entry in enumerate(patches):
        target = entry.get("file", "")
        if not target.startswith("aetherkin:entities/") or not target.endswith(".json"):
            errors.append(f"Patch #{idx}: unexpected target '{target}'")
            continue
        code = target.removeprefix("aetherkin:entities/").removesuffix(".json")
        if code not in entities:
            errors.append(f"Patch #{idx}: entity '{code}' does not exist")
        if code in patched_realms:
            errors.append(f"Patch #{idx}: duplicate patch for '{code}'")
        if entry.get("op") != "addmerge" or entry.get("path") != "/attributes":
            errors.append(f"Patch #{idx} ({code}): expected op=addmerge path=/attributes")
        if entry.get("side") != "Server":
            errors.append(f"Patch #{idx} ({code}): expected side=Server")
        deps = entry.get("dependsOn") or []
        if not any(d.get("modid") == "biomes" for d in deps if isinstance(d, dict)):
            errors.append(f"Patch #{idx} ({code}): missing dependsOn modid='biomes'")
        realms = (entry.get("value") or {}).get("biorealm")
        if not isinstance(realms, list) or not realms:
            errors.append(f"Patch #{idx} ({code}): missing non-empty biorealm array")
            continue
        bad = [r for r in realms if r not in VALID_REALMS]
        if bad:
            errors.append(f"Patch #{idx} ({code}): invalid realm(s) {bad}")
        if len(realms) != len(set(realms)):
            errors.append(f"Patch #{idx} ({code}): duplicate realm entries")
        patched_realms[code] = set(realms)

    for code in sorted(entities.keys() - patched_realms.keys()):
        errors.append(f"Entity '{code}' missing from biomes-compat.json")

    # Verify adult/young family parity using compendium/nature/*.md
    for f in sorted((ROOT / "compendium/nature").glob("*.md")):
        if f.stem == "README":
            continue
        head = f.read_text(encoding="utf-8").split("---\n", 2)[1]
        d = yaml.safe_load(head)
        members = list(d.get("adult") or []) + list(d.get("young") or [])
        ref = patched_realms.get(members[0]) if members else None
        for m in members[1:]:
            if patched_realms.get(m) != ref:
                errors.append(f"Family '{d['id']}': '{m}' realms differ from '{members[0]}'")

    # Verify every canonical realm has at least 4 species families
    realm_species_count = {r: 0 for r in VALID_REALMS}
    for realms in patched_realms.values():
        for r in realms:
            if r in realm_species_count:
                realm_species_count[r] += 1
    for r, cnt in sorted(realm_species_count.items()):
        if cnt < 6:
            errors.append(f"Realm '{r}' has too few mapped species ({cnt} < 6)")

    # Validate flora blockconfig
    blockcfg_path = ROOT / "assets/aetherkin/config/biomes/blockconfig/aetherkin.json"
    if not blockcfg_path.exists():
        errors.append("Missing assets/aetherkin/config/biomes/blockconfig/aetherkin.json")
        bp_map = {}
    else:
        bp_data = json.loads(blockcfg_path.read_text(encoding="utf-8-sig"))
        bp_map = bp_data.get("BlockPatches") or {}
        for pattern, cfg in bp_map.items():
            realms = cfg.get("biorealm")
            if not isinstance(realms, list) or not realms:
                errors.append(f"BlockPatches['{pattern}']: missing biorealm array")
                continue
            bad = [r for r in realms if r not in VALID_REALMS]
            if bad:
                errors.append(f"BlockPatches['{pattern}']: invalid realm(s) {bad}")
            river = str(cfg.get("bioriver", "both")).lower()
            if river not in VALID_RIVERS:
                errors.append(f"BlockPatches['{pattern}']: invalid bioriver '{river}'")

    # Ensure every actual blockpatch in worldgen/blockpatches/aetherflora.json matches a blockconfig pattern
    flora_realms_union: set[str] = set()
    for cfg in bp_map.values():
        flora_realms_union.update(cfg.get("biorealm") or [])

    wg_path = ROOT / "assets/aetherkin/worldgen/blockpatches/aetherflora.json"
    wg_patches = json.loads(wg_path.read_text(encoding="utf-8-sig"))
    for idx, patch in enumerate(wg_patches):
        for full_code in patch.get("blockCodes") or []:
            path_part = full_code.split(":", 1)[-1]
            if not any(fnmatch.fnmatchcase(path_part, pat) for pat in bp_map):
                errors.append(f"Worldgen blockpatch #{idx} '{full_code}' has no matching key in blockconfig/aetherkin.json")

    for r in sorted(VALID_REALMS - flora_realms_union):
        errors.append(f"Realm '{r}' has no mapped Aetherkin flora")

    for code, realms in sorted(patched_realms.items()):
        if not (realms & flora_realms_union):
            errors.append(f"Species '{code}' shares no realms with any Aetherkin flora")

    for err in errors:
        print("BIOMES_ERR:", err)
    if not errors:
        print(
            f"BIOMES_OK: {len(patched_realms)} species patched, {len(bp_map)} flora blockconfig rules, "
            f"all {len(VALID_REALMS)} realms covered (min {min(realm_species_count.values())}, max {max(realm_species_count.values())} species/realm)"
        )
    return 1 if errors else 0


if __name__ == "__main__":
    raise SystemExit(main())
