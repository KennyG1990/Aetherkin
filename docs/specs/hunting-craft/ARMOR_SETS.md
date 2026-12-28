---
id: armor-sets
title: Creature Armor Sets, Set Bonuses & Lv 1–5 Armor Sphere Upgrades
category: spec
version: 1.0
status: Design Ready (VS 1.22+)
---

# Creature Armor Sets, Set Bonuses & Armor Sphere Upgrades

> *Nine complete 3-piece Vintage Story armor sets (**Head / Body / Legs** = 27 armor pieces) covering all 8 adult families plus the pinnacle **Sovereign Wyrm Elder Dragon Set**, paired with authentic Monster Hunter **2-Piece / 3-Piece Set Bonuses** and **Lv 1 → Lv 5 Armor Sphere Upgrades**.*

---

## 1. Complete 9-Set Stat Matrix (Base Lv 1 Values)

Vintage Story `1.22` armor uses `protectionTier`, `relativeProtection` (`0.0–0.99`), `flatDamageReduction`, `maxDurability`, `statModifiers` (`healingeffectivness`, `hungerrate`, `walkspeed`), and `warmth` (`°C` per piece; full 3-piece total shown below).

| Set Code (`armor-{slot}-{set}`) | Display Name | Source Creature | Weight / Tier | Rel. Prot. | Flat DR | Piece Durability (H / B / L) | Walk Speed | Hunger Rate | Heal Penalty | 3pc Winter Warmth |
|---|---|---|---|---|---|---|---|---|---|---|
| `chrono` | **Chrono-Shroud** | `chronofox` | Light · **Tier 2** | `68%` | `0.55` | `520 / 680 / 560` | `+4%` | `+0%` | `-5%` | `+6.5 °C` |
| `lumen` | **Lumen-Weave** | `lumenmoth` | Light · **Tier 2** | `64%` | `0.50` | `480 / 620 / 520` | `+6%` | `-5%` | `+10%` *(bonus!)* | `+5.0 °C` |
| `tide` | **Tide-Scale** | `tidehound` | Medium · **Tier 3** | `76%` | `0.85` | `780 / 980 / 820` | `+0%` | `+5%` | `-10%` | `+7.0 °C` *(waterproof)* |
| `galewing` | **Galewing Raiment** | `galewingmanta` | Light-Med · **Tier 3** | `74%` | `0.80` | `740 / 920 / 780` | `+8%` | `+3%` | `-8%` | `+4.5 °C` |
| `moss` | **Mossback Bastion** | `mossback` | Heavy · **Tier 4** | `88%` | `1.55` | `1500 / 1950 / 1600` | `-10%` | `+12%` | `-12%` | `+6.0 °C` |
| `kiln` | **Kiln-Plate** | `kilndrake` | Heavy · **Tier 4** | `90%` | `1.70` | `1350 / 1750 / 1450` | `-8%` | `+14%` | `-18%` | **`+11.0 °C`** *(Radiant)* |
| `prism` | **Prism-Mail** | `prismwyvern` | Med-Heavy · **Tier 4** | `86%` | `1.40` | `1150 / 1480 / 1220` | `-3%` | `+9%` | `-12%` | `+4.0 °C` |
| `aurelung` | **Aurelung Sky-Brigandine** | `aurelung` | Medium · **Tier 4** | `84%` | `1.35` | `1100 / 1420 / 1180` | `+5%` | `+6%` | `-10%` | `+6.5 °C` |
| `sovereign` | **Sovereign Stormguard** | `sovereignwyrm` | Apex Heavy · **Tier 5** | **`95%`** | **`2.35`** | `2200 / 2850 / 2350` | `+4%` | `+6%` | `-10%` | `+9.5 °C` |

---

## 2. Set Recipes & 2-Piece / 3-Piece Set Bonuses

Every armor set uses **Common/Uncommon** parts for Boots/Legs & Helm so players can craft pieces early, and saves **Rare / Mantle** centerpieces for the Body armor or apex pieces.

### 1. Chrono-Shroud (`aetherkin:armor-{head,body,legs}-chrono`) — *Temporal Scout*
- **Head (Cowl):** `2× fox-pelt` + `3× fox-phasetuft` + `1× fox-tailplume` + `2× game:flaxtwine`
- **Body (Mantle):** `4× fox-pelt` + `2× fox-chronogland` + `1× fox-hourglass` + `2× game:leather-normal-*`
- **Legs (Stalkers):** `2× fox-pelt` + `2× fox-dewclaw` + `2× fox-phasetuft` + `2× game:flaxtwine`
- **2-Piece Bonus (*Quiet Horizon*):** `-45%` ambient temporal stability drain in unstable areas & caves; stealth detection radius reduced by `25%`.
- **3-Piece Bonus (*Phase-Walker*):** Faint violet twilight sight boost in darkness (`+3` personal ambient contrast), soft emissive trim, and `+15%` movement speed during Temporal Storms.

