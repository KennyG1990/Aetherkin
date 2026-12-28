# Aetherkin (`vs-aetherkin`)

**Original fantasy creatures, Resonance Prism bonding, organic Ascension, fluid procedural animation, and rideable flying mounts for Vintage Story `1.22+`.**

> **Browse the Encyclopedia:** Read the full Bestiary, World Lore, Taming & Breeding Guides, and Flora Herbarium on the **[Aetherkin GitHub Wiki](https://github.com/KennyG1990/vs-aetherkin/wiki)** (mirrored from [`compendium/`](compendium/INDEX.md)).

![Aetherkin World Key Art](docs/media/concept-world-key-art.jpg)

---

## Live Prototype Features (`v0.1.0`)

All three prototype creatures are built with native Vintage Story cuboid JSON shapes, hand-crafted painterly `128×128` pixel atlases, native per-face `"glow"` bioluminescence, and **natural worldgen + runtime spawning** (no spawn commands required):

| Creature | Mod ID | Role | Wiki Entry |
|---|---|---|---|
| **Glimmerkit** | `aetherkin:glimmerkit` | Stage I juvenile spirit-fox starter with oversized ears, lantern tail & ambient sparkles | [Glimmerkit](https://github.com/KennyG1990/vs-aetherkin/wiki/Glimmerkit) |
| **Chronofox** | `aetherkin:chronofox` | Stage II twin-tailed temporal spirit fox with antique brass/quartz collar & cyan motes | [Chronofox](https://github.com/KennyG1990/vs-aetherkin/wiki/Chronofox) |
| **Galewing Manta** | `aetherkin:galewingmanta` | Rideable 3D-flying bioluminescent sky-manta with 3-segment wings, sky-raft saddle & hanging brass lantern | [Galewing Manta](https://github.com/KennyG1990/vs-aetherkin/wiki/Galewing-Manta) |

### In-Game Live Captures (VS `1.22.7` Standard Survival — Natural Wild Spawns)

| Chronofox (Natural Meadow) | Uphill Slope Alignment & Glimmerkit | Galewing Manta (Soaring Overhead) |
|---|---|---|
| ![Chronofox in-game](docs/media/ingame-chronofox.png) | ![Chronofox slope alignment](docs/media/ingame-glimmerkit.png) | ![Galewing Manta in-game](docs/media/ingame-galewingmanta.png) |

---

## 5-Layer Procedural Animation Rig (`src/AetherProceduralRig.cs`)

Zero-Harmony, reusable `IHeadController` rig driving Vintage Story's per-bone `ElementPose.degOffX/Y/Z` every client render frame:

1. **Context-Aware Flow Bridges:** Animations respond to the previous animation (`Run → PlantStop → Idle`, `Sit → StandUp → Walk`, `Fly → AirbrakeFlare → Hover`) with stride phase-syncing between `walk` and `run`.
2. **Per-Bone Pose Inertialization:** Critically damped residual springs eliminate snap/pop across state transitions.
3. **Velocity-Driven Spine, Banking & Gaze:** Quadrupeds curve their spine into turns and smoothly track nearby players; flyers bank inward into turns (up to `32°`), pitch with climb/dive, and dynamically sweep/cup 3-segment wings.
4. **2nd-Order Cascading Spring Chains:** Multi-segment physics lag on twin tails, single lantern tail, independent ear micro-flicks, collar medallion sway, and the Manta's hanging brass pendulum lantern.
5. **Terrain-Slope Alignment:** Fore/aft ground sampling pitches quadrupeds smoothly uphill and downhill.

---

## Bestiary & Flora/Fauna Encyclopedia

The mod's lore, creature ecology, taming rituals, breeding/Ascension specs, and symbiotic flora live cleanly in modular Markdown under [`compendium/`](compendium/INDEX.md) and publish directly to the **[GitHub Wiki](https://github.com/KennyG1990/vs-aetherkin/wiki)**:

- **[World Lore — The Resonance Awakening](https://github.com/KennyG1990/vs-aetherkin/wiki/World-Lore)**
- **Standardized Schemas:** [Fauna Template](https://github.com/KennyG1990/vs-aetherkin/wiki/Fauna-Template) · [Flora Template](https://github.com/KennyG1990/vs-aetherkin/wiki/Flora-Template)
- **Fauna:** [Glimmerkit](https://github.com/KennyG1990/vs-aetherkin/wiki/Glimmerkit) · [Chronofox](https://github.com/KennyG1990/vs-aetherkin/wiki/Chronofox) · [Galewing Manta](https://github.com/KennyG1990/vs-aetherkin/wiki/Galewing-Manta)
- **Symbiotic Flora:** [Aetherbloom](https://github.com/KennyG1990/vs-aetherkin/wiki/Aetherbloom) · [Tideglass Kelp](https://github.com/KennyG1990/vs-aetherkin/wiki/Tideglass-Kelp)

---

## Building & Development

### Requirements
- Vintage Story `1.22.0+` (defaults to `$(APPDATA)\Vintagestory`, or pass `-p:VsInstallDir=...`)
- .NET SDK (targets `net10.0`)
- Python 3 + Pillow *(optional, only to regenerate shapes/textures via `tools/build_creatures.py`)*

### Build

```powershell
dotnet build Aetherkin.csproj
```

### Regenerate Shapes & Painterly Textures

```powershell
python tools/build_creatures.py
```

### Flying Mount Controls (Galewing Manta)
- **Mount:** Right-click a Galewing Manta
- **Steer:** `W / A / S / D` (`Sprint` for `1.45×` boost)
- **Altitude:** `Space` to ascend · `Shift` or `Ctrl` to descend

---

## Project Direction & Governance

- [North Star](docs/NORTH-STAR.md) — Product vision, pillars, non-goals, and milestones.
- Project tracking lives on the repository's linked GitHub Project board (`.github/agent-board.json`).
