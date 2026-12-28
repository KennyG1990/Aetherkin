---
id: material-drops-sky
title: Sky & Draconid Creature Material Drop Rosters
category: spec
version: 1.0
status: Design Ready (VS 1.22+)
---

# Sky & Draconid Material Drop Rosters

> *Complete Monster Hunter-style material rosters for all **9 Sky & Draconid species** across 4 families (**38 distinct named materials**), keyed to live `EntityBehaviorAetherGrowth` scales and `EntityBehaviorAetherEcology` ethical sheds.*

See [INDEX.md](INDEX.md) for Crown scaling multipliers (`Small` `1.0×` → `Ancient Mountain-Coiler` `2.0×` yield / `2.6×` rare roll), knife-tier carve bonuses, and Part-Break rules. All drop percentages below represent **base Mature/Prime adult wild carve probabilities** before Crown, Knife, and Part-Break multipliers.

---

## 1. Zephyr Lungidae (`cloudling` → `aurelung` → `sovereignwyrm`)

**Affinity:** Zephyr / Storm · **Growth Profile:** `cloudling` (determinate, `0.86–1.28×`), `aurelung` (**indeterminate**, `0.95–3.80×`, base `65 HP`), `sovereignwyrm` (**indeterminate Stage III Colossus**, `2.20–6.50×`, `16.5–48.8` blocks, base `180 HP` scaling up to `~540 HP`).
**Asset Files:** `assets/aetherkin/itemtypes/materials/lung.json` (8 shared/Aurelung parts) + `assets/aetherkin/itemtypes/materials/wyrm.json` (5 Sovereign Wyrm Elder Dragon exclusives) — **13 materials total**.

### Shared & Aurelung Lineage Parts (`aetherkin:lung-*`)

| Item Code | Display Name | Rarity | Acquisition | Stage & Base Drop Qty / Chance | Primary Crafting Uses |
|---|---|---|---|---|---|
| `aetherkin:lung-cloudtuft` | **Cloudling Down-Tuft** | Common | Carve · Daily Shed (`cloudling`) | `cloudling`: `1–3` (`100%`) · `aurelung`: `1–2` (`60%`) | Quilted Sky-Brigandine lining, cushioned glider harness, Rank I Zephyr fletching |
| `aetherkin:lung-jadescale` | **Jade Sky-Scale** | Common | Carve · Daily Shed (`aurelung` / `sovereignwyrm`) | `cloudling`: `1` (`55%`) · `aurelung`: `2–4` (`100%`) · `sovereignwyrm`: `4–8` (`100%`) | *Aurelung Sky-Brigandine*, Rank I–II Zephyr weapons, *Jade Scale Shingles* |
| `aetherkin:lung-whisker` | **Barometric Whisker** | Uncommon | Carve · Daily Shed (35% roll) · Part Break | `cloudling`: `1` (`20%`) · `aurelung`: `1–2` (`75%`) · `sovereignwyrm`: `2–4` (`95%`) | Bowstrings (*Tempest Longbow*), Prism tuning coils, wind-vane weather shrines |
| `aetherkin:lung-stormfin` | **Storm-Crest Fin** | Uncommon | Carve · Part Break | `aurelung`: `1–2` (`70%`) · `sovereignwyrm`: `2–3` (`90%`) | Glaive fins, Sky-Brigandine pauldrons, Zephyr Jewel (`jewel-updraft`) |
| `aetherkin:lung-airbladder` | **Zephyr Swim-Bladder** | Uncommon | **Hunt-Exclusive Organ** (Carve) | `aurelung`: `1` (`60%`) · `sovereignwyrm`: `1–2` (`85%`) | Fall-cushion Jewels, buoyant glider upgrades, Zephyr glider bladder-bellows |
| `aetherkin:lung-ceruleanmane` | **Cerulean Gale-Mane** | Rare | Carve · Weekly Max-Trust Shed (`aurelung` Elder+) | `aurelung`: `1` (`35%`) · `sovereignwyrm`: `1–2` (`65%`) | *Aurelung Sky-Brigandine* Helm crest, Rank III Zephyr weapons, Storm Tapestries |
| `aetherkin:lung-skyplate` | **Aurelung Cloud-Plate** | Rare | Carve (Prime+ / Part Break) | `aurelung` (`≥ 1.25×`): `1` (`30%`) · `sovereignwyrm`: `1–2` (`55%`) | Rank III Storm-Glaive, Armor Lv 3–4 upgrades, reinforced roof ridge tiles |
| `aetherkin:lung-galegem` | **Aurelung Tempest-Pearl** | Mantle / Gem | Carve (Elder / Silver+ Crown) | `aurelung` (`≥ 1.80×`): `1` (`14%`) · `sovereignwyrm`: `1` (`28%`) | *Aurelung* apex helm/chest core, Tier 3 Zephyr Jewel, *Storm-Glaive* Rank III–IV |