### 2. Lumen-Weave (`aetherkin:armor-{head,body,legs}-lumen`) — *Lantern Herbalist*
- **Head (Antenna Hood):** `3× moth-silk` + `1× moth-antennae` + `2× moth-pollen`
- **Body (Sun-Silk Coat):** `5× moth-silk` + `3× moth-wingscale` + `1× moth-sunsilk` + `2× moth-chitin`
- **Legs (Velvet Greaves):** `3× moth-silk` + `2× moth-chitin` + `2× moth-wingscale`
- **2-Piece Bonus (*Living Lantern*):** Emits warm hands-free bioluminescent light (`HSV level 11`, zero fuel!) around the wearer; zero sprint hunger penalty.
- **3-Piece Bonus (*Canopy Grace*):** Featherweight stride (`+6%` walk speed, `-35%` fall damage), `+20%` forage/harvest yield on wild flora & mushrooms, and gentle passive bandage efficiency (`+10%` healing).

### 3. Tide-Scale (`aetherkin:armor-{head,body,legs}-tide`) — *Amphibious Diver*
- **Head (Reef Helm):** `2× tide-pelt` + `2× tide-coralfrill` + `1× tide-filtergill`
- **Body (Waterproof Brigandine):** `4× tide-pelt` + `2× tide-oilgland` + `1× tide-crestfin` + `2× game:ingot-tinbronze`
- **Legs (Webbed Greaves):** `2× tide-pelt` + `3× tide-dewclaw` + `2× tide-coralfrill`
- **2-Piece Bonus (*Salt-Proof*):** Immunity to wet cold-debuff in rain/water (`bodytemp` stays dry); `+35%` swim speed.
- **3-Piece Bonus (*Brine-Breather*):** `2.5×` underwater oxygen duration, clear underwater visibility boost, and `+15%` damage when fighting in or near water.

### 4. Galewing Raiment (`aetherkin:armor-{head,body,legs}-galewing`) — *Sky-Rider & Archer*
- **Head (Streamer Coif):** `2× manta-hide` + `2× manta-finspur` + `1× manta-ribbon`
- **Body (Wing-Cloak):** `4× manta-membrane` + `2× manta-cartilage` + `1× manta-velum` + `1× manta-ozonesac`
- **Legs (Thermal Striders):** `3× manta-hide` + `2× manta-cartilage` + `2× manta-membrane`
- **2-Piece Bonus (*Ridge-Runner*):** Zero sprint hunger penalty; `+20%` jump height and `+25%` air control.
- **3-Piece Bonus (*Thermal Glide*):** `-70%` fall damage; holding Jump while airborne glides smoothly (matching vanilla glider lift without consuming a backpack slot!), plus `+15%` sky-mount cruise speed when riding any Aetherkin mount.

### 5. Mossback Bastion (`aetherkin:armor-{head,body,legs}-moss`) — *Living Fortress*
- **Head (Spore-Crest Helm):** `3× moss-scute` + `2× moss-carapace` + `2× moss-sporecap`
- **Body (Root-Bound Cuirass):** `4× moss-carapace` + `2× moss-rootplate` + `1× moss-heartwood` + `2× moss-ambersap`
- **Legs (Bog-Iron Greaves):** `3× moss-carapace` + `2× moss-bogclaw` + `2× moss-scute`
- **2-Piece Bonus (*Rooted Stance*):** `-60%` incoming knockback; armor slowly regenerates `+2` durability per in-game hour while standing outdoors in rain or daylight.
- **3-Piece Bonus (*Symbiotic Carapace*):** Slow passive nutrition preservation (`-20%` hunger rate overall, neutralizing heavy-armor hunger penalty) and gentle spore-mending (`+0.5 HP` every `10s` while standing still at `Satiety ≥ 60%`).

### 6. Kiln-Plate (`aetherkin:armor-{head,body,legs}-kiln`) — *Volcanic Juggernaut*
- **Head (Basalt Visor):** `3× kiln-basaltplate` + `2× kiln-cinderscale` + `2× kiln-obsidianfang` + `2× game:plate-iron`
- **Body (Furnace Cuirass):** `5× kiln-basaltplate` + `2× kiln-throatsac` + `1× kiln-hearthruby` + `3× game:plate-iron`
- **Legs (Slag-Iron Greaves):** `3× kiln-basaltplate` + `2× kiln-slagclaw` + `2× kiln-embercoal` + `2× game:plate-iron`
- **2-Piece Bonus (*Hearth-Forged*):** `75%` fire & boiling-water damage reduction; `+11.0 °C` continuous radiant winter warmth (thrive in `-25 °C` blizzards without a fur coat).
- **3-Piece Bonus (*Crucible Resilience*):** Complete immunity to burn DoT & firepit contact damage; forged high-temper durability (`20%` chance hits deal `0` armor wear); smithing & bloomery tasks consume `25%` less hammer durability.

