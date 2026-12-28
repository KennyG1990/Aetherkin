---
id: material-drops-land
title: Land & Coastal Creature Material Drop Rosters
category: spec
version: 1.0
status: Design Ready (VS 1.22+)
---

# Land & Coastal Material Drop Rosters

> *Complete Monster Hunter-style material rosters for all **8 Land & Coastal species** across 4 families (**33 distinct named materials**), paired directly with Vintage Story's terrestrial hunting, forgecraft, diving, and cellar-homesteading loops.*

See [INDEX.md](INDEX.md) for Crown scaling multipliers, Knife-tier carve bonuses, and Part-Break rules. All drop percentages below represent **base Mature/Prime adult wild carve probabilities** prior to Crown, Knife, and Part-Break bonuses.

---

## 1. Temporal Vulpinidae (`glimmerkit` → `chronofox`)

**Affinity:** Temporal / Quartz · **Growth Profile:** `glimmerkit` (determinate, `0.85–1.22×`), `chronofox` (determinate, `0.88–1.32×`, base `18 HP`).
**Asset File:** `assets/aetherkin/itemtypes/materials/fox.json` — **8 materials total**.

| Item Code | Display Name | Rarity | Acquisition | Stage & Base Drop Qty / Chance | Primary Crafting Uses |
|---|---|---|---|---|---|
| `aetherkin:fox-pelt` | **Temporal Velvet Pelt** | Common | Carve | `glimmerkit`: `1` (`85%`) · `chronofox`: `1–2` (`100%`) | *Chrono-Shroud* armor (all 3 pieces), warm winter hood & gloves, silent hunter cloaks |
| `aetherkin:fox-phasetuft` | **Phase-Tuft Fur** | Common | Carve · Daily Shed (`glimmerkit` & `chronofox`) | `glimmerkit`: `1–2` (`100%`) · `chronofox`: `2–3` (`100%`) | *Chrono-Shroud* trim, temporal-calm collar wraps, bow limb dampeners |
| `aetherkin:fox-fang` | **Quartz-Veined Fang** | Uncommon | Carve · Part Break | `glimmerkit`: `1` (`25%`) · `chronofox`: `1–2` (`80%`) | *Chrono-Edge Falx* serrated teeth, hunting knives (bonus carve chance!), Temporal arrows |
| `aetherkin:fox-dewclaw` | **Starlit Dewclaw** | Uncommon | Carve · Daily Shed (35% roll) | `chronofox`: `1–2` (`70%`) | *Chrono-Edge* hilt inlays, climbing/stealth boot studs, *Stability Jewel* (`jewel-chronocalm`) |
| `aetherkin:fox-tailplume` | **Twin-Tail Resonance Plume** | Rare | Carve (`Large ≥ 1.12×`) · Weekly Max-Trust Shed | `chronofox`: `1` (`36%`) | *Chrono-Shroud* cowl & cape, *Chronofox Ward-Pillars*, Rank III Temporal weapons |
| `aetherkin:fox-chronogland` | **Chrono-Stabilizer Gland** | Rare | **Hunt-Exclusive Organ** (Carve) | `chronofox`: `1` (`34%`) | *Temporal Stability Jewel*, *Ward-Pillar* core, Temporal gear-charging infusion oil |
| `aetherkin:fox-hourglass` | **Hourglass Quartz Shard** | Mantle / Gem | Carve (`Prime Elder` / Silver+ Crown) | `chronofox` (`≥ 1.18×`): `1` (`16%`) | *Chrono-Shroud* Chest core, Rank III–IV *Chrono-Edge Falx*, *Ward-Pillar Crown* |
| `aetherkin:fox-riftstone` | **Rift-Calm Heartstone** | Crown Ancient | **Hunt-Exclusive Apex Organ** · Gold Crown (`≥ 1.24×`) | `chronofox` (`≥ 1.24×`): `1` (`16%`) | Rank IV *Masterwork Chrono-Falx*, Armor Lv 5, *Rift-Sealing Grand Obelisk* & Trophy Plaque |

