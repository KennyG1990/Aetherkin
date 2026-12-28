#!/usr/bin/env python3
"""Syncs compendium/**/*.md into a cloned GitHub Wiki directory (.wiki.git).

- Maps modular compendium files to clean, flat GitHub Wiki page names (Home, World-Lore, Chronofox, etc.).
- Strips YAML frontmatter so GitHub Wiki renders clean pages with zero raw metadata blocks.
- Rewrites relative compendium Markdown links into native GitHub Wiki page links.
- Injects curated artwork/render/screenshot banners (hosted on main branch raw URL) at the top of pages.
- Generates _Sidebar.md and _Footer.md for Wikipedia-style navigation across every wiki page.

Usage:
    python tools/sync_wiki.py <path-to-cloned-Aetherkin.wiki>
"""
from __future__ import annotations

import re
import sys
from pathlib import Path

REPO = "KennyG1990/Aetherkin"
RAW_BASE = f"https://raw.githubusercontent.com/{REPO}/main/docs/media"
WIKI_BASE = f"https://github.com/{REPO}/wiki"

ROOT = Path(__file__).resolve().parent.parent
COMPENDIUM = ROOT / "compendium"

PAGE_MAP: dict[str, tuple[str, str | None]] = {
    "INDEX.md": (
        "Home",
        f"![Aetherkin Hero Banner]({RAW_BASE}/aetherkin-banner.jpg)\n",
    ),
    "WORLD_LORE.md": (
        "World-Lore",
        f"![Aetherkin World Key Art]({RAW_BASE}/concept-world-key-art.jpg)\n",
    ),
    "SOCIETY_INTEGRATION.md": (
        "Society-Integration",
        f"![Aetherkin Hero Banner]({RAW_BASE}/aetherkin-banner.jpg)\n",
    ),
    "templates/FAUNA_TEMPLATE.md": ("Fauna-Template", None),
    "templates/FLORA_TEMPLATE.md": ("Flora-Template", None),
    # --- Stage III Ancient Colossus (1) ---
    "fauna/sovereign-wyrm.md": (
        "Sovereign-Wyrm",
        f"| Great Elder Sovereign Wyrm (14 Segments · 8 Legs · 3.91× Live!) | Mountain-Coiler Sky View |\n|---|---|\n"
        f"| ![Great Elder Sovereign Wyrm]({RAW_BASE}/ingame-elder-sovereignwyrm.png) | ![Sovereign Wyrm In-Game]({RAW_BASE}/ingame-sovereignwyrm.png) |\n",
    ),
    # --- Stage II Adults & Sky Mounts (14) ---
    "fauna/chronofox.md": (
        "Chronofox",
        f"| In-Game (VS 1.22 Natural Spawn) | 3D Model Render |\n|---|---|\n"
        f"| ![Chronofox In-Game]({RAW_BASE}/ingame-chronofox.png) | ![Chronofox 3D Render]({RAW_BASE}/render-chronofox.png) |\n",
    ),
    "fauna/galewing-manta.md": (
        "Galewing-Manta",
        f"| In-Game (VS 1.22 Natural Spawn) | 3D Model Render |\n|---|---|\n"
        f"| ![Galewing Manta In-Game]({RAW_BASE}/ingame-galewingmanta.png) | ![Galewing Manta 3D Render]({RAW_BASE}/render-galewingmanta.png) |\n",
    ),
    "fauna/aurelung.md": (
        "Aurelung",
        f"| In-Game (VS 1.22 Natural Spawn) | 3D Model Render |\n|---|---|\n"
        f"| ![Aurelung In-Game]({RAW_BASE}/ingame-aurelung.png) | ![Aurelung 3D Render]({RAW_BASE}/render-aurelung.png) |\n",
    ),
    "fauna/prism-wyvern.md": (
        "Prism-Wyvern",
        f"| In-Game (VS 1.22 Natural Spawn) | 3D Model Render |\n|---|---|\n"
        f"| ![Prism Wyvern In-Game]({RAW_BASE}/ingame-prismwyvern.png) | ![Prism Wyvern 3D Render]({RAW_BASE}/render-prismwyvern.png) |\n",
    ),
    "fauna/lumenmoth.md": (
        "Lumenmoth",
        f"| In-Game (VS 1.22 Natural Spawn) | 3D Model Render |\n|---|---|\n"
        f"| ![Lumenmoth In-Game]({RAW_BASE}/ingame-lumenmoth.png) | ![Lumenmoth 3D Render]({RAW_BASE}/render-lumenmoth.png) |\n",
    ),
    "fauna/kiln-drake.md": (
        "Kiln-Drake",
        f"| In-Game (VS 1.22 Natural Spawn) | 3D Model Render |\n|---|---|\n"
        f"| ![Kiln Drake In-Game]({RAW_BASE}/ingame-kilndrake.png) | ![Kiln Drake 3D Render]({RAW_BASE}/render-kilndrake.png) |\n",
    ),
    "fauna/tidehound.md": (
        "Tidehound",
        f"| In-Game (VS 1.22 Natural Spawn) | 3D Model Render |\n|---|---|\n"
        f"| ![Tidehound In-Game]({RAW_BASE}/ingame-tidehound.png) | ![Tidehound 3D Render]({RAW_BASE}/render-tidehound.png) |\n",
    ),
    "fauna/mossback.md": (
        "Mossback",
        f"| In-Game (VS 1.22 Natural Spawn) | 3D Model Render |\n|---|---|\n"
        f"| ![Mossback In-Game]({RAW_BASE}/ingame-mossback.png) | ![Mossback 3D Render]({RAW_BASE}/render-mossback.png) |\n",
    ),
    "fauna/glacier-strigid.md": (
        "Glacier-Strigid",
        f"| Concept Art | 3D Model Render |\n|---|---|\n"
        f"| ![Glacier Strigid Concept]({RAW_BASE}/concept-wave3-tundra.jpg) | ![Glacier Strigid 3D Render]({RAW_BASE}/render-glacierstrigid.png) |\n",
    ),
    "fauna/quartzback.md": (
        "Quartzback",
        f"| Concept Art | 3D Model Render |\n|---|---|\n"
        f"| ![Quartzback Concept]({RAW_BASE}/concept-wave3-cavern.jpg) | ![Quartzback 3D Render]({RAW_BASE}/render-quartzback.png) |\n",
    ),
    "fauna/boreal-dragon.md": (
        "Boreal-Dragon",
        f"| Concept Art (Alpine Blizzard) | 3D Model Render |\n|---|---|\n"
        f"| ![Boreal Dragon Concept]({RAW_BASE}/concept-wave4-frost.jpg) | ![Boreal Dragon 3D Render]({RAW_BASE}/render-borealdragon.png) |\n",
    ),
    "fauna/sirocco-drake.md": (
        "Sirocco-Drake",
        f"| Concept Art (Desert Sandstorm) | 3D Model Render |\n|---|---|\n"
        f"| ![Sirocco Drake Concept]({RAW_BASE}/concept-wave4-desert.jpg) | ![Sirocco Drake 3D Render]({RAW_BASE}/render-siroccodrake.png) |\n",
    ),
    "fauna/tempest-leviathan.md": (
        "Tempest-Leviathan",
        f"| Concept Art (Coastal Monsoon) | 3D Model Render |\n|---|---|\n"
        f"| ![Tempest Leviathan Concept]({RAW_BASE}/concept-wave5-ocean.jpg) | ![Tempest Leviathan 3D Render]({RAW_BASE}/render-tempestleviathan.png) |\n",
    ),
    "fauna/bogstalker.md": (
        "Bogstalker",
        f"| Concept Art (Misty Peat Bog) | 3D Model Render |\n|---|---|\n"
        f"| ![Bogstalker Concept]({RAW_BASE}/concept-wave5-bog.jpg) | ![Bogstalker 3D Render]({RAW_BASE}/render-bogstalker.png) |\n",
    ),
    "fauna/pyroclast-wyvern.md": (
        "Pyroclast-Wyvern",
        f"![Pyroclast Wyvern & Cinder Whelp Concept Art]({RAW_BASE}/concept-wave6-pyroclast.jpg)\n",
    ),
    "fauna/canopy-stag-drake.md": (
        "Canopy-Stag-Drake",
        f"![Canopy Stag-Drake & Bramble Kit Concept Art]({RAW_BASE}/concept-wave6-canopy.jpg)\n",
    ),
    # --- Stage I Juveniles (14) ---
    "fauna/glimmerkit.md": (
        "Glimmerkit",
        f"| 3D Model Render | Twilight Bioluminescence |\n|---|---|\n"
        f"| ![Glimmerkit 3D Render]({RAW_BASE}/render-glimmerkit.png) | ![Twilight Glow]({RAW_BASE}/render-twilight-glow.png) |\n",
    ),
    "fauna/cloudling.md": (
        "Cloudling",
        f"| In-Game (VS 1.22 Natural Spawn) | 3D Model Render |\n|---|---|\n"
        f"| ![Cloudling In-Game]({RAW_BASE}/ingame-cloudling.png) | ![Cloudling 3D Render]({RAW_BASE}/render-cloudling.png) |\n",
    ),
    "fauna/quartz-hatchling.md": (
        "Quartz-Hatchling",
        f"| In-Game (VS 1.22 Natural Spawn) | 3D Model Render |\n|---|---|\n"
        f"| ![Quartz Hatchling In-Game]({RAW_BASE}/ingame-quartzhatchling.png) | ![Quartz Hatchling 3D Render]({RAW_BASE}/render-quartzhatchling.png) |\n",
    ),
    "fauna/cinder-newt.md": (
        "Cinder-Newt",
        f"| In-Game (VS 1.22 Natural Spawn) | 3D Model Render |\n|---|---|\n"
        f"| ![Cinder Newt In-Game]({RAW_BASE}/ingame-cindernewt.png) | ![Cinder Newt 3D Render]({RAW_BASE}/render-cindernewt.png) |\n",
    ),
    "fauna/silkgrub.md": (
        "Silkgrub",
        f"| 3D Model Render | Concept Art |\n|---|---|\n"
        f"| ![Silkgrub 3D Render]({RAW_BASE}/render-silkgrub.png) | ![Sky Mounts Concept]({RAW_BASE}/concept-sky-mounts.jpg) |\n",
    ),
    "fauna/drift-ray.md": (
        "Drift-Ray",
        f"| In-Game (VS 1.22 Natural Spawn) | 3D Model Render |\n|---|---|\n"
        f"| ![Drift Ray In-Game]({RAW_BASE}/ingame-driftray.png) | ![Drift Ray 3D Render]({RAW_BASE}/render-driftray.png) |\n",
    ),
    "fauna/kelp-pup.md": (
        "Kelp-Pup",
        f"| In-Game (VS 1.22 Natural Spawn) | 3D Model Render |\n|---|---|\n"
        f"| ![Kelp Pup In-Game]({RAW_BASE}/ingame-kelppup.png) | ![Kelp Pup 3D Render]({RAW_BASE}/render-kelppup.png) |\n",
    ),
    "fauna/pebble-shell.md": (
        "Pebble-Shell",
        f"| In-Game (VS 1.22 Natural Spawn) | 3D Model Render |\n|---|---|\n"
        f"| ![Pebble Shell In-Game]({RAW_BASE}/ingame-pebbleshell.png) | ![Pebble Shell 3D Render]({RAW_BASE}/render-pebbleshell.png) |\n",
    ),
    "fauna/rime-owlet.md": (
        "Rime-Owlet",
        f"| 3D Model Render | Wave 3 Twilight Glow |\n|---|---|\n"
        f"| ![Rime Owlet 3D Render]({RAW_BASE}/render-rimeowlet.png) | ![Wave 3 Twilight Glow]({RAW_BASE}/render-wave3-twilight.png) |\n",
    ),
    "fauna/geode-kit.md": (
        "Geode-Kit",
        f"| 3D Model Render | Wave 3 Twilight Glow |\n|---|---|\n"
        f"| ![Geode Kit 3D Render]({RAW_BASE}/render-geodekit.png) | ![Wave 3 Twilight Glow]({RAW_BASE}/render-wave3-twilight.png) |\n",
    ),
    "fauna/frostling.md": (
        "Frostling",
        f"| 3D Model Render | Wave 4 Twilight Glow |\n|---|---|\n"
        f"| ![Frostling 3D Render]({RAW_BASE}/render-frostling.png) | ![Wave 4 Twilight Glow]({RAW_BASE}/render-wave4-twilight.png) |\n",
    ),
    "fauna/dune-skink.md": (
        "Dune-Skink",
        f"| 3D Model Render | Wave 4 Twilight Glow |\n|---|---|\n"
        f"| ![Dune Skink 3D Render]({RAW_BASE}/render-duneskink.png) | ![Wave 4 Twilight Glow]({RAW_BASE}/render-wave4-twilight.png) |\n",
    ),
    "fauna/tide-newt.md": (
        "Tide-Newt",
        f"| 3D Model Render | Wave 5 Twilight Glow |\n|---|---|\n"
        f"| ![Tide Newt 3D Render]({RAW_BASE}/render-tidenewt.png) | ![Wave 5 Twilight Glow]({RAW_BASE}/render-wave5-twilight.png) |\n",
    ),
    "fauna/mireling.md": (
        "Mireling",
        f"| 3D Model Render | Wave 5 Twilight Glow |\n|---|---|\n"
        f"| ![Mireling 3D Render]({RAW_BASE}/render-mireling.png) | ![Wave 5 Twilight Glow]({RAW_BASE}/render-wave5-twilight.png) |\n",
    ),
    "fauna/cinder-whelp.md": (
        "Cinder-Whelp",
        f"![Pyroclast Wyvern & Cinder Whelp Concept Art]({RAW_BASE}/concept-wave6-pyroclast.jpg)\n",
    ),
    "fauna/bramble-kit.md": (
        "Bramble-Kit",
        f"![Canopy Stag-Drake & Bramble Kit Concept Art]({RAW_BASE}/concept-wave6-canopy.jpg)\n",
    ),
    # --- Herbarium (5 Symbiotic Flora) ---
    "flora/aetherbloom.md": (
        "Aetherbloom",
        f"![Companion Forest Concept]({RAW_BASE}/concept-companions.jpg)\n",
    ),
    "flora/tideglass-kelp.md": (
        "Tideglass-Kelp",
        f"![Sky & Coastal Concept]({RAW_BASE}/concept-sky-mounts.jpg)\n",
    ),
    "flora/canopy-glowmoss.md": (
        "Canopy-Glowmoss",
        f"![Wave 2 Twilight Glow]({RAW_BASE}/render-wave2-twilight.png)\n",
    ),
    "flora/cinderwort.md": (
        "Cinderwort",
        f"![Kiln Drake Concept]({RAW_BASE}/concept-dragons.jpg)\n",
    ),
    "flora/cloudspire-reed.md": (
        "Cloudspire-Reed",
        f"![Aurelung Highland Concept]({RAW_BASE}/concept-aurelung.jpg)\n",
    ),
}