### 7. Prism-Mail (`aetherkin:armor-{head,body,legs}-prism`) — *Refractive Rift-Breaker*
- **Head (Spire Sallet):** `3× prism-shardscale` + `1× prism-cresthorn` + `1× prism-lens` + `2× game:chain-iron`
- **Body (Violet Hauberk):** `5× prism-carapace` + `2× prism-marrow` + `1× prism-mantle` + `3× game:chain-iron`
- **Legs (Faceted Chausses):** `3× prism-carapace` + `2× prism-wingblade` + `2× prism-talonglass` + `2× game:chain-iron`
- **2-Piece Bonus (*Prismatic Deflection*):** `25%` of incoming melee damage is reflected back as piercing quartz shards; `-30%` damage from Bowtorn projectiles & Locusts.
- **3-Piece Bonus (*Rift-Hardened Lattice*):** `-55%` temporal stability loss from nearby rifts and Drifter strikes; standing near clear quartz or a bonded Prism Wyvern recharges armor reflection burst.

### 8. Aurelung Sky-Brigandine (`aetherkin:armor-{head,body,legs}-aurelung`) — *Storm-Rider*
- **Head (Cerulean Coronet):** `3× lung-jadescale` + `1× lung-ceruleanmane` + `2× lung-whisker` + `1× game:plate-meteoriciron`
- **Body (Cloud-Plate Coat):** `5× lung-jadescale` + `2× lung-skyplate` + `1× lung-galegem` + `2× lung-airbladder`
- **Legs (Gale Chausses):** `3× lung-jadescale` + `2× lung-stormfin` + `3× lung-cloudtuft` + `1× game:plate-meteoriciron`
- **2-Piece Bonus (*Cloud-Step*):** Zero wind-pushback during storms; `-65%` fall damage; `+5%` walk speed.
- **3-Piece Bonus (*Tempest Rider*):** `+25%` flight stamina & ascend speed on mounted `Aurelung` / `Sovereign Wyrm`; `+15%` weapon damage while airborne or in rain/thunderstorms.

