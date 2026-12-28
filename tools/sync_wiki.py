#!/usr/bin/env python3
"""Syncs compendium/**/*.md into a cloned GitHub Wiki directory (.wiki.git).

- Maps modular compendium files to clean, flat GitHub Wiki page names (Home, World-Lore, Chronofox, etc.).
- Strips YAML frontmatter so GitHub Wiki renders clean pages with zero raw metadata blocks.
- Rewrites relative compendium Markdown links into native GitHub Wiki page links.
- Injects curated artwork/screenshot banners (hosted on main branch raw URL) at the top of pages.
- Generates _Sidebar.md and _Footer.md for Wikipedia-style navigation across every wiki page.

Usage:
    python tools/sync_wiki.py <path-to-cloned-vs-aetherkin.wiki>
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

# Map compendium relative path -> (Wiki page stem, optional banner markdown inserted under H1)
PAGE_MAP: dict[str, tuple[str, str | None]] = {
    "INDEX.md": (
        "Home",
        f"![Aetherkin Hero Banner]({RAW_BASE}/aetherkin-banner.jpg)\n",
    ),
    "WORLD_LORE.md": (
        "World-Lore",
        f"![Aetherkin World Key Art]({RAW_BASE}/concept-world-key-art.jpg)\n",
    ),
    "templates/FAUNA_TEMPLATE.md": ("Fauna-Template", None),
    "templates/FLORA_TEMPLATE.md": ("Flora-Template", None),
    "fauna/chronofox.md": (
        "Chronofox",
        f"| In-Game (VS 1.22 Natural Spawn) | 3D Model Render |\n|---|---|\n"
        f"| ![Chronofox In-Game]({RAW_BASE}/ingame-chronofox.png) | ![Chronofox 3D Render]({RAW_BASE}/render-chronofox.png) |\n",
    ),
    "fauna/glimmerkit.md": (
        "Glimmerkit",
        f"| 3D Model Render | Twilight Bioluminescence |\n|---|---|\n"
        f"| ![Glimmerkit 3D Render]({RAW_BASE}/render-glimmerkit.png) | ![Twilight Glow]({RAW_BASE}/render-twilight-glow.png) |\n",
    ),
    "fauna/galewing-manta.md": (
        "Galewing-Manta",
        f"| In-Game (VS 1.22 Natural Spawn) | 3D Model Render |\n|---|---|\n"
        f"| ![Galewing Manta In-Game]({RAW_BASE}/ingame-galewingmanta.png) | ![Galewing Manta 3D Render]({RAW_BASE}/render-galewingmanta.png) |\n",
    ),
    "flora/aetherbloom.md": (
        "Aetherbloom",
        f"![Companion Forest Concept]({RAW_BASE}/concept-companions.jpg)\n",
    ),
    "flora/tideglass-kelp.md": (
        "Tideglass-Kelp",
        f"![Sky & Coastal Concept]({RAW_BASE}/concept-sky-mounts.jpg)\n",
    ),
}

# Link stem lookup from basename -> GitHub Wiki page stem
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
            # Insert right after H1 (and optional blockquote epigraph directly beneath H1)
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

### Bestiary (Fauna)
- **[Glimmerkit]({WIKI_BASE}/Glimmerkit)** *(Stage I)*
- **[Chronofox]({WIKI_BASE}/Chronofox)** *(Stage II)*
- **[Galewing Manta]({WIKI_BASE}/Galewing-Manta)** *(Sky Mount)*

### Herbarium (Flora)
- **[Aetherbloom]({WIKI_BASE}/Aetherbloom)** *(Temporal)*
- **[Tideglass Kelp]({WIKI_BASE}/Tideglass-Kelp)** *(Zephyr / Tidal)*

### Encyclopedia Standards
- **[Fauna Entry Template]({WIKI_BASE}/Fauna-Template)**
- **[Flora Entry Template]({WIKI_BASE}/Flora-Template)**

### Repository
- **[Source Code & Releases](https://github.com/{REPO})**
- **[North Star](https://github.com/{REPO}/blob/main/docs/NORTH-STAR.md)**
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
