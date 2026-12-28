---
id: hunting-craft-index
title: Hunting, Carving & Resonance Crafting System — Master Specification
category: spec
version: 1.0
status: Design Ready (VS 1.22+)
---

# Hunting, Carving & Resonance Crafting System *(Aetherkin Expansion Spec)*

> *Every Aetherkin encounter — whether tracked across storm-swept peaks with a falx and hunting knife, or patiently bonded through diet and Resonance Prisms — feeds a deep, Monster Hunter-inspired survival crafting loop rooted in Vintage Story `1.22+` metallurgy, tailoring, masonry, and temporal lore.*

> **Two-Mod Parallel Architecture (Zero Hard Coupling):** The core Monster Hunter engine (crown-scaled carving, Part-Break rolls, 4-Rank physical weapon upgrades, explosive hunter ordnance, socketed jewels, Lv 1–5 Armor Spheres, 2pc/3pc armor set bonuses, and Trophy Plaques) lives in **[Fang & Forge](https://github.com/KennyG1990/FangAndForge)** (`fangforge`) — a standalone mod that works out-of-the-box on **vanilla Vintage Story creatures** (bears, wolves, moose, deer, bighorn sheep, boars, hyenas, drifters, shivers, bowtorns, locusts, bells) even without Aetherkin installed. This specification defines the **Aetherkin Expansion & Compatibility Pack** (`assets/aetherkin/config/fangforge/packs/*.json`), which plugs into **Fang & Forge** at runtime with **zero compile-time DLL dependency in either direction** and **zero player magic/spells** — matching Aetherkin's proven zero-dependency plug-in pattern for Kin & Craft (`AetherSocietyBridge`).

---

## Specification Index

| Document | Scope | Key Counts |
|---|---|---|
| [INDEX.md](INDEX.md) *(this file)* | Core loop, Crown-tier growth scaling, rarity grammar, Society Sim economy hooks, phased roadmap | 5 rarity tiers · 5 implementation phases |
| [MATERIAL_DROPS_SKY.md](MATERIAL_DROPS_SKY.md) | Sky & Draconid creature drop rosters (`Cloudling` → `Aurelung` → `Sovereign Wyrm`, `Prism Wyvern`, `Galewing Manta`, `Lumenmoth`) | 9 species · **38** distinct materials |
| [MATERIAL_DROPS_LAND.md](MATERIAL_DROPS_LAND.md) | Land & Coastal creature drop rosters (`Chronofox`, `Kiln Drake`, `Tidehound`, `Mossback` + all Stage I juveniles) | 8 species · **33** distinct materials |
| [WEAPONS_AND_UPGRADES.md](WEAPONS_AND_UPGRADES.md) | 6 weapon classes, 4-Rank branching upgrade tree, Resonance Socket & Jewel/Charm system, VS `1.22` C# blueprint | 6 classes · 18 branching lines · 14 jewels |
| [ARMOR_SETS.md](ARMOR_SETS.md) | Complete 3-piece armor sets for all 8 adult families + Sovereign Wyrm, 2pc/3pc set bonuses, Lv 1–5 Armor Sphere upgrades | 9 full sets (27 pieces) · Lv 1–5 scaling |
| [BUILDING_AND_ORDNANCE.md](BUILDING_AND_ORDNANCE.md) | Resonant homestead architecture, Trophy & Crown Plaques, creature natural elemental attacks & grounded explosive hunter ordnance (zero player magic) | 8 building suites · 4 elemental monster attacks · explosive ordnance |

**Total Roster Coverage:** **17+ live species** · **71+ distinct creature materials** · **3 Armor Spheres** · **14 Trophy Jewels** · **9 full armor sets** · **18 physical weapon upgrade lines** · **8 architectural block suites** · **Zero player magic/spells**.

---

## 1. The Dual-Path Core Loop (Hunt & Carve vs. Bond & Shed)

Aetherkin adapts Monster Hunter's classic **Hunt / Carve / Part-Break / Capture** rhythm to Vintage Story's coexistence philosophy so both hunters and peaceful naturalist-breeders thrive — while preserving high-stakes reasons to stalk apex beasts across the frontier:

```mermaid
flowchart LR
    Wild["Wild Aetherkin Encounter\n(Inspect Size & Crown Tier)"]
    Wild -->|"Track & Hunt"| Slay["Slay + Carve\n(EntityBehaviorHarvestable +\nEntityBehaviorCrownHarvest)"]
    Wild -->|"Feed & Attune Prism"| Bond["Bonded Companion\n(EntityBehaviorAetherEcology)"]

    Slay --> Common["Common & Uncommon Parts\n(Scales, Pelts, Claws, Silk)"]
    Slay --> Organs["Hunt-Exclusive Organs & Gems\n(Glands, Bladders, Marrow, Heartstones)"]
    Slay --> Crowns["Crown-Grade Trophies & Mantles\n(Antler Crowns, Mantles, Skulls)"]

    Bond -->|"Daily Ethical Shed\n(Satiety >= 40%)"| Common
    Bond -->|"High-Trust Prime/Elder Shed\n(Trust = 100%, Weekly)"| RareShed["Select Rare Sheds\n(Tail Plumes, Mane, Imperial Plates)"]

    Common --> Forge["Gear, Upgrades & Architecture"]
    RareShed --> Forge
    Organs --> Forge
    Crowns --> Forge
```

### Design Invariants
1. **Renewable Stewardship (`Bond / Ethical Shed`):** Well-fed bonded partners (`Satiety ≥ 40%`, `EntityBehaviorAetherEcology`) reliably shed **Common** and select **Uncommon** creature materials once per in-game day (replacing the current placeholder vanilla drops like `flaxfibers`, `feather`, and `charcoal`), plus a rare **Weekly Molt** at `Trust = 100` for mature/elder companions. Naturalists can sustainably craft starter armor, building blocks, and Rank I–II gear without slaughtering their mounts.
2. **High-Stakes Hunts (`Hunt / Carve`):** Internal **Resonance Organs** (barometric swim-bladders, chrono-glands, furnace-throat sacs, refraction eye-lenses, crystal/volcanic marrow) and apex **Heartstones / Mantles / Trophies** are **hunt-exclusive carves** from wild or fallen specimens. Forging Rank III–IV physical weapons, endgame armor upgrades, and heavy explosive hunter ordnance rewards real expedition hunting.
3. **Precision Carve & Tool-Tier Bonus (Part-Break Analogue):** Without requiring invasive Harmony bone-hitbox patches, **[Fang & Forge](https://github.com/KennyG1990/FangAndForge)**'s `EntityBehaviorCrownHarvest` checks two clean VS-native signals at death & carve time:
   - **Knife Tier Bonus:** Carving with **Iron/Meteoric Iron** (`+12%` rare roll) or **Steel** (`+22%` rare roll) knives increases secondary drop rolls on hard plates, horns, and lenses; copper/bronze knives suffice for pelts, silk, and common scales.
   - **Combat Break Flag (`fangforgePartBreak`):** Landing a heavy blunt blow (`Warhammer/Mace`), piercing crit (`Spear/Arrow`), or breaking `≥ 35%` of an adult creature's HP in its final phase flags `"fangforgePartBreak" = true` in `WatchedAttributes`, granting **+1 guaranteed break-table roll** (antler spurs, wing-blades, brow-spires, claws, or carapace slabs) upon carving — directly mirroring Monster Hunter part breaks.
4. **Bonded Companion Protection:** Slaying a player-bonded (`IsBonded == true`) creature yields **zero** Mantle/Gem or Crown-Ancient drops and logs an ecology warning — preventing players from farming bred/tamed Sovereign Wyrms as passive loot piñatas instead of hunting wild mountain elders.

---

## 2. Dynamic Size & Crown-Tier Scaling (`EntityBehaviorAetherGrowth`)

Every Aetherkin already carries live `aetherScale`, `aetherBaseScale`, `indeterminate`, and `GetSizeTier()` in `EntityBehaviorAetherGrowth` (`src/AetherGrowth.cs`). The harvesting system reads `CurrentScale` directly at carve time to scale yields and unlock **Monster Hunter Crown-Grade drops**.

### Crown Classification Thresholds

Let `normScale = (CurrentScale - minSpawnScale) / (maxSpawnScale - minSpawnScale)` for determinate species, and raw `CurrentScale` thresholds for the **5 Indeterminate species** (`sovereignwyrm`, `aurelung`, `prismwyvern`, `kilndrake`, `mossback`):

| Crown / Size Band | Determinate Species (`chronofox`, `tidehound`, `lumenmoth`, `galewingmanta`) | Indeterminate Draconids (`aurelung`, `prismwyvern`, `kilndrake`, `mossback`) | Stage III Colossus (`sovereignwyrm`) | Base Carve Yield Mult | Rare / Gem Roll Mult | Unlocks |
|---|---|---|---|---|---|---|
| **Miniature Gold Crown** | `CurrentScale ≤ minSpawnScale + 0.03` | `CurrentScale ≤ minSpawnScale + 0.04` | `CurrentScale ≤ 2.28` | `0.85×` | `1.10×` | Collector **Mini-Crown Trophy Plaque** stamp |
| **Small / Young Adult** | `CurrentScale ≤ 0.92` | `CurrentScale < 1.25` | `2.20 – 2.79` | `1.00×` | `1.00×` | Standard Common & Uncommon tables |
| **Mature / Prime** | `0.93 – 1.11` | `1.25 – 1.79` (`Prime`) | `2.80 – 3.59` (`Great Elder Wyrm`) | `1.25×` | `1.35×` | Unlocks **Rare Organs & Marrow** |
| **Large / Elder (Silver Crown)** | `1.12 – maxScale × 0.93` | `1.80 – 2.79` (`Elder`) | `3.60 – 4.19` (`Silver Crown Elder`) | `1.55×` | `1.85×` | Unlocks **Mantle / Gem** rolls + Silver Crown Plaque |
| **Prime Elder / Ancient (Gold Crown)** | `≥ maxScale × 0.94` (`Prime Elder`) | `≥ 2.80` (`Great Elder Wyrm`+) or `≥ maxScale × 0.92` | `≥ 4.20` (`Ancient Mountain-Coiler`) | `2.00×` | `2.60×` | Unlocks **Crown Ancient** Heartstones/Mantles + Gold Crown Plaque |

> **Stage I Juveniles** (`cloudling`, `quartzhatchling`, `driftray`, `silkgrub`, `glimmerkit`, `cindernewt`, `kelppup`, `pebbleshell`) yield `0.50×` Common/Uncommon parts and **never** drop `Rare`, `Mantle/Gem`, or `Crown Ancient` materials — encouraging players to bond/ascend juveniles or track mature wild adults.

### Live Scale-to-HP Coupling (Phase A Synergy)
Currently `EntityBehaviorAetherGrowth` scales visual size and hitboxes (`ApplyScaleVisuals`). In Phase A, we activate the matching **MaxHealth scaling** (`baseHP × (0.85 + 0.35 × CurrentScale)` clamped cleanly for colossal Sovereign Wyrms up to `~540 HP` at `6.5×`) so hunting a `4.8× Ancient Mountain-Coiler` feels like an unforgettable Elder Dragon expedition worthy of its `2.00×` yield and `Storm-Pearl Heartstone`.

---

## 3. Rarity Tiers & `aetherkin:` Item Code Grammar

All creature materials follow a strict, predictable Vintage Story `1.22` item-code convention so recipes, loot tables, lang keys, and asset paths remain clean and self-documenting:

### Item Code Pattern
- **Creature Materials:** `aetherkin:{lineage}-{part}` (implemented via 9 compact `variantgroups` JSON files under `assets/aetherkin/itemtypes/materials/{lineage}.json` — one per lineage + `wyrm.json` for Sovereign Wyrm exclusives).
  - Prefixes: `lung`, `wyrm`, `prism`, `manta`, `moth`, `fox`, `kiln`, `tide`, `moss`.
- **Upgrade Catalysts & Jewels:** `aetherkin:armorsphere-{tier}`, `aetherkin:weaponcore-resonant`, `aetherkin:jewel-{trait}`.
- **Weapons:** `aetherkin:{class}-{branch}` (e.g., `aetherkin:falx-chrono`, `aetherkin:glaive-sovereign`).
- **Armor:** `aetherkin:armor-{slot}-{set}` (e.g., `aetherkin:armor-head-sovereign`, `aetherkin:armor-body-kiln`, `aetherkin:armor-legs-chrono`).
- **Building Blocks:** `aetherkin:build-{family}-{variant}` & `fangforge:trophyblock-*`.
- **Hunter Ordnance:** Physical/explosive hunter charges (`fangforge:bomb-barrel`, `fangforge:bomb-concussive`, future Aetherkin upgraded barrels & harpoons — zero player magic!).

### Five Rarity Tiers

| Tier | Tooltip Badge Color | Max Stack | Typical Base Drop Chance (Adult Carve) | Acquisition Paths | Primary Role |
|---|---|---|---|---|---|
| **Common** | `#D8E4EC` (Mist) | `64` | `100%` (`1–4` qty) | Carve + Daily Ethical Shed + Juvenile Carve | Base armor, Rank I weapons, building blocks |
| **Uncommon** | `#7CE6A2` (Jade) | `32` | `55%–85%` (`1–2` qty) | Carve + Select Ethical Shed + Part Break | Rank I–II weapons, armor lining, functional blocks |
| **Rare** | `#6CC4FF` (Cerulean) | `16` | `25%–45%` (`1` qty) | Wild Adult Carve (Organs hunt-exclusive; plumes/plates rare high-trust molt) | Rank II–III weapons, Armor Lv 2–3, Tier 1–2 Jewels |
| **Mantle / Gem** | `#C98BFF` (Amethyst) | `8` | `8%–18%` (`1` qty; boosted by Elder/Silver Crown) | Wild Adult/Elder Carve + Part Break | Rank III–IV weapons, Apex Armor pieces, Tier 3 Jewels, Ordnance & Trophy Halls |
| **Crown Ancient** | `#FFD166` (Gold Crown) | `4` | `5%–15%` (only on Gold Crown / Great Elder+ / Ancient Mountain-Coiler) | Wild Gold Crown / Ancient Hunt-Exclusive | Rank IV Sovereign Masterwork, Armor Lv 5, Monumental Trophy Halls |

---

## 4. Kin & Craft + Society Sim Economy Hooks

All hunting & crafting progression integrates with **Kin & Craft (`villagersample`)** through Aetherkin's zero-dependency `AetherSocietyBridge` (`src/AetherSocietyBridge.cs`) and `assets/aetherkin/config/villagertrades/` JSON manifests:

| Villager Profession | Role in Hunting & Craft Economy | Stock & Commission Hooks |
|---|---|---|
| **Prism Wright** (`prismwright`, existing) | Tunes Prisms, cuts **Resonance Jewels** (`jewel-*`), presses **Armor Spheres** (`armorsphere-*`), and buys excess creature gems/lenses. | Reads `ObjectCache["aetherkin.society.demand"]` to stock `armorsphere-quartz` and affinity jewels matching locally sighted fauna. |
| **Blacksmith** (`blacksmith`, vanilla Kin & Craft) | Commissions metal-bonded monster weapons (e.g., *Kiln-Brand Cleaver*, *Slag-Iron Maul*) and buys `kiln-basaltplate`, `kiln-embercoal`, `prism-talonglass`. | Optional trade recipe pack enabled only when `villagersample` is loaded (`villagertrades/aether_crafts.json`). |
| **Tailor / Weaver** (`tailor`) | Processes `moth-silk`, `fox-pelt`, `tide-pelt`, and `manta-membrane` into padded armor linings and bioluminescent banners. | Issues peaceful **Forage / Shed Orders** asking players for ethically shed silk, tufts, and scales. |
| **Mason / Builder** (`mason`) | Crafts *Basalt Hearthbrick*, *Jade Scale Shingles*, *Tideglass Mortar*, and *Ward-Pillars* for village upgrades. | Commissions village wall/hearth fortification materials after winter cold snaps or temporal storms. |
| **Hunter / Scout** (`hunter`) | Posts **Crown Sighting Rumors & Hunt Bounties** when `AetherSocietyBridge` detects a `Silver Crown` or `Ancient Mountain-Coiler` within `256` blocks of a village. | Publishes sighting payloads (`species`, `sizeTier`, `scale`, `peakCoords`) to `ObjectCache["aetherkin.society.bounties"]`; rewards gears or rare botanical oils on Trophy turn-in. |

---

## 5. Two-Mod Integration Boundary & Phased Roadmap

### Clean Zero-DLL Plug-In Boundary ([Fang & Forge](https://github.com/KennyG1990/FangAndForge) ↔ Aetherkin)

| Responsibility | Fang & Forge Core (`fangforge`) | Aetherkin Expansion Pack (`aetherkin`) | Shared Runtime Contract (Zero Hard DLL) |
|---|---|---|---|
| **Crown & Carve Engine** | Generic `EntityBehaviorCrownHarvest` (`IHarvestableDrops`) + `fangforgePartBreak` tracker + Crown Plaque renderer (ships full vanilla VS beast/horror drop packs) | Publishes live `aetherScale`, `aetherBaseScale`, `indeterminate`, `aetherOwnerUid` in `WatchedAttributes`; ships `71` `aetherkin:` materials + 17 creature drop packs | `assets/aetherkin/config/fangforge/packs/*.json` + `WatchedAttributes` + `fangforge:crown-carve` & `fangforge:crown-record` events |
| **Weapons & Sockets** | Generic `CollectibleBehaviorUpgradableWeapon`, socketed Jewel engine, `BlockEntityUpgradeAnvil` | Ships 18 Aetherkin weapon branches (`aetherkin:{class}-*`), 14 Resonance Jewels (`aetherkin:jewel-*`), and branching JSON recipes | Standard `fangforge*` `ITreeAttribute` weapon/socket schema + `ObjectCache["fangforge.weaponTraits"]` |
| **Armor Sets & Spheres** | Generic `ItemUpgradableArmor` (Lv 1–5 Armor Spheres) + `EntityBehaviorArmorSetBonus` engine (`"fangforge-armorset"`) | Ships 9 Aetherkin armor sets (27 pieces), 3 Resonance Armor Spheres, and 2pc/3pc affinity bonus pack definitions | `config/fangforge/packs/aetherkin_armor.json` + `ObjectCache["fangforge.armorBonuses"]` |
| **Architecture & Ordnance** | Generic `BlockEntityTrophyPlaque` + `ItemHunterBomb` explosive ordnance framework | Ships 8 resonant building suites, Crown Trophy models, creature elemental retaliation & Aetherkin blast ordnance | `fangforgeRecord*` trophy tags + `fangforgeGroundedUntil` grounding signal |

> **Standalone Safety:** Uninstalling **Fang & Forge** leaves Aetherkin 100% playable (creatures, dynamic growth, diets, bonding, riding, ethical sheds); uninstalling Aetherkin leaves **Fang & Forge** 100% playable on vanilla Vintage Story wildlife and temporal horrors.

### Phased Implementation Roadmap

Each phase delivers the generic capability in **[Fang & Forge](https://github.com/KennyG1990/FangAndForge)** (`fangforge`) first, paired immediately with the **Aetherkin Plug-In Pack** slice — testable independently or together in Vintage Story `1.22` with zero Harmony patches:

| Phase | Deliverable Scope | Fang & Forge Core Layer (`fangforge`) | Aetherkin Plug-In Pack Layer (`aetherkin`) | Exit Verification Gate |
|---|---|---|---|---|
| **Phase A** *(Recommended First Slice)* | **Core Materials, Live Harvestable Drops & Crown Scaling** | JSON Pack Loader (`config/fangforge/packs/*.json`), `EntityBehaviorCrownHarvest`, `fangforgePartBreak`, `fangforge:crown-carve` event & vanilla VS creature packs | `EntityBehaviorAetherGrowth` HP scaling + `EntityBehaviorAetherEcology` ethical sheds + 9 `itemtypes/materials/*.json` + `config/fangforge/packs/aetherkin_drops.json` | Fang & Forge works standalone on vanilla bears/wolves/horrors; with Aetherkin loaded, all 17 creatures carve with exact Crown/Indeterminate scaling and bonded sheds yield species parts. |
| **Phase B** | **Creature Armor Sets, Set Bonuses & Lv 1–5 Armor Spheres** | Generic `ItemUpgradableArmor` + `EntityBehaviorArmorSetBonus` + Armor Sphere upgrade flow + vanilla beast armor sets | 9 armor `itemtypes/armor/*.json` (27 pieces), 3 `armorsphere-*` recipes, `config/fangforge/packs/aetherkin_armor.json`, `fangforge.armorBonuses` callbacks | Equipping 2pc/3pc activates bonuses & HUD tooltip; Lv 1 → Lv 5 upgrade preserves durability & scales stats across both vanilla-beast and Aetherkin sets. |
| **Phase C** | **Weapons, 4-Rank Branching Tree & Resonance Sockets** | Generic `CollectibleBehaviorUpgradableWeapon` + Jewel socketing + `BlockEntityUpgradeAnvil` + vanilla beast weapon lines | 6 weapon classes (18 branches), 14 `jewel-*` items, branching upgrade JSON recipes & `fangforge.weaponTraits` callbacks | Iron/Steel bases branch cleanly across Ranks I–IV; socketing/unsocketing Jewels modifies live stats & tooltips cleanly with zero DLL coupling. |
| **Phase D** | **Resonant Building Materials & Crown Trophy Plaques** | Generic `BlockEntityTrophyPlaque` (reads `fangforgeRecord*` stack attributes) + vanilla Trophy Hall blocks | 8 `blocktypes/building/*.json` suites + Aetherkin mounted antlers/horns/crests & plaque variants | Blocks emit proper HSV light / greenhouse warmth / winter heat; Crown Plaques persist & render both vanilla and Aetherkin Crown records across save/reload. |
| **Phase E** | **Creature Elemental Combat & Heavy Hunter Ordnance** | Generic `ItemHunterBomb` explosive/concussive framework (zero player magic) | Natural creature fire/water/storm/crystal retaliation (`AetherElementalAttacks.cs`) + Kiln-Ember Blast Barrels & Prism Flash-Charges | Zero player spells; creatures breathe fire/spit water when provoked; blast barrels & flash-charges crack armor and ground flyers cleanly. |