### 9. Sovereign Stormguard (`aetherkin:armor-{head,body,legs}-sovereign`) — *Elder Dragon Apex*
- **Head (Tempest Crown Helm):** `3× wyrm-jadeplate` + `1× wyrm-antlercrown` + `2× lung-ceruleanmane` + `2× game:plate-steel`
- **Body (Mountain-Coiler Plate):** `5× wyrm-jadeplate` + `1× wyrm-coiler-mantle` + `1× wyrm-skygem` + `3× game:plate-steel`
- **Legs (Imperial Greaves):** `4× wyrm-jadeplate` + `2× lung-skyplate` + `2× lung-stormfin` + `2× game:plate-steel`
- **2-Piece Bonus (*Mountain-Coiler's Poise*):** **Complete fall-damage immunity** (`0.0×`), immune to wind pushback, and `+30%` glide lift & sky-mount speed.
- **3-Piece Bonus (*Sovereign of the Storm*):** `-70%` Temporal Storm stability drain, `+12%` all weapon damage, luminous jade-gold aura (`HSV level 10`), and wild Stage I–II Aetherkin become naturally calm around the wearer (`+15` starting bond Trust!).

---

## 3. Monster Hunter Armor Upgrade Levels (`Lv 1` → `Lv 5`)

One of Monster Hunter's best ideas is **Armor Spheres** so players who love the aesthetics or utility of an early set (*Chrono-Shroud*, *Lumen-Weave*, *Tide-Scale*) can upgrade it all the way into endgame protection instead of throwing it in a chest!

### Resonance Armor Spheres (`assets/aetherkin/itemtypes/armorsphere.json`)

| Item Code | Display Name | Crafting Recipe | Upgrades Armor Levels |
|---|---|---|---|
| `aetherkin:armorsphere-quartz` | **Resonance Armor Sphere** | `2× game:clearquartz` + `1× game:beeswax` + `2×` any Common creature scale/pelt/scute | **Lv 1 → Lv 2** & **Lv 2 → Lv 3** |
| `aetherkin:armorsphere-marrow` | **Tempered Marrow Sphere** | `1× armorsphere-quartz` + `1× prism-marrow` OR `kiln-marrow` OR `lung-skyplate` | **Lv 3 → Lv 4** |
| `aetherkin:armorsphere-heartstone` | **Sovereign Heartstone Sphere** | `1× armorsphere-marrow` + `1× wyrm-skygem` OR any Crown Ancient Heartstone/Mantle | **Lv 4 → Lv 5** *(Masterwork)* |

### Per-Level Scaling Table (Applies to ALL 9 Armor Sets)

| Armor Level | Upgrade Cost (Per Piece) | Protection Tier Bonus | Relative Protection Bonus | Flat DR Bonus | Durability Mult | Bonus Perk |
|---|---|---|---|---|---|---|
| **Lv 1** *(Forged)* | Base craft | `+0` | `+0%` | `+0.00` | `1.00×` | Base 2pc/3pc set bonuses |
| **Lv 2** *(Tempered)* | `1× armorsphere-quartz` + `2×` family Common part | `+0` | `+3%` | `+0.20` | `1.20×` | `-2%` hunger/heal penalties |
| **Lv 3** *(Hardened)* | `2× armorsphere-quartz` + `1×` family Rare part | **`+1 Tier`** *(cap Tier 5)* | `+6%` | `+0.45` | `1.45×` | Unlocks `1` standard Armor Jewel Socket *(Phase C cross-hook)* |
| **Lv 4** *(Elder-Infused)* | `1× armorsphere-marrow` + `1×` family Mantle/Gem | `+1 Tier` *(cap Tier 5)* | `+9%` | `+0.75` | `1.75×` | `+1.5 °C` warmth & `-25%` movement penalty |
| **Lv 5** *(Crown Masterwork)* | `1× armorsphere-heartstone` + `1×` family Crown Ancient | **`+2 Tiers`** *(cap Tier 5; Sovereign reaches Tier 6!)* | **`+12%`** *(cap `96%`)* | **`+1.15`** | **`2.15×`** | Amplifies 3-Piece Set Bonus by `+25%` + subtle gold-crown sheen on tooltip |

> *Result:* A Lv 5 Masterwork **Chrono-Shroud** climbs from Tier `2` (`68%`) to **Tier `4` (`80%`, `1.70` Flat DR, `~1460` body durability)** — genuinely steel-viable for deep Temporal Rift expeditions while keeping its lightweight scout mobility and *Phase-Walker* set bonus!

---

## 4. Vintage Story `1.22` Technical Blueprint (Fang & Forge Core + Aetherkin Plug-In, Zero Harmony)

Armor upgrades and 2pc/3pc set bonuses follow the exact same **two-mod zero-DLL boundary** so **[Fang & Forge](https://github.com/KennyG1990/FangAndForge)**'s standalone vanilla-beast armor sets (*Ursine Warplate*, *Packhunter Pelt*, *Rust-Bane Horror Mail*) and all 9 Aetherkin sets run on one shared engine:

### Layer 1: Fang & Forge Core Engine (`fangforge`)
1. **`ItemUpgradableArmor : ItemWearable` & `CollectibleBehaviorArmorUpgrade` (`fangforge:armorupgrade`):**
   - Stores standard `"fangforgeArmorLevel"` (`1–5`), `"fangforgeArmorSet"` (e.g., `"aetherkin:sovereign"`), and `"fangforgeArmorSocket"` in `ItemStack.Attributes`.
   - Dynamically scales `maxDurability`, `protectionTier`, `relativeProtection`, `flatDamageReduction`, and `warmth`, and renders Lv `1–5` upgrade stars + active `2/3` or `3/3` set bonus readout in `GetHeldItemInfo`.
2. **`EntityBehaviorArmorSetBonus` (`fangforge:armorsetbonus`, attached to `EntityPlayer` on server & client):**
   - Re-evaluates equipped `ArmorHead` / `ArmorBody` / `ArmorLegs` only on `SlotModified` (zero per-frame inventory scanning!).
   - Applies standard JSON-declared `entity.Stats.Set(...)` modifiers (`walkspeed`, `hungerrate`, `healingeffectivness`, `meleeWeaponsDamage`, `rangedWeaponsSpeed`) and generic defensive hooks (fall reduction, fire resistance, knockback resistance, swim/oxygen, light level, warmth) under source key `"fangforge-armorset"`.
   - Publishes an optional custom-bonus registry on `api.ObjectCache["fangforge.armorBonuses"]` for expansion-specific effects.

### Layer 2: Aetherkin Expansion Pack (`aetherkin`)
- **Declarative JSON Set Pack (`assets/aetherkin/itemtypes/armor/` + `assets/aetherkin/config/fangforge/packs/aetherkin_armor.json`):** Defines all 27 armor pieces, 3 Resonance Armor Sphere recipes, and JSON-driven stat/resistance bonuses for all 9 sets.
- **Zero-DLL Bonus Bridge (`AetherFangForgeBridge.cs`):** Registers Aetherkin-unique set callbacks (such as *Sovereign of the Storm*'s wild-Aetherkin calm trust bonus, *Aurelung/Galewing* sky-mount cruise boost, and *Prism-Mail*'s quartz damage reflection) into `api.ObjectCache["fangforge.armorBonuses"]` only when `fangforge` is loaded.