**Ethical Shed Upgrade (`AetherEcology.cs`):** `glimmerkit` / `chronofox` (`perkKind: "rift_calm"`) retain their `+12%` player temporal stability restoration AND now also shed `1–2× aetherkin:fox-phasetuft` (adult rolls `35%` `fox-dewclaw`; weekly max-trust shed yields `1× fox-tailplume`).

---

## 2. Pyroclastic Draconidae (`cindernewt` → `kilndrake`)

**Affinity:** Pyroclastic / Kiln · **Growth Profile:** `cindernewt` (determinate, `0.85–1.24×`), `kilndrake` (**indeterminate**, `0.94–2.40×`, base `60 HP`).
**Asset File:** `assets/aetherkin/itemtypes/materials/kiln.json` — **9 materials total**.

| Item Code | Display Name | Rarity | Acquisition | Stage & Base Drop Qty / Chance | Primary Crafting Uses |
|---|---|---|---|---|---|
| `aetherkin:kiln-cinderscale` | **Cinder-Baked Scale** | Common | Carve · Daily Shed (`cindernewt` & `kilndrake`) | `cindernewt`: `1–2` (`100%`) · `kilndrake`: `2–4` (`100%`) | *Kiln-Plate* under-scale, heat-resistant smithing aprons, fire-brick mortar temper |
| `aetherkin:kiln-basaltplate` | **Basalt Armor-Plate** | Common | Carve | `cindernewt`: `1` (`25%`) · `kilndrake`: `2–4` (`95%`) | *Kiln-Plate* heavy armor (all 3 pieces), *Basalt Tower Shield*, *Basalt Hearthbrick* |
| `aetherkin:kiln-embercoal` | **Ember-Core Coal** | Uncommon | Carve · Daily Shed (`cindernewt` & `kilndrake`) | `cindernewt`: `1–2` (`80%`) · `kilndrake`: `2–3` (`90%`) | High-heat forge fuel (`1400 °C`, burns `2×` charcoal duration!), *Ember Sear Jewel*, Hearthbrick core |
| `aetherkin:kiln-slagclaw` | **Slag-Iron Claw** | Uncommon | Carve · Part Break | `kilndrake`: `1–2` (`75%`) | *Kiln-Brand Cleaver*, *Slag-Iron Warhammer*, reinforced gauntlets & digging picks |
| `aetherkin:kiln-obsidianfang` | **Obsidian Drake Fang** | Uncommon | Carve · Part Break | `kilndrake`: `1–2` (`70%`) | Volcanic-edged falx & broadswords, *Cinder-Tip* fire arrows, Trophy jaw mount |
| `aetherkin:kiln-throatsac` | **Furnace-Throat Sac** | Rare | **Hunt-Exclusive Organ** (Carve) | `kilndrake`: `1` (`38%`) | Auto-ignition weapon traits, *Kiln Blast-Barrel* ordnance, blast-forge bellows upgrade |
| `aetherkin:kiln-marrow` | **Volcanic Drake Marrow** | Rare | **Hunt-Exclusive Organ** (`Prime ≥ 1.25×` Carve) | `kilndrake` (`≥ 1.25×`): `1` (`32%`) | *Tempered Marrow Armor Sphere* (`armorsphere-marrow`), Rank III Kiln weapons, Steel tempering flux |
| `aetherkin:kiln-hearthruby` | **Hearth-Ruby Gem** | Mantle / Gem | Carve (`Elder ≥ 1.80×` / Silver+ Crown) | `kilndrake` (`≥ 1.80×`): `1` (`15%`) | *Kiln-Plate* Chest core, Rank III–IV *Kiln-Brand Cleaver*, Radiant Winter Brazier |
| `aetherkin:kiln-magmamantle` | **Magma-Forged Mantle** | Crown Ancient | **Hunt-Exclusive** · Gold Crown (`≥ 2.20×`) | `kilndrake` (`≥ 2.20×`): `1` (`16%`) | Rank IV *Masterwork Magma-Brand*, Armor Lv 5, *Crucible-Heart Smelting Forge* |

**Ethical Shed Upgrade:** `cindernewt` / `kilndrake` (`perkKind: "forge_warmth"`) replace `2× game:charcoal` with `1–2× aetherkin:kiln-embercoal` + `1× aetherkin:kiln-cinderscale` (keeps player forge warmth flavor while feeding Aetherkin crafting directly!).

