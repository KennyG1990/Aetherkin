---
id: building-and-ordnance
title: Resonant Building Materials, Trophy Halls & Grounded Hunter Ordnance
category: spec
version: 2.0
status: Design Ready (VS 1.22.8+)
---

# Resonant Building Materials, Trophy Halls & Monster Hunter Ordnance

> *Creature harvests don't stop at blades and armor: turn rare dragon plates, luminous moth silk, basalt scutes, and quartz lenses into functional **homestead architecture**, **Monster Hunter Trophy Halls**, and **grounded explosive/mechanical hunter ordnance** — strictly zero player magic or spells.*

---

## Part I: Resonant Building Materials (Phase D)

All architectural blocks combine Aetherkin creature materials with authentic Vintage Story stone, glass, mortar, and timber, giving builders both extraordinary visual landmarks and tangible survival utility.

### 1. Eight Functional Architectural Suites

| Suite | Block Codes (`aetherkin:build-*`) | Core Recipe (Creature + Vanilla VS) | Visual Identity | Functional Survival Property |
|---|---|---|---|---|
| **Sovereign Jade Roofing & Arches** | `build-jadeshingle-{roof,ridge,slanted}` · `build-antlerarch-{ns,ew}` | `lung-jadescale` + `wyrm-jadeplate` + `game:slate` / `wyrm-antlercrown` + `game:ashlarblock-*` | Iridescent jade-gold scaled roof tiles; monumental curved antler hall arches | Weatherproof (zero snow accumulation on shingles); faint twilight glow (`HSV level 6`); Antler Arch anchors trophy halls |
| **Prism-Cut Amethyst Glass & Skylights** | `build-prismglass-{block,pane,skylight}` | `prism-shard` + `prism-lens` + `game:glass-quartz` + `game:ingot-brass` | Faceted amethyst-and-gold leaded glass casting soft violet-cyan floor light | **Valid Vintage Story Greenhouse Roof/Wall** (`+5 °C` crop warmth) + boosts adjacent crop/flora growth speed `+10%` during twilight |
| **Kiln-Drake Basalt Hearthbrick** | `build-hearthbrick-{block,stairs,brazier}` | `kiln-basaltplate` + `kiln-embercoal` + `game:brick-fireclay` + `game:mortar` | Dark volcanic ashlar veined with warm glowing ember mortar (`HSV level 8`) | **Radiant Winter Wall:** emits passive `+4 °C` room warmth within `5` blocks (stacks up to `+12 °C` in enclosed rooms); reduces adjacent pit-kiln firing time by `20%` |
| **Lumenmoth Silk Tapestries & Lantern Banners** | `build-lumensilk-{tapestry,banner,curtain}` | `moth-silk` + `moth-wingscale` + `moth-pollen` + `game:stick` / `game:rod-brass` | Flowing golden-ivory woven wall hangings & hanging canopy lanterns | **Zero-Fuel Warm Indoor Lighting** (`HSV level 13` warm amber-gold); suppresses indoor Drifter spawning cleanly across a `10`-block radius |
| **Mossback Living Terrarium Masonry** | `build-terrarium-{planter,wall,mossbrick}` | `moss-scute` + `moss-sporecap` + `moss-resinsap` + `game:soil-high-none` + `game:cobblestone-*` | Carved stone planter frames draped with living bioluminescent moss & tiny shelf-fungi | **Self-Sustaining Indoor Planter:** grows vanilla mushrooms, `aetherkin:canopyglowmoss`, and herbs indoors year-round regardless of winter frost |
| **Tideglass Waterproof Mortar & Reef Lanterns** | `build-tidemortar-block` · `build-reeflantern-{wall,post,submerged}` | `tide-coralfrill` + `tide-kelpgland` + `game:sand-*` + `game:lime` / `game:glass-plain` | Sea-teal coral-flecked masonry and brass-caged bioluminescent reef globes | **Submersible Lighting (`HSV level 14` underwater)** + **Damp-Proof Cellar Seal:** counts as optimal stone cellar insulation (`0.22×` food spoilage multiplier) |
| **Chronofox Ward-Pillars** | `build-wardpillar-{base,shaft,obelisk}` | `fox-chronogland` + `fox-tailplume` + `game:clearquartz` + `game:polishedrock-granite` | Slender fluted granite obelisk inlaid with glowing cyan hourglass quartz veins | **Passive Local Temporal Stabilizer:** slows Temporal Storm gear drain indoors by `50%` within `16` blocks (recharged monthly with `1× game:clearquartz`) |
| **Galewing Thermal Wind-Vanes & Sail-Awnings** | `build-windvane-manta` · `build-sailawning-manta` | `manta-membrane` + `manta-ribbon` + `manta-spur` + `game:plank-*` | Bioluminescent azure sailcloth awnings & spinning manta-tail brass weathervanes | Wind-Vane visibly rotates to live VS wind direction; Sail-Awnings cushion landings (`0` fall damage onto awning blocks) |

