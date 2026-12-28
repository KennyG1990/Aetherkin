<div align="center">

# AETHERKIN

### Original fantasy companions, Resonance Prism bonding, and rideable sky-mounts.<br>Grounded in Vintage Story's geology, seasons, twilight skies — and optionally plugged into **Kin & Craft**.

![Aetherkin Hero Banner](docs/media/aetherkin-banner.jpg)

**[Bestiary & Flora Wiki](https://github.com/KennyG1990/Aetherkin/wiki)** · **[World Lore](https://github.com/KennyG1990/Aetherkin/wiki/World-Lore)** · **[Kin & Craft Bridge](https://github.com/KennyG1990/Aetherkin/wiki/Society-Integration)** · **[16 Creatures](#live-creatures-16-species--8-complete-families)** · **[Build & Play](#build--play)**

</div>

---

Every creature and plant in **Aetherkin** belongs to a shared ecological web shaped by **Latent Temporal Resonance** — never random spawns, never modern Pokéballs, and never stiff floating statues.

<p align="center">
  <img src="docs/media/aetherkin-emblem.png" alt="Aetherkin Mod Emblem" width="260" />
</p>

## Live Creatures (16 Species · 8 Complete Families)

All sixteen creatures (8 Stage I juveniles + 8 Stage II adults, including 4 rideable flying mounts) use native Vintage Story `1.22` cuboid JSON shapes, painterly `128×128` pixel atlases, native per-face `"glow"` bioluminescence, **natural worldgen + runtime + family companion spawning** (zero spawn commands), and tailored 5-layer `AetherProceduralRig` profiles:

| Family | Stage I (Juvenile) | Stage II (Adult) | Affinity | Role |
|---|---|---|---|---|
| **Temporal Vulpinidae** | [Glimmerkit](https://github.com/KennyG1990/Aetherkin/wiki/Glimmerkit) | [Chronofox](https://github.com/KennyG1990/Aetherkin/wiki/Chronofox) | Temporal / Quartz | Twilight scout & rift-calm partner |
| **Zephyr Lungidae** | [Cloudling](https://github.com/KennyG1990/Aetherkin/wiki/Cloudling) | [Aurelung](https://github.com/KennyG1990/Aetherkin/wiki/Aurelung) | Zephyr / Storm | **Rideable Eastern sky-serpent** |
| **Quartz Draconidae** | [Quartz Hatchling](https://github.com/KennyG1990/Aetherkin/wiki/Quartz-Hatchling) | [Prism Wyvern](https://github.com/KennyG1990/Aetherkin/wiki/Prism-Wyvern) | Temporal / Quartz | **Rideable crystalline wyvern** |
| **Zephyr Mobulidae** | [Drift Ray](https://github.com/KennyG1990/Aetherkin/wiki/Drift-Ray) | [Galewing Manta](https://github.com/KennyG1990/Aetherkin/wiki/Galewing-Manta) | Zephyr / Coastal | **Rideable cargo sky-manta** |
| **Sylvan Saturniidae** | [Silkgrub](https://github.com/KennyG1990/Aetherkin/wiki/Silkgrub) | [Lumenmoth](https://github.com/KennyG1990/Aetherkin/wiki/Lumenmoth) | Lumen / Sylvan | **Rideable canopy glider** |
| **Pyroclastic Draconidae** | [Cinder Newt](https://github.com/KennyG1990/Aetherkin/wiki/Cinder-Newt) | [Kiln Drake](https://github.com/KennyG1990/Aetherkin/wiki/Kiln-Drake) | Pyroclastic / Kiln | Heavy armored forge-drake guard |
| **Haline Canidae** | [Kelp Pup](https://github.com/KennyG1990/Aetherkin/wiki/Kelp-Pup) | [Tidehound](https://github.com/KennyG1990/Aetherkin/wiki/Tidehound) | Tidal / Haline | Amphibious coastal tracker |
| **Sylvan Testudinidae** | [Pebble Shell](https://github.com/KennyG1990/Aetherkin/wiki/Pebble-Shell) | [Mossback](https://github.com/KennyG1990/Aetherkin/wiki/Mossback) | Lumen / Sylvan | Living-garden pack tortoise |

### Twilight Showcases (Stage II Roster & Stage I Juveniles)

| Stage II Adults & Sky Mounts | Stage I Juveniles |
|---|---|
| ![Stage II Twilight Bioluminescence](docs/media/render-wave2-twilight.png) | ![Stage I Juveniles Twilight](docs/media/render-juveniles-twilight.png) |

| Aurelung (Natural Sky Spawn) | Prism Wyvern (Soaring in Rain) | Lumenmoth (Canopy Glider) |
|---|---|---|
| ![Aurelung in-game](docs/media/ingame-aurelung.png) | ![Prism Wyvern in-game](docs/media/ingame-prismwyvern.png) | ![Lumenmoth in-game](docs/media/ingame-lumenmoth.png) |
| Chronofox (Natural Meadow) | Tidehound (Woodland Clearing) | Mossback (Forest Pond) |
| ![Chronofox in-game](docs/media/ingame-chronofox.png) | ![Tidehound in-game](docs/media/ingame-tidehound.png) | ![Mossback in-game](docs/media/ingame-mossback.png) |

---

## Kin & Craft + Society Sim Plug-In Integration

**Aetherkin** runs 100% standalone, and **automatically plugs into [Kin & Craft](https://github.com/KennyG1990/kin-and-craft) (`villagersample`) + Society Sim** whenever both mods are enabled (zero hard DLL dependency):

- **Linked Mods Registration (`config/villagerlink.json`):** Appears natively on Kin & Craft's Linked Mods UI and obeys its admin on/off switch (`villagers.off`).
- **New Villager Profession — Prism Wright (`config/villagertrades/prismwright.json`):** Society Sim villagers adopt the **Prism Wright** trade (`skill: glass`), crafting real **Copper & Brass Resonance Prisms**, **Temporal Brass Collars**, and **Tideglass Sky-Harnesses** in village workshops, stocking town chests, and remembering their craft in Society Sim conversations.
- **Village Sighting & Sanctuary Bridge (`src/AetherSocietyBridge.cs`):** Monitors Aetherkin roaming within `48` blocks of living villages, keeps wild high-flyers soaring respectfully above rooftops, and publishes throttled `aetherkin:village-sighting` events + `api.ObjectCache["aetherkin.society.snapshot"]`.

Read the full integration specification on the **[Society Integration Wiki Page](https://github.com/KennyG1990/Aetherkin/wiki/Society-Integration)**.

---

## Procedural Animation (`src/AetherProceduralRig.cs`)

Zero-Harmony, reusable `IHeadController` rig driving Vintage Story's per-bone `ElementPose.degOffX/Y/Z` every client render frame across all 16 species:

1. **Context-Aware Flow Bridges:** `Run → PlantStop → Idle`, `Sit → StandUp → Walk`, `Fly → AirbrakeFlare → Hover`, plus `walk ↔ run` stride phase-syncing.
2. **Per-Bone Pose Inertialization:** Critically damped residual springs eliminate transition pops across every driven bone.
3. **Velocity-Driven Spine, Banking & Gaze:** Quadrupeds curve into turns and smoothly track approaching players; flyers bank inward up to `36°`, pitch with climb/dive, turn their heads into maneuvers, and flex multi-segment wings dynamically.
4. **Cascading 2nd-Order Spring Chains:** Organic lag on 5-link Aurelung serpentine tails, Chronofox twin tails, golden dragon whiskers, Lumenmoth & Silkgrub antennae, coral ear-frills, and the Manta's hanging brass pendulum lantern.
5. **Terrain-Slope Alignment:** Fore/aft ground height sampling pitches quadrupeds smoothly uphill and downhill.

---

## Bestiary & Flora Encyclopedia (25-Page GitHub Wiki)

Browse all **25 encyclopedia pages** on the **[Aetherkin GitHub Wiki](https://github.com/KennyG1990/Aetherkin/wiki)** (mirrored from [`compendium/`](compendium/INDEX.md)):

- **[Home & Master Registry](https://github.com/KennyG1990/Aetherkin/wiki/Home)** · **[World Lore](https://github.com/KennyG1990/Aetherkin/wiki/World-Lore)** · **[Kin & Craft Integration](https://github.com/KennyG1990/Aetherkin/wiki/Society-Integration)**
- **16 Fauna Entries** (all 8 Stage I juveniles + all 8 Stage II adults)
- **5 Symbiotic Flora Entries** ([Aetherbloom](https://github.com/KennyG1990/Aetherkin/wiki/Aetherbloom), [Tideglass Kelp](https://github.com/KennyG1990/Aetherkin/wiki/Tideglass-Kelp), [Canopy Glowmoss](https://github.com/KennyG1990/Aetherkin/wiki/Canopy-Glowmoss), [Cinderwort](https://github.com/KennyG1990/Aetherkin/wiki/Cinderwort), [Cloudspire Reed](https://github.com/KennyG1990/Aetherkin/wiki/Cloudspire-Reed))
- **Standardized Entry Schemas:** [Fauna Template](https://github.com/KennyG1990/Aetherkin/wiki/Fauna-Template) · [Flora Template](https://github.com/KennyG1990/Aetherkin/wiki/Flora-Template)

---

## Build & Play

```powershell
# Compile the mod
dotnet build AetherkinMod.csproj

# Regenerate all 16 cuboid shapes, painterly atlases & item icons
python tools/build_creatures.py

# Sync compendium/ -> cloned Aetherkin.wiki repository
python tools/sync_wiki.py path/to/Aetherkin.wiki
```

### Flying Mount Controls (Aurelung · Prism Wyvern · Galewing Manta · Lumenmoth)
- **Mount:** Right-click any Stage II flying mount
- **Steer:** `W / A / S / D` (`Sprint` for `1.45×` boost)
- **Altitude:** `Space` to ascend · `Shift` or `Ctrl` to descend

---

## Direction & Tracking

- [North Star](docs/NORTH-STAR.md) — Product vision, design pillars, non-goals, and roadmap milestones.
- Work tracking lives on the repository's linked GitHub Project board (`.github/agent-board.json`).