BASENAME_TO_WIKI: dict[str, str] = {
    Path(rel).name: wiki_stem for rel, (wiki_stem, _) in PAGE_MAP.items()
}


def strip_frontmatter(text: str) -> str:
    if text.startswith("---\n"):
        end = text.find("\n---\n", 4)
        if end != -1:
            return text[end + 5 :].lstrip("\n")
    return text


def rewrite_links(text: str) -> str:
    def repl(match: re.Match[str]) -> str:
        label, target = match.group(1), match.group(2)
        if target.startswith(("http://", "https://", "#")):
            return match.group(0)
        path_part, anchor = (target.split("#", 1) + [""])[:2]
        basename = Path(path_part).name
        if basename in BASENAME_TO_WIKI:
            wiki_page = BASENAME_TO_WIKI[basename]
            suffix = f"#{anchor}" if anchor else ""
            return f"[{label}]({WIKI_BASE}/{wiki_page}{suffix})"
        return match.group(0)

    return re.sub(r"\[([^\]]+)\]\(([^)]+)\)", repl, text)


def insert_banner_after_h1(text: str, banner: str) -> str:
    lines = text.splitlines(keepends=True)
    for i, line in enumerate(lines):
        if line.startswith("# "):
            j = i + 1
            while j < len(lines) and (lines[j].strip() == "" or lines[j].startswith(">")):
                j += 1
            lines.insert(j, "\n" + banner + "\n")
            return "".join(lines)
    return banner + "\n" + text