### 2. Trophy Mounts & Crown Record Plaques

- **Mountable Trophies (`fangforgetrophy`):** Right-click a mounted Fang & Forge plaque with any stamped Aetherkin trophy (`wyrm-antlercrown`, `wyrm-stormheart`, `prism-heartstone`, `kiln-hearthruby`, `fox-heartstone`, `moss-heartgem`, `manta-skypearl`, `tide-abysspearl`, `moth-sunmantle`).
- **Live Hunt Record Persistence (`ITreeAttribute`):** When a wild creature is carved with **[Fang & Forge](https://github.com/KennyG1990/FangAndForge)** installed, `EntityBehaviorCrownHarvest` automatically stamps `fangforgeRecordSpecies`, `fangforgeRecordScale`, `fangforgeRecordLength`, `fangforgeRecordCrown`, `fangforgeRecordHunter`, and `fangforgeRecordDay` onto the trophy item and fires `fangforge:crown-record`.

---

## Part II: Creature Elemental Attacks & Grounded Hunter Ordnance (Phase E — Zero Player Magic!)

> **Core Combat Rule:** Players **never** cast spells, wield wands/staves, or manage a mana bar. Player gear stays 100% **Monster Hunter World-style physical weapons & explosive/mechanical hunter ordnance**. Fantasy creatures themselves **do** wield natural elemental biology — breathing fire, spitting pressurized water, glowing with live embers, or unleashing storm arcs when provoked in the wild.

### 1. Live Natural Creature Elemental Retaliation (`src/AetherElementalAttacks.cs`)

| Creature | Natural Elemental Reflex (Wild & Provoked Only — Never Harms Bonded Owner) |
|---|---|
| **Kiln Drake** (`kilndrake`) | Wreathed in live forge embers; unleashes a **Forge-Fire Breath Cone** (`EnumDamageType.Fire`, `6.5` dmg) within `7.2` blocks alongside heavy melee retaliation |
| **Tidehound** (`tidehound`) | **Spits a Pressurized Water Jet** (`EnumDamageType.BluntAttack`, `4.5` dmg + strong knockback) up to `8.5` blocks |
| **Sovereign Wyrm & Aurelung** | Banks into an aerial combat orbit and fires **Tempest Storm-Lightning Breath Arcs** (`EnumDamageType.Electricity`, `9.5` / `6.5` dmg) up to `13.5` blocks |
| **Prism Wyvern** (`prismwyvern`) | Fires a **Refracted Crystal-Shard Volley** (`EnumDamageType.PiercingAttack`, `6.0` dmg) up to `11.0` blocks |

### 2. Grounded Aetherkin Hunter Ordnance (Plugged Into Fang & Forge's `ItemHunterBomb`)

Planned Phase E Aetherkin-tier explosive & mechanical hunter ordnance (pure alchemy/black-powder engineering, zero player magic):
- **Kiln-Ember Mega Blast Barrel:** Upgraded `fangforge:bomb-barrel` packed with `kiln-embercoal` + `kiln-furnacesac` for massive carapace-shattering blasts against Elder Mountain-Coilers.
- **Prism-Flare Concussive Charge:** Upgraded `fangforge:bomb-concussive` using `prism-lens` + `moth-pollen` for wider aerial grounding against high-soaring wyverns.
- **Barbed Tide-Harpoon & Snare Bolas:** Heavy mechanical capture gear crafted from `tide-tidefang`, `manta-spur`, and `moth-silk` to tether charging apex beasts without spells.