---

## 3. Haline Canidae (`kelppup` → `tidehound`)

**Affinity:** Tidal / Haline · **Growth Profile:** `kelppup` (determinate, `0.85–1.22×`), `tidehound` (determinate, `0.88–1.38×`, base `26 HP`).
**Asset File:** `assets/aetherkin/itemtypes/materials/tide.json` — **8 materials total**.

| Item Code | Display Name | Rarity | Acquisition | Stage & Base Drop Qty / Chance | Primary Crafting Uses |
|---|---|---|---|---|---|
| `aetherkin:tide-pelt` | **Sea-Teal Waterproof Pelt** | Common | Carve | `kelppup`: `1` (`85%`) · `tidehound`: `1–2` (`100%`) | *Tide-Scale* waterproof armor, rain-shedding coastal cloaks, boat caulking & packs |
| `aetherkin:tide-coralfrill` | **Coral Ear-Frill** | Common | Carve · Daily Shed (`kelppup` & `tidehound`) | `kelppup`: `1–2` (`100%`) · `tidehound`: `2–3` (`100%`) | *Tide-Scale* helm crest, *Reef Lantern* housing, *Tideglass Waterproof Mortar* aggregate |
| `aetherkin:tide-dewclaw` | **Webbed Salt-Dewclaw** | Uncommon | Carve · Daily Shed (35% roll) | `tidehound`: `1–2` (`75%`) | *Tide-Scale* swim-boots, grappling boat hooks, *Current-Strider Jewel* (`jewel-tidal`) |
| `aetherkin:tide-fang` | **Tideglass Fang** | Uncommon | Carve · Part Break | `kelppup`: `1` (`20%`) · `tidehound`: `1–2` (`80%`) | *Tide-Fang Cutlass*, *Harpoon Hunting Spear*, saltwater-proof blades |
| `aetherkin:tide-filtergill` | **Brine-Filter Gill** | Rare | **Hunt-Exclusive Organ** (Carve) | `tidehound`: `1` (`40%`) | Extended underwater breath (*Tide-Scale* helm core & *Gills Jewel*), freshwater distillation filters |
| `aetherkin:tide-oilgland` | **Kelp-Oil Gland** | Rare | **Hunt-Exclusive Organ** (Carve) | `tidehound`: `1` (`36%`) | Waterproofing seal for cellars/ships, *Tidal Harpoon* waterproofing oil, corrosion-proof weapon coating |
| `aetherkin:tide-crestfin` | **Riptide Dorsal Crest** | Mantle / Gem | Carve (`Prime Elder` / Silver+ Crown) | `tidehound` (`≥ 1.24×`): `1` (`16%`) | *Tide-Scale* Chest core, Rank III–IV *Tide-Fang Cutlass*, Coastal Trophy Mount |
| `aetherkin:tide-abysspearl` | **Abyssal Halite Pearl** | Crown Ancient | **Hunt-Exclusive** · Gold Crown (`≥ 1.30×`) | `tidehound` (`≥ 1.30×`): `1` (`15%`) | Rank IV *Abyssal Cutlass / Harpoon*, Armor Lv 5, *Abyssal Harpoon Pike* |

**Ethical Shed Upgrade:** Update `kelppup` and `tidehound` from placeholder `perkKind: "wind_gift"` to new `perkKind: "coastal_shed"`, granting `1–2× aetherkin:tide-coralfrill` (adult rolls `35%` `tide-dewclaw`).

---

## 4. Sylvan Testudinidae (`pebbleshell` → `mossback`)

**Affinity:** Lumen / Sylvan · **Growth Profile:** `pebbleshell` (determinate, `0.85–1.25×`), `mossback` (**indeterminate**, `0.90–1.95×`, base `48 HP`).
**Asset File:** `assets/aetherkin/itemtypes/materials/moss.json` — **8 materials total**.

