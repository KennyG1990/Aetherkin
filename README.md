<div align="center">

# AETHERKIN

### Original fantasy companions, Resonance Prism bonding, and rideable sky-mounts.<br>Grounded in Vintage Story's geology, seasons, and twilight skies.

![Aetherkin Hero Banner](docs/media/aetherkin-banner.jpg)

**[Bestiary & Flora Wiki](https://github.com/KennyG1990/Aetherkin/wiki)** · **[World Lore](https://github.com/KennyG1990/Aetherkin/wiki/World-Lore)** · **[Creatures](#live-creatures)** · **[Procedural Animation](#procedural-animation)** · **[Build & Play](#build--play)**

</div>

---

Every creature and plant in **Aetherkin** belongs to a shared ecological web shaped by **Latent Temporal Resonance** — never random spawns, never modern Pokéballs, and never stiff floating statues.

<p align="center">
  <img src="docs/media/aetherkin-emblem.png" alt="Aetherkin Mod Emblem" width="260" />
</p>

## Live Creatures (`v0.1.0`)

All three prototype creatures are built with native Vintage Story cuboid JSON shapes, painterly `128×128` pixel atlases, native per-face `"glow"` bioluminescence, and **natural worldgen + runtime spawning** (no spawn commands required):

| Creature | Mod ID | Role | Encyclopedia |
|---|---|---|---|
| **Glimmerkit** | `aetherkin:glimmerkit` | Stage I juvenile spirit-fox starter with oversized ears, glowing lantern tail & aqua sparkles | [Wiki Entry](https://github.com/KennyG1990/Aetherkin/wiki/Glimmerkit) |
| **Chronofox** | `aetherkin:chronofox` | Stage II twin-tailed temporal spirit fox with antique brass/quartz collar & cyan motes | [Wiki Entry](https://github.com/KennyG1990/Aetherkin/wiki/Chronofox) |
| **Galewing Manta** | `aetherkin:galewingmanta` | Rideable 3D-flying bioluminescent sky-manta with 3-segment wings, sky-raft saddle & hanging brass lantern | [Wiki Entry](https://github.com/KennyG1990/Aetherkin/wiki/Galewing-Manta) |

### Captured Live in Vintage Story `1.22.7` (Natural Wild Spawns)

| Chronofox in Misty Meadow | Uphill Terrain Alignment & Glimmerkit | Galewing Manta Gliding Overhead |
|---|---|---|
| ![Chronofox in-game](docs/media/ingame-chronofox.png) | ![Chronofox climbing slope](docs/media/ingame-glimmerkit.png) | ![Galewing Manta soaring](docs/media/ingame-galewingmanta.png) |

---

## Bestiary & Flora Encyclopedia (GitHub Wiki)

Browse the full Wikipedia-style field guide on the **[Aetherkin GitHub Wiki](https://github.com/KennyG1990/Aetherkin/wiki)** (mirrored from modular Markdown in [`compendium/`](compendium/INDEX.md)):

- **[Home & Master Registry](https://github.com/KennyG1990/Aetherkin/wiki/Home)**
- **[World Lore — The Resonance Awakening](https://github.com/KennyG1990/Aetherkin/wiki/World-Lore)**
- **Fauna (Bestiary):** [Glimmerkit](https://github.com/KennyG1990/Aetherkin/wiki/Glimmerkit) · [Chronofox](https://github.com/KennyG1990/Aetherkin/wiki/Chronofox) · [Galewing Manta](https://github.com/KennyG1990/Aetherkin/wiki/Galewing-Manta)
- **Flora (Herbarium):** [Aetherbloom](https://github.com/KennyG1990/Aetherkin/wiki/Aetherbloom) · [Tideglass Kelp](https://github.com/KennyG1990/Aetherkin/wiki/Tideglass-Kelp)
- **Standardized Entry Schemas:** [Fauna Template](https://github.com/KennyG1990/Aetherkin/wiki/Fauna-Template) · [Flora Template](https://github.com/KennyG1990/Aetherkin/wiki/Flora-Template)

---

## Procedural Animation

[`src/AetherProceduralRig.cs`](src/AetherProceduralRig.cs) layers a reusable, zero-Harmony **5-layer procedural rig** onto Vintage Story's native `IHeadController` hook every client render frame:

1. **Context-Aware Flow Bridges:** Animations respond to the previous state (`Run → PlantStop → Idle`, `Sit → StandUp → Walk`, `Fly → AirbrakeFlare → Hover`) with stride phase-syncing between `walk` and `run`.
2. **Per-Bone Pose Inertialization:** Critically damped residual springs eliminate transition pops across every driven bone.
3. **Velocity-Driven Spine, Banking & Gaze:** Quadrupeds curve into turns and smoothly track approaching players; flyers bank inward up to `32°`, pitch with climb/dive, and dynamically flex 3-segment wings.
4. **Cascading 2nd-Order Spring Chains:** Organic lag on twin tails, single lantern tail, independent ear micro-flicks, collar medallion sway, and the Manta's hanging brass pendulum lantern.
5. **Terrain-Slope Alignment:** Fore/aft ground height sampling pitches quadrupeds smoothly uphill and downhill.

---

## Build & Play

### Requirements
- Vintage Story `1.22.0+` (defaults to `$(APPDATA)\Vintagestory`, or pass `-p:VsInstallDir=...`)
- .NET SDK (`net10.0`)
- Python 3 + Pillow *(optional, to regenerate shapes/textures or sync the Wiki)*

### Commands

```powershell
# Compile the mod
dotnet build AetherkinMod.csproj

# Regenerate cuboid shapes & 128x128 painterly atlases
python tools/build_creatures.py

# Sync compendium/ -> cloned Aetherkin.wiki repository
python tools/sync_wiki.py path/to/Aetherkin.wiki
```

### Galewing Manta Flight Controls
- **Mount:** Right-click a Galewing Manta
- **Steer:** `W / A / S / D` (`Sprint` for `1.45×` boost)
- **Altitude:** `Space` to ascend · `Shift` or `Ctrl` to descend

---

## Direction & Tracking

- [North Star](docs/NORTH-STAR.md) — Product vision, design pillars, non-goals, and roadmap milestones.
- Work tracking lives on the repository's linked GitHub Project board (`.github/agent-board.json`).
