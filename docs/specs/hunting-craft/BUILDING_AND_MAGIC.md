---
id: building-and-magic
title: Resonant Building Materials, Trophy Halls & Five-Affinity Resonance Magic
category: spec
version: 1.0
status: Design Ready (VS 1.22+)
---

# Resonant Building Materials & Resonance Magic / Infusion

> *Creature harvests don't stop at combat gear: turn rare dragon plates, luminous moth silk, basalt scutes, and quartz lenses into functional **homestead architecture**, **Monster Hunter Trophy Halls**, and lore-grounded **Resonance Magic** with zero generic mana bars.*

---

## Part I: Resonant Building Materials (Phase D)

All architectural blocks combine Aetherkin creature materials with authentic Vintage Story stone, glass, mortar, and timber, giving builders both extraordinary visual landmarks and tangible survival utility.

### 1. Eight Functional Architectural Suites

| Suite | Block Codes (`aetherkin:build-*`) | Core Recipe (Creature + Vanilla VS) | Visual Identity | Functional Survival Property |
|---|---|---|---|---|
| **Sovereign Jade Roofing & Arches** | `build-jadeshingle-{roof,ridge,slanted}` · `build-antlerarch-{ns,ew}` | `lung-jadescale` + `wyrm-jadeplate` + `game:slate` / `wyrm-antlercrown` + `game:ashlarblock-*` | Iridescent jade-gold scaled roof tiles; monumental curved antler hall arches | Weatherproof (zero snow accumulation on shingles); faint twilight glow (`HSV level 6`); Antler Arch boosts indoor sanctuary aesthetics |
| **Prism-Cut Amethyst Glass & Skylights** | `build-prismglass-{block,pane,skylight}` | `prism-shardscale` + `prism-lens` + `game:glass-quartz` + `game:ingot-brass` | Faceted amethyst-and-gold leaded glass casting soft violet-cyan floor light | **Valid Vintage Story Greenhouse Roof/Wall** (`+5 °C` crop warmth) + boosts adjacent crop/flora growth speed `+10%` during twilight |
| **Kiln-Drake Basalt Hearthbrick** | `build-hearthbrick-{block,stairs,brazier}` | `kiln-basaltplate` + `kiln-embercoal` + `game:brick-fireclay` + `game:mortar` | Dark volcanic ashlar veined with warm glowing ember mortar (`HSV level 8`) | **Radiant Winter Wall:** emits passive `+4 °C` room warmth within `5` blocks (stacks up to `+12 °C` in enclosed rooms); reduces adjacent pit-kiln & beehive kiln firing time by `20%` |
| **Lumenmoth Silk Tapestries & Lantern Banners** | `build-lumensilk-{tapestry,banner,curtain}` | `moth-silk` + `moth-wingscale` + `moth-pollen` + `game:stick` / `game:rod-brass` | Flowing golden-ivory woven wall hangings & hanging canopy lanterns | **Zero-Fuel Warm Indoor Lighting** (`HSV level 13` warm amber-gold); suppresses indoor Drifter spawning cleanly across a `10`-block radius |
| **Mossback Living Terrarium Masonry** | `build-terrarium-{planter,wall,mossbrick}` | `moss-scute` + `moss-sporecap` + `moss-ambersap` + `game:soil-high-none` + `game:cobblestone-*` | Carved stone planter frames draped with living bioluminescent moss & tiny shelf-fungi | **Self-Sustaining Indoor Planter:** grows vanilla mushrooms, `aetherkin:canopyglowmoss`, and herbs indoors year-round regardless of winter frost; auto-regenerates `1` random edible mushroom every `4` days |
| **Tideglass Waterproof Mortar & Reef Lanterns** | `build-tidemortar-block` · `build-reeflantern-{wall,post,submerged}` | `tide-coralfrill` + `tide-oilgland` + `game:sand-*` + `game:lime` / `game:glass-plain` | Sea-teal coral-flecked masonry and brass-caged bioluminescent reef globes | **Submersible Lighting (`HSV level 14` underwater)** + **Damp-Proof Cellar Seal:** counts as optimal stone cellar insulation (`0.22×` food spoilage multiplier, beating standard stone!) |
| **Chronofox Ward-Pillars** | `build-wardpillar-{base,shaft,obelisk}` | `fox-chronogland` + `fox-tailplume` + `game:clearquartz` + `game:polishedrock-granite` | Slender fluted granite obelisk inlaid with glowing cyan hourglass quartz veins | **Local Temporal Calm:** neutralizes low-to-moderate temporal instability (`+0.35` local stability floor) within a `16`-block radius and slows Temporal Storm gear drain indoors by `50%` (recharged monthly with `1× game:clearquartz`) |
| **Galewing Thermal Wind-Vanes & Sail-Awnings** | `build-windvane-manta` · `build-sailawning-manta` | `manta-membrane` + `manta-ribbon` + `manta-finspur` + `game:plank-*` | Bioluminescent azure sailcloth awnings & spinning manta-tail brass weathervanes | Wind-Vane visibly rotates to live VS wind direction and chimes softly before approaching storms/temporal storms; Sail-Awnings cushion landings (`0` fall damage onto awning blocks) |