| Item Code | Display Name | Rarity | Acquisition | Stage & Base Drop Qty / Chance | Primary Crafting Uses |
|---|---|---|---|---|---|
| `aetherkin:moss-scute` | **Living Moss-Scute** | Common | Carve · Daily Shed (`pebbleshell` & `mossback`) | `pebbleshell`: `1–2` (`100%`) · `mossback`: `2–4` (`100%`) | *Mossback Bastion* armor, *Living Terrarium Masonry*, durable wooden/composite bucklers |
| `aetherkin:moss-sporecap` | **Glow-Spore Cap Cluster** | Common | Carve · Daily Shed (`pebbleshell` & `mossback`) | `pebbleshell`: `1–2` (`100%`) · `mossback`: `2–3` (`100%`) | Edible/medicinal broth, indoor mushroom planter seeding, *Spore-Regen Jewel* (`jewel-spore`) |
| `aetherkin:moss-carapace` | **Ancient Carapace Slab** | Uncommon | Carve · Part Break | `pebbleshell`: `1` (`30%`) · `mossback`: `2–3` (`90%`) | *Mossback Bastion* chest/legs, *Carapace Tower Shield*, *Bastion Warhammer* head |
| `aetherkin:moss-ambersap` | **Amber-Resin Sap** | Uncommon | Carve · Daily Shed (40% roll) | `mossback`: `1–3` (`75%`) | High-durability weapon adhesive (extends tool life!), armor lacquer, preservation varnish |
| `aetherkin:moss-bogclaw` | **Bog-Iron Digging Claw** | Uncommon | Carve · Part Break | `mossback`: `1–2` (`75%`) | Heavy *Bastion Maul* spikes, peat/soil farming hoes, reinforced boot treads |
| `aetherkin:moss-rootplate` | **Root-Bound Bastion Plate** | Rare | Carve (`Prime ≥ 1.25×`) · Weekly Max-Trust Shed (25%) | `mossback` (`≥ 1.25×`): `1` (`35%`) | Rank III *Bastion Warhammer* & Tower Shield, Armor Lv 3–4 upgrades, living archway lintels |
| `aetherkin:moss-heartwood` | **Heartwood Shell-Gem** | Mantle / Gem | Carve (`Elder ≥ 1.80×` / Silver+ Crown) | `mossback` (`≥ 1.80×`): `1` (`16%`) | *Mossback Bastion* Chest core, *Sylvan Terrarium* hearth-stone, *Sylvan Trophy Lantern* |
| `aetherkin:moss-elderdome` | **Verdant Elder Dome-Plate** | Crown Ancient | **Hunt-Exclusive** · Gold Crown (`≥ 1.85×`) | `mossback` (`≥ 1.85×`): `1` (`16%`) | Rank IV *Elder Bastion Maul* & Shield, Armor Lv 5, *Grove-Bloom Sanctuary Archway* |

**Ethical Shed Upgrade:** `pebbleshell` / `mossback` (`perkKind: "garden_mushrooms"`) upgrade `2× game:mushroom-bolete-normal` to `1× game:mushroom-bolete-normal` + `1–2× aetherkin:moss-sporecap` + `1× aetherkin:moss-scute` (adult also rolls `40%` `moss-ambersap`).

---

## Land & Coastal Summary Matrix

| Family | Species Covered | Distinct Materials | Indeterminate Crown Scaling | Signature Hunt-Exclusive Apex Drop |
|---|---|---|---|---|
| **Temporal Vulpinidae** | `glimmerkit`, `chronofox` | **8** (`fox`) | Determinate (`1.32×` Prime Elder) | `aetherkin:fox-riftstone` (*Rift-Calm Heartstone*) |
| **Pyroclastic Draconidae** | `cindernewt`, `kilndrake` | **9** (`kiln`) | Yes (`kilndrake` `2.40×`) | `aetherkin:kiln-magmamantle` (*Magma-Forged Mantle*) |
| **Haline Canidae** | `kelppup`, `tidehound` | **8** (`tide`) | Determinate (`1.38×` Prime Elder) | `aetherkin:tide-abysspearl` (*Abyssal Halite Pearl*) |
| **Sylvan Testudinidae** | `pebbleshell`, `mossback` | **8** (`moss`) | Yes (`mossback` `1.95×`) | `aetherkin:moss-elderdome` (*Verdant Elder Dome-Plate*) |
| **Total Land & Coastal Roster** | **8 species** | **33 materials** | **2 Indeterminate · 6 Determinate** | — |