### Sovereign Wyrm Elder Dragon Exclusives (`aetherkin:wyrm-*`)

> *Slaying a wild Mountain-Coiler (`sovereignwyrm`, `2.20×–6.50×`) is Aetherkin's pinnacle Elder Dragon hunt. Every Sovereign Wyrm carve runs **6 sequential carve pulls** (matching MH Elder Dragons) rather than a single drop burst.*

| Item Code | Display Name | Rarity | Acquisition | Stage & Base Drop Qty / Chance | Primary Crafting Uses |
|---|---|---|---|---|---|
| `aetherkin:wyrm-jadeplate` | **Sovereign Imperial Plate** | Rare | Carve · Rare Weekly Shed (`Ancient Mountain-Coiler`, Trust `100`) | `sovereignwyrm`: `2–4` (`100%`; `×2` on Ancient) | *Sovereign Stormguard* armor (all 3 pieces), *Carved Jade Pillars*, Armor Lv 4–5 |
| `aetherkin:wyrm-antlercrown` | **Tempest Antler Crown** | Mantle / Gem | **Hunt-Exclusive** · Carve + Guaranteed on Part Break (`≥ 2.80×`) | `sovereignwyrm`: `1` (`40%` base; `100%` on `Great Elder Wyrm`+ Part Break) | *Sovereign Storm-Glaive* & *Mountain-Coiler Greatblade*, *Carved Antler Arches*, **Grand Hall Trophy Mount** |
| `aetherkin:wyrm-skygem` | **Sovereign Skygem** | Mantle / Gem | **Hunt-Exclusive** · Carve (Silver+ Crown boosted) | `sovereignwyrm`: `1` (`18%` base; `~46%` on Ancient) | Rank IV Sovereign Masterwork weapons, *Sovereign Heartstone Armor Sphere*, *Tempest Storm-Glaive* |
| `aetherkin:wyrm-coiler-mantle` | **Mountain-Coiler Mantle** | Crown Ancient | **Hunt-Exclusive** · `Great Elder Wyrm` (`≥ 2.80×`) & `Ancient Mountain-Coiler` (`≥ 4.20×`) | `sovereignwyrm` (`≥ 2.80×`): `1` (`12%` Great Elder / `28%` Ancient) | *Sovereign Stormguard* Bodyplate (Rank IV centerpiece), Lv 5 Masterwork Armor infusion |
| `aetherkin:wyrm-stormheart` | **Storm-Pearl Heartstone** | Crown Ancient | **Hunt-Exclusive Apex Organ** · `Ancient Mountain-Coiler` (`≥ 4.20×`) only | `sovereignwyrm` (`≥ 4.20×`): `1` (`35%` carve; `+15%` with Steel Knife) | *Sovereign Mountain-Coiler Greatblade*, Rank IV Masterwork Awakening, Apex Sanctuary Beacon |

**Ethical Shed Upgrade (`AetherEcology.cs`):**
- `cloudling` (`perkKind: "wind_gift"`): replaces `game:feather` with `2× aetherkin:lung-cloudtuft` (plus `20%` chance `1× lung-jadescale`).
- `aurelung` (`perkKind: "wind_gift"`): replaces `game:feather` with `2× aetherkin:lung-jadescale` + `1× lung-whisker` (35% chance); weekly max-trust molt adds `1× lung-ceruleanmane`.
- `sovereignwyrm` (`perkKind: "quartz_shed"`): upgrades `1× game:clearquartz` to `1× game:clearquartz` + `2× aetherkin:lung-jadescale` (and weekly `1× wyrm-jadeplate` if `≥ 4.20×`).