### 2. Trophy Mounts & Crown Record Plaques (`aetherkin:trophy-plaque-*`)

Every Monster Hunter base deserves a grand hunting lodge showcasing hard-won **Silver Crown**, **Gold Crown**, and **Miniature Gold Crown** records!

- **Variants:** `trophy-plaque-oak`, `trophy-plaque-walnut`, `trophy-plaque-basalt`, `trophy-plaque-jade` (crafted from planks/stone + `game:ingot-brass` + `aetherkin:moss-ambersap`).
- **Mountable Trophies:** Right-click a mounted plaque with any trophy-eligible part (`wyrm-antlercrown`, `prism-cresthorn`, `kiln-obsidianfang`, `fox-tailplume`, `moth-antennae`, `tide-crestfin`, `moss-elderdome`, `manta-ribbon`, `lung-ceruleanmane`).
- **Live Hunt Record Persistence (`ITreeAttribute`):** When a wild creature is carved, **[Fang & Forge](https://github.com/KennyG1990/FangAndForge)**'s `EntityBehaviorCrownHarvest` automatically stamps `fangforgeRecordSpecies`, `fangforgeRecordScale`, `fangforgeRecordLength`, `fangforgeRecordCrown` (`"mini" | "silver" | "gold" | "ancient"`), `fangforgeRecordHunter`, and `fangforgeRecordDay` onto the harvested `ItemStack` and fires `fangforge:crown-record`. Mounting it on a `BlockEntityTrophyPlaque` renders the 3D antler/horn/crest model on the wall and displays a plaque hover card:
  > **Ancient Mountain-Coiler (`sovereignwyrm`)** — `Gold Crown · 4.86× (~36.5 blocks)` · *Slain by Ken on Year 2, May 14*
- **Kin & Craft Synergy:** Villagers walking past a Gold Crown Trophy Plaque in a village hall log a celebration memory and occasionally mention the hunter's Mountain-Coiler feat in gossip!

---

## Part II: Resonance Magic & Infusion System (Phase E)

Grounded strictly in [WORLD_LORE.md](../../../compendium/WORLD_LORE.md), Aetherkin magic is **applied harmonic geology & ecology** — never a floating blue RPG mana bar.

### 1. Resonant Charge (Zero Mana Bar)

Every **Resonance Focus**, **Staff**, and **Talisman** stores **Resonant Charge (`0–100` integer in `ITreeAttribute`)** inside its cut quartz/heartstone crystal chamber. Players recharge tools exclusively through world-grounded Vintage Story actions:

| Recharge Method | Charge Restored | Flavor & Gameplay Loop |
|---|---|---|
| **Clear Quartz Feeding** | `+25` charge per `game:clearquartz` (crafted or right-clicked into Focus) | Directly ties magic usage to Vintage Story mining & quartz seams |
| **Symbiotic Flora Oil** | `+50` charge + `+20%` next-cast potency (matching affinity plant pressed in fruitpress/barrel) | Connects foraging/farming `Aetherbloom`, `Tideglass Kelp`, `Canopy Glowmoss`, `Cinderwort`, and `Cloudspire Reed` |
| **Temporal Gear Overcharge** | `+100` charge (full + `1` Overcharged cast) | High-value emergency recharge using vanilla temporal loot |
| **Bonded Companion Attunement** | `+10` charge per in-game hour when standing within `8` blocks of a well-fed bonded Aetherkin of matching affinity | Rewards keeping a bonded Chronofox, Kiln Drake, Lumenmoth, Tidehound, or Aurelung at your side! |

### 2. Three Conduit Tiers

| Conduit Class | Code Pattern | Material Gate | Max Charge | Socket Slots | Role |
|---|---|---|---|---|---|
| **Resonance Talisman** | `aetherkin:talisman-{affinity}` | Rare Organ + `aetherkin:resonanceprism-copper` | `60` | `0` | Passive off-hand / hotbar utility charm (Tier 1 spell + passive aura) |
| **Resonance Focus** | `aetherkin:focus-{affinity}` | Mantle / Gem + `aetherkin:resonanceprism-brass` + Symbiotic Oil | `100` | `1` Jewel | Active one-handed harmonic caster (Tier 1 + Tier 2 spells) |
| **Sovereign Ritual Staff** | `aetherkin:staff-{affinity}` | Crown Ancient Heartstone / Mantle + `wyrm-jadeplate` or Apex Organ | `160` | `2` Jewels | Two-handed masterwork conduit (Tier 1, Tier 2 + Tier 3 Grand Ritual) |

---

### 3. The Five Resonance Affinity Schools (15 Grounded Survival Spells)

Each school aligns 1-to-1 with the Five Resonance Affinities in `WORLD_LORE.md`:

#### A. Temporal / Quartz School (`temporal`)
*Core Parts:* `fox-chronogland`, `fox-riftstone`, `prism-lens`, `prism-heartstone`, `aetherkin:aetherbloom`
1. **Tier 1 — *Harmonic Pulse* (`10` charge):** Reveals nearby clear quartz veins, temporal rifts, and wild Aetherkin silhouettes within `24` blocks for `8s` via harmonic chime particles.
2. **Tier 2 — *Phase Anchor* (`25` charge):** Restores `+22%` temporal stability to the caster and allies within `6` blocks; temporarily slows nearby Drifters & Shivers by `40%` for `10s`.
3. **Tier 3 — *Rift-Seal Ritual* (`80` charge · Staff):** Collapses an active surface Temporal Rift cleanly without spawning extra Drifters, dropping `1–2` clear quartz or a temporal gear fragment.

#### B. Zephyr / Barometric School (`zephyr`)
*Core Parts:* `lung-airbladder`, `lung-galegem`, `manta-ozonesac`, `wyrm-skygem`, `wyrm-stormheart`, `aetherkin:cloudspirereed`
1. **Tier 1 — *Updraft Vault* (`12` charge):** Launches the caster `6` blocks upward on a buoyant wind spiral and grants `6s` slow-fall cushioning (ideal for mountain cliff traversal and mounting sky-dragons).
2. **Tier 2 — *Gale-Slipstream* (`25` charge):** Creates a `12s` tailwind aura (`+30%` sprint speed, `+35%` glider/sky-mount speed, deflects incoming Bowtorn projectiles).
3. **Tier 3 — *Tempest Call / Sky-Clear* (`90` charge · Staff, requires `wyrm-stormheart`):** Shifts local regional weather gently — either dispersing heavy blizzards/fog into clear flying skies or summoning a refreshing highland rain shower to hydrate parched crops.

#### C. Lumen / Sylvan School (`lumen`)
*Core Parts:* `moth-pollen`, `moth-nectargland`, `moth-lumenpearl`, `moss-heartwood`, `moss-elderdome`, `aetherkin:canopyglowmoss`
1. **Tier 1 — *Lantern Wisp* (`10` charge):** Sends out a slow-drifting bioluminescent mote (`HSV level 14`, lasts `90s`) that hovers where aimed to illuminate caves, mineshafts, or building sites hands-free.
2. **Tier 2 — *Canopy Bloom* (`30` charge):** Bathes a `5×5` farmland or orchard patch in golden pollen, advancing crop/sapling growth by `1` stage and replenishing `15%` soil moisture.
3. **Tier 3 — *Grove-Mend Sanctuary* (`75` charge · Staff):** Channels a `20s` sunlit spore ring (`8`-block radius) restoring `+1.5 HP/s` to players and bonded creatures while curing drunkenness/poison and revitalizing creature satiety.

#### D. Pyroclastic / Kiln School (`pyroclastic`)
*Core Parts:* `kiln-embercoal`, `kiln-throatsac`, `kiln-hearthruby`, `kiln-magmamantle`, `aetherkin:cinderwort`
1. **Tier 1 — *Kiln Spark* (`8` charge):** Instantly ignites firepits, charcoal pits, pit kilns, forges, and torches from `5` blocks away — even in pouring rain; warms caster `+6 °C` for `60s`.
2. **Tier 2 — *Crucible Draft* (`28` charge):** Superheats an aimed forge, bloomery, or crucible (`+350 °C` burst) so ingots reach working temperature in half the time and saves charcoal fuel.
3. **Tier 3 — *Hearth-Heart Aura* (`85` charge · Staff):** Anchors a `10`-minute radiant volcanic sigil (`10`-block radius) keeping an entire expedition camp warm at `+18 °C` in deep winter, melting nearby snow layers, and searing hostile mobs that cross the perimeter.

#### E. Tidal / Haline School (`tidal`)
*Core Parts:* `tide-filtergill`, `tide-oilgland`, `tide-crestfin`, `tide-abysspearl`, `aetherkin:tideglasskelp`
1. **Tier 1 — *Brine-Lung Bubble* (`12` charge):** Refills underwater oxygen to `100%` and grants `90s` extended breath + crystal-clear underwater vision.
2. **Tier 2 — *Tide-Step Surge* (`24` charge):** Propels the caster swiftly through water (`+80%` swim burst) or lets them skim smoothly across water surfaces for `12s` without sinking.
3. **Tier 3 — *Estuary Renewal* (`70` charge · Staff):** Purifies stagnant saltwater into fresh irrigating mist over a `9×9` area, instantly fills nearby barrels/buckets with fresh water, and draws coastal fish & `Kelp Pups` calmly toward shore.

---

## Part III: Two-Mod Extensibility Architecture (Fang & Forge Core + Aetherkin Plug-In)

Both the **Trophy Hall / Building Layer (Phase D)** and the **Resonance Magic / Infusion Layer (Phase E)** follow the strict **zero hard DLL dependency** separation between **[Fang & Forge](https://github.com/KennyG1990/FangAndForge)** (`fangforge`) and **Aetherkin** (`aetherkin`):

1. **Trophy Plaques & Standardized Record Attributes (`fangforge` → `aetherkin`):**
   - **Fang & Forge** owns `BlockEntityTrophyPlaque` and stamps standard `fangforgeRecordSpecies`, `fangforgeRecordScale`, `fangforgeRecordLength`, `fangforgeRecordCrown` (`"mini" | "silver" | "gold" | "ancient"`), `fangforgeRecordHunter`, and `fangforgeRecordDay` onto any Crown/Trophy item carved from vanilla creatures OR Aetherkin creatures, firing `fangforge:crown-record`.
   - **Aetherkin** tags its trophy items (`wyrm-antlercrown`, `prism-cresthorn`, `kiln-obsidianfang`, etc.) with `attributes.trophyMountShape` in JSON and lists them in `assets/aetherkin/config/fangforge/packs/aetherkin_trophies.json` so they mount seamlessly on any Fang & Forge plaque — alongside Aetherkin's own 8 standalone resonant building suites (which work even as pure Aetherkin blocks using standard VS block classes!).
2. **Charge-Based Conduit & Spell Bus (Zero Hard DLL Coupling):**
   - **Fang & Forge** provides the generic zero-mana-bar conduit framework (`fangforgeCharge`, `fangforgeMaxCharge`, shared `fangforgeSockets` Jewel compatibility, and `api.ObjectCache["fangforge.infusionSpells"]` registry) so vanilla-horror totems/talismans and Aetherkin Resonance Foci/Staves share one unified UX, HUD charge gauge, and jewel-socketing pipeline.
   - **Aetherkin** registers its Five-Affinity Resonance Magic spells (`"aetherkin:temporal.pulse"`, `"aetherkin:zephyr.updraft"`, etc.), Symbiotic Flora oil recharge recipes, and bonded-companion passive recharge hook (`EntityBehaviorAetherEcology` proximity check) into `ObjectCache["fangforge.infusionSpells"]` via `AetherFangForgeBridge.cs` whenever `fangforge` is present.
3. **Zero-Dependency Society Sim Hook:** When Kin & Craft is loaded, `Prism Wright` villagers automatically discover Focus/Talisman/Building recipes from `assets/aetherkin/config/villagertrades/` and publish village weather/rift requests to `ObjectCache["aetherkin.society.demand"]` so players can craft or fulfill orders organically.