def build_sidebar() -> str:
    return f"""[![Aetherkin]({RAW_BASE}/aetherkin-emblem.png)]({WIKI_BASE}/Home)

### Aetherkin Encyclopedia
- **[Home & Registry]({WIKI_BASE}/Home)**
- **[World Lore]({WIKI_BASE}/World-Lore)**
- **[Kin & Craft Integration]({WIKI_BASE}/Society-Integration)**

### Ancient Colossus (Stage III)
- **[Sovereign Wyrm]({WIKI_BASE}/Sovereign-Wyrm)** *(Mountain-Coiler)*

### Sky Mounts (Stage II)
- **[Aurelung]({WIKI_BASE}/Aurelung)** ← [Cloudling]({WIKI_BASE}/Cloudling)
- **[Tempest Leviathan]({WIKI_BASE}/Tempest-Leviathan)** ← [Tide Newt]({WIKI_BASE}/Tide-Newt)
- **[Boreal Dragon]({WIKI_BASE}/Boreal-Dragon)** ← [Frostling]({WIKI_BASE}/Frostling)
- **[Sirocco Drake]({WIKI_BASE}/Sirocco-Drake)** ← [Dune Skink]({WIKI_BASE}/Dune-Skink)
- **[Prism Wyvern]({WIKI_BASE}/Prism-Wyvern)** ← [Quartz Hatchling]({WIKI_BASE}/Quartz-Hatchling)
- **[Galewing Manta]({WIKI_BASE}/Galewing-Manta)** ← [Drift Ray]({WIKI_BASE}/Drift-Ray)
- **[Lumenmoth]({WIKI_BASE}/Lumenmoth)** ← [Silkgrub]({WIKI_BASE}/Silkgrub)
- **[Glacier Strigid]({WIKI_BASE}/Glacier-Strigid)** ← [Rime Owlet]({WIKI_BASE}/Rime-Owlet)
- **[Pyroclast Wyvern]({WIKI_BASE}/Pyroclast-Wyvern)** ← [Cinder Whelp]({WIKI_BASE}/Cinder-Whelp)
- **[Canopy Stag-Drake]({WIKI_BASE}/Canopy-Stag-Drake)** ← [Bramble Kit]({WIKI_BASE}/Bramble-Kit)

### Companions & Guardians (Stage II)
- **[Chronofox]({WIKI_BASE}/Chronofox)** ← [Glimmerkit]({WIKI_BASE}/Glimmerkit)
- **[Kiln Drake]({WIKI_BASE}/Kiln-Drake)** ← [Cinder Newt]({WIKI_BASE}/Cinder-Newt)
- **[Tidehound]({WIKI_BASE}/Tidehound)** ← [Kelp Pup]({WIKI_BASE}/Kelp-Pup)
- **[Mossback]({WIKI_BASE}/Mossback)** ← [Pebble Shell]({WIKI_BASE}/Pebble-Shell)
- **[Quartzback]({WIKI_BASE}/Quartzback)** ← [Geode Kit]({WIKI_BASE}/Geode-Kit)
- **[Bogstalker]({WIKI_BASE}/Bogstalker)** ← [Mireling]({WIKI_BASE}/Mireling)

### Herbarium (Flora)
- **[Aetherbloom]({WIKI_BASE}/Aetherbloom)** *(Temporal)*
- **[Tideglass Kelp]({WIKI_BASE}/Tideglass-Kelp)** *(Zephyr / Tidal)*
- **[Canopy Glowmoss]({WIKI_BASE}/Canopy-Glowmoss)** *(Lumen / Sylvan)*
- **[Cinderwort]({WIKI_BASE}/Cinderwort)** *(Pyroclastic)*
- **[Cloudspire Reed]({WIKI_BASE}/Cloudspire-Reed)** *(Zephyr / Storm)*

### Standards & Repo
- **[Fauna Template]({WIKI_BASE}/Fauna-Template)** · **[Flora Template]({WIKI_BASE}/Flora-Template)**
- **[Source Code](https://github.com/{REPO})** · **[North Star](https://github.com/{REPO}/blob/main/docs/NORTH-STAR.md)**
"""