---

## 2. Quartz Draconidae (`quartzhatchling` → `prismwyvern`)

**Affinity:** Temporal / Quartz · **Growth Profile:** `quartzhatchling` (determinate, `0.86–1.24×`), `prismwyvern` (**indeterminate**, `0.95–2.80×`, base `55 HP`).
**Asset File:** `assets/aetherkin/itemtypes/materials/prism.json` — **9 materials total**.

| Item Code | Display Name | Rarity | Acquisition | Stage & Base Drop Qty / Chance | Primary Crafting Uses |
|---|---|---|---|---|---|
| `aetherkin:prism-shardscale` | **Quartz-Flecked Scale** | Common | Carve · Daily Shed (`quartzhatchling` & `prismwyvern`) | `quartzhatchling`: `1–2` (`100%`) · `prismwyvern`: `2–4` (`100%`) | *Prism-Mail* base scales, *Prism-Cut Amethyst Glass*, Rank I Crystal weapons |
| `aetherkin:prism-carapace` | **Prismatic Carapace** | Common | Carve | `quartzhatchling`: `1` (`30%`) · `prismwyvern`: `2–3` (`90%`) | *Prism-Mail* chest/greaves, *Prism Buckler*, decorative crystalline masonry |
| `aetherkin:prism-wingblade` | **Amethyst Wing-Blade** | Uncommon | Carve · Part Break | `prismwyvern`: `1–2` (`75%`) | *Prism-Shard Sabre*, *Refraction Glaive*, crystal skylight framing |
| `aetherkin:prism-talonglass` | **Wyvern Talonglass** | Uncommon | Carve · Daily Shed (30% roll) | `quartzhatchling`: `1` (`20%`) · `prismwyvern`: `2–3` (`80%`) | Piercing spearheads, broadhead arrows, glasscutter & precision carving knives |
| `aetherkin:prism-lens` | **Refraction Eye-Lens** | Rare | **Hunt-Exclusive Organ** (Carve; Steel knife `+15%`) | `prismwyvern`: `1` (`38%`) | *Refraction Skylights*, *Prism Flash-Charge* ordnance, Anti-Horror Jewels (`jewel-riftbane`) |
| `aetherkin:prism-marrow` | **Crystal Wyvern Marrow** | Rare | **Hunt-Exclusive Organ** (Prime `≥ 1.25×` Carve) | `prismwyvern` (`≥ 1.25×`): `1` (`32%`) | *Tempered Marrow Armor Sphere* (`armorsphere-marrow`), Rank III Prism weapons |
| `aetherkin:prism-cresthorn` | **Faceted Brow-Spire** | Rare | Carve · Part Break (`Elder ≥ 1.80×`) | `prismwyvern`: `1` (`28%`; `85%` on Part Break) | *Prism-Mail* Helm visor, Wyvern Trophy Plaque, Resonance Anvil tuning spire |
| `aetherkin:prism-mantle` | **Violet Refraction Mantle** | Mantle / Gem | Carve (Elder / Silver+ Crown) | `prismwyvern` (`≥ 1.80×`): `1` (`14%`) | *Prism-Mail* Chest centerpiece, Rank IV Prism weapons, Armor Lv 4–5 |
| `aetherkin:prism-heartstone` | **Prism Heartstone** | Crown Ancient | **Hunt-Exclusive Apex Organ** · Gold Crown (`≥ 2.55×`) | `prismwyvern` (`≥ 2.55×`): `1` (`16%`) | *Sovereign Heartstone Armor Sphere*, Rank IV Prism Awakening, *Prism-Cut Trophy Obelisk* |

**Ethical Shed Upgrade:** `quartzhatchling` / `prismwyvern` (`perkKind: "quartz_shed"`) grant `1× game:clearquartz` + `1–2× aetherkin:prism-shardscale` (adult adds `30%` roll for `prism-talonglass`).

---

## 3. Zephyr Mobulidae (`driftray` → `galewingmanta`)

**Affinity:** Zephyr / Barometric · **Growth Profile:** `driftray` (determinate, `0.86–1.26×`), `galewingmanta` (determinate, `0.92–1.75×`, base `45 HP`).
**Asset File:** `assets/aetherkin/itemtypes/materials/manta.json` — **8 materials total**.

| Item Code | Display Name | Rarity | Acquisition | Stage & Base Drop Qty / Chance | Primary Crafting Uses |
|---|---|---|---|---|---|
| `aetherkin:manta-hide` | **Bioluminescent Sky-Hide** | Common | Carve · Daily Shed (`driftray` & `galewingmanta`) | `driftray`: `1–2` (`100%`) · `galewingmanta`: `2–4` (`100%`) | *Galewing Raiment* base leather, luminous sailcloth/glider wings, waterproof wraps |
| `aetherkin:manta-membrane` | **Galewing Membrane** | Common | Carve | `driftray`: `1` (`45%`) · `galewingmanta`: `2–3` (`95%`) | *Galewing Raiment* cloak & sleeves, upgraded *Tideglass Sky-Harness*, wind-catching banners |
| `aetherkin:manta-cartilage` | **Buoyant Aether-Cartilage** | Uncommon | Carve | `driftray`: `1` (`30%`) · `galewingmanta`: `1–3` (`80%`) | Lightweight laminated *Galewing Recurve Bow* limbs, featherweight shield frames |
| `aetherkin:manta-finspur` | **Starlight Fin-Spur** | Uncommon | Carve · Daily Shed (30% roll) · Part Break | `galewingmanta`: `1–2` (`70%`) | Curved throwing/hunting spears, luminous falx fuller inlays, *Starlight Jewel* |
| `aetherkin:manta-ozonesac` | **Sea-Ozone Sac** | Rare | **Hunt-Exclusive Organ** (Carve) | `galewingmanta`: `1` (`40%`) | Wind-gust glider boosters, *Zephyr Updraft Harness*, Storm-ward weatherproofing oils |
| `aetherkin:manta-ribbon` | **Thermal Streamer-Tail** | Rare | Carve (`Large ≥ 1.12×`) · Weekly Max-Trust Shed | `galewingmanta`: `1` (`32%`) | *Galewing Raiment* Helm streamers, Rank III Zephyr bowstring, glowing wind-chimes |
| `aetherkin:manta-velum` | **Stratosphere Velum** | Mantle / Gem | Carve (`Prime Elder` / Silver+ Crown) | `galewingmanta` (`≥ 1.48×`): `1` (`15%`) | *Galewing Raiment* Chest centerpiece, Rank III–IV Zephyr Bow, Armor Lv 4 |
| `aetherkin:manta-skypearl` | **Galewing Sky-Pearl** | Crown Ancient | **Hunt-Exclusive** · Gold Crown (`≥ 1.65×`) | `galewingmanta` (`≥ 1.65×`): `1` (`15%`) | Rank IV *Galewing Masterwork Recurve*, Armor Lv 5, High-Altitude Thermal Glider |

**Ethical Shed Upgrade:** `driftray` / `galewingmanta` (`perkKind: "wind_gift"`) replace `game:feather` with `1–2× aetherkin:manta-hide` (adult adds `30%` roll for `manta-finspur`).

---

## 4. Sylvan Saturniidae (`silkgrub` → `lumenmoth`)

**Affinity:** Lumen / Sylvan · **Growth Profile:** `silkgrub` (determinate, `0.85–1.22×`), `lumenmoth` (determinate, `0.92–1.65×`, base `32 HP`).
**Asset File:** `assets/aetherkin/itemtypes/materials/moth.json` — **8 materials total**.