def build_footer() -> str:
    return (
        f"*Aetherkin Natural History & Resonance Compendium — synced from "
        f"[`compendium/`](https://github.com/{REPO}/tree/main/compendium) in [`{REPO}`](https://github.com/{REPO}).*\n"
    )


def main() -> int:
    if len(sys.argv) != 2:
        print("Usage: python tools/sync_wiki.py <wiki_checkout_dir>", file=sys.stderr)
        return 2

    wiki_dir = Path(sys.argv[1]).resolve()
    if not wiki_dir.is_dir():
        print(f"Wiki directory does not exist: {wiki_dir}", file=sys.stderr)
        return 1

    written = 0
    for rel, (wiki_stem, banner) in PAGE_MAP.items():
        src = COMPENDIUM / rel
        if not src.is_file():
            print(f"Missing compendium source: {src}", file=sys.stderr)
            return 1
        body = strip_frontmatter(src.read_text(encoding="utf-8"))
        body = rewrite_links(body)
        if banner:
            body = insert_banner_after_h1(body, banner)
        dest = wiki_dir / f"{wiki_stem}.md"
        dest.write_text(body.rstrip() + "\n", encoding="utf-8", newline="\n")
        written += 1

    (wiki_dir / "_Sidebar.md").write_text(build_sidebar(), encoding="utf-8", newline="\n")
    (wiki_dir / "_Footer.md").write_text(build_footer(), encoding="utf-8", newline="\n")
    print(f"WIKI_SYNCED: {written} encyclopedia pages + _Sidebar.md + _Footer.md -> {wiki_dir}")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