| Item Code | Display Name | Rarity | Acquisition | Stage & Base Drop Qty / Chance | Primary Crafting Uses |
|---|---|---|---|---|---|
| `aetherkin:moth-silk` | **Luminous Moth-Silk** | Common | Carve · Daily Shed (`silkgrub` & `lumenmoth`) | `silkgrub`: `2–3` (`100%`) · `lumenmoth`: `3–5` (`100%`) | *Lumen-Weave* armor cloth, *Silk Tapestries & Lantern Banners*, luminous bowstrings & bandages |
| `aetherkin:moth-chitin` | **Glow-Veined Chitin** | Common | Carve | `silkgrub`: `1` (`50%`) · `lumenmoth`: `2–3` (`90%`) | Lightweight shin/shoulder plates (*Lumen-Weave*), curved lantern frames, Rank I Sylvan gear |
| `aetherkin:moth-wingscale` | **Velvet Wing-Scales** | Uncommon | Carve · Daily Shed (45% roll) | `lumenmoth`: `2–4` (`85%`) | Glowing dye/pigment for tapestries & stained glass, *Lumen Trail Jewel*, soft boot insulation |
| `aetherkin:moth-pollen` | **Golden Lantern Pollen** | Uncommon | Carve · Daily Shed (40% roll) | `lumenmoth`: `1–3` (`75%`) | Glowing lantern pigment, poultice reagent, *Prism Flash-Charge* flash powder |
| `aetherkin:moth-antennae` | **Feathered Resonance Antennae** | Rare | Carve · Part Break | `lumenmoth`: `1` (`38%`) | *Lumen-Weave* Helm crown, *Lumen Silk Banner* finial, Moth Trophy Plaque |
| `aetherkin:moth-nectargland` | **Canopy Nectar-Gland** | Rare | **Hunt-Exclusive Organ** (Carve) | `lumenmoth`: `1` (`35%`) | Healing-boost Jewels (`jewel-vitality`), *Sedative Hunt Bait*, *Canopy Glowmoss* tonic |
| `aetherkin:moth-sunsilk` | **Sun-Silk Mantle** | Mantle / Gem | Carve (`Prime Elder` / Silver+ Crown) · Rare Weekly Max-Trust Shed (15%) | `lumenmoth` (`≥ 1.40×`): `1` (`16%`) | *Lumen-Weave* Chest centerpiece, Rank III–IV *Dawn-Silk Bow*, Armor Lv 4 |
| `aetherkin:moth-lumenpearl` | **Dawn-Lantern Chrysalis Gem** | Crown Ancient | **Hunt-Exclusive** · Gold Crown (`≥ 1.55×`) | `lumenmoth` (`≥ 1.55×`): `1` (`15%`) | Rank IV Lumen Masterwork, Armor Lv 5, *Living Lantern Trophy Chandelier* |

**Ethical Shed Upgrade:** `silkgrub` / `lumenmoth` (`perkKind: "luminous_silk"`) replace `game:flaxfibers` with `2× aetherkin:moth-silk` (adult also rolls `45%` `moth-wingscale` or `40%` `moth-pollen`).

---

## Sky & Draconid Summary Matrix

| Family | Species Covered | Distinct Materials | Indeterminate Crown Scaling | Signature Hunt-Exclusive Apex Drop |
|---|---|---|---|---|
| **Zephyr Lungidae** | `cloudling`, `aurelung`, `sovereignwyrm` | **13** (`8 lung` + `5 wyrm`) | Yes (`aurelung` `3.8×`, `sovereignwyrm` `6.5×`) | `aetherkin:wyrm-stormheart` (*Storm-Pearl Heartstone*) |
| **Quartz Draconidae** | `quartzhatchling`, `prismwyvern` | **9** (`prism`) | Yes (`prismwyvern` `2.8×`) | `aetherkin:prism-heartstone` (*Prism Heartstone*) |
| **Zephyr Mobulidae** | `driftray`, `galewingmanta` | **8** (`manta`) | Determinate (`1.75×` Prime Elder) | `aetherkin:manta-skypearl` (*Galewing Sky-Pearl*) |
| **Sylvan Saturniidae** | `silkgrub`, `lumenmoth` | **8** (`moth`) | Determinate (`1.65×` Prime Elder) | `aetherkin:moth-lumenpearl` (*Dawn-Lantern Chrysalis Gem*) |
| **Total Sky Roster** | **9 species** | **38 materials** | **3 Indeterminate · 6 Determinate** | — |
