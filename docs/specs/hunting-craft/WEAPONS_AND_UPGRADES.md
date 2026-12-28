---
id: weapons-and-upgrades
title: Weapon Forge, Branching Upgrade Tree & Resonance Socket System
category: spec
version: 1.0
status: Design Ready (VS 1.22+)
---

# Weapon Forge, Branching Upgrade Tree & Resonance Socket System

> *Monster Hunter-style weapon progression forged directly onto Vintage Story `1.22` metallurgy: start with familiar Bronze, Iron, or Steel blanks, branch them into creature-affinity lines across **4 Ranks**, and customize every weapon with slottable **Resonance Jewels**.*

---

## 1. Six Weapon Classes (VS `1.22` Combat Grounding)

All weapon classes align with Vintage Story's melee/ranged reach, attack tier, durability, and off-hand shield rules — zero arcade button-mashing, pure readable survival combat:

| Class | Code Prefix | Reach / Range | Swing Speed & Role | Part-Break Affinity |
|---|---|---|---|---|
| **Falx / Curved Blade** | `aetherkin:falx-*` | `2.6` blocks | Fast slash, agile duelist & primary Drifter/Shiver slayer | Tail / Wing / Hide clean cuts |
| **Hunting Spear / Glaive** | `aetherkin:glaive-*` | `3.4` blocks | Long thrust + throwable variant (on Rank I–II) or charged vault-lunge (Rank III–IV) | High-altitude flying targets & Piercing Break |
| **Longbow / Recurve** | `aetherkin:bow-*` | Ranged (`1.0–1.55×` velocity) | Fast draw (*Galewing Recurve*) or high-pierce heavy draw (*Tempest / Dawn-Silk Longbow*) | Antler / Horn / Wing targeting from range |
| **Warhammer / Mace** | `aetherkin:maul-*` | `2.4` blocks | Slow heavy blunt strike, ignores `25%` armor tier penalty, high knockback | **+40% Part-Break** chance on shells, horns & basalt plates |
| **Tower & Buckler Shields** | `aetherkin:shield-*` | Off-hand active/passive block | **Bucklers** (fast parry, low speed penalty, reflect/utility) · **Tower Shields** (massive flat block & elemental ward) | Guard-counter bash triggers blunt Part-Break |
| **Greatblade / Polearm** | `aetherkin:greatblade-*` | `3.2` blocks | Two-handed (disables off-hand), sweeping cleave, highest single-hit burst for Elder Dragon hunts | Severe Cleave Break (`+30%` on Indeterminate beasts) |

---

## 2. The 4-Rank Monster Hunter Upgrade Tree

Every Aetherkin weapon starts from a standard Vintage Story metal weapon (or Resonant Forging Core `aetherkin:weaponcore-resonant` = `clearquartz` + `beeswax` + symbiotic flora oil) and climbs **4 Ranks**. Upgrading **preserves existing Resonance Jewels and restores full durability** (`ITreeAttribute` transfer).

| Rank | Title | Vanilla Metal Equivalent | Attack Tier | Socket Slots | Material Band Required |
|---|---|---|---|---|---|
| **Rank I** | **Novice** | Tin Bronze / Bismuth Bronze | Tier `3` | `1` Socket | Common + Uncommon creature parts |
| **Rank II** | **Tempered** | Iron / Meteoric Iron | Tier `4` | `2` Sockets | Uncommon + Rare creature organs/plates |
| **Rank III** | **Elder** | Steel | Tier `5` | `2` Sockets (`1` Major) | Rare + Mantle / Gem + Steel / Meteoric Iron |
| **Rank IV** | **Sovereign Masterwork** | Beyond Steel (Apex) | Tier `6` | `3` Sockets (`2` Major) | Crown Ancient Heartstone / Mantle + Sovereign Wyrm parts |

### Branching Affinity Tree (Example: Vanilla Falx → 5 Creature Branches)

```mermaid
flowchart LR
    Base["Vanilla Iron / Bronze Falx"]
    Base -->|"aetherkin:fox-fang\n+ fox-phasetuft"| Chrono["Chrono-Edge Falx\n(Temporal · Anti-Drifter)"]
    Base -->|"aetherkin:kiln-obsidianfang\n+ kiln-embercoal"| Kiln["Kiln-Brand Cleaver\n(Pyroclastic · Ember Sear)"]
    Base -->|"aetherkin:prism-wingblade\n+ prism-talonglass"| Prism["Prism-Shard Sabre\n(Quartz · Pierce + Crit)"]
    Base -->|"aetherkin:tide-fang\n+ tide-coralfrill"| Tide["Tide-Fang Cutlass\n(Tidal · Zero Wet Penalty)"]
    Base -->|"aetherkin:lung-jadescale\n+ lung-stormfin"| Storm["Aurelung Gale-Falx\n(Zephyr · Swift Slash)"]

    Storm -->|"Rank III–IV Branch:\nwyrm-antlercrown + wyrm-skygem"| Sov["Sovereign Storm-Glaive\n/ Mountain-Coiler Greatblade"]
```

---

## 3. Complete Weapon Roster (18 Branching Lines Across 6 Classes)

Stats below show **Rank I → Rank IV** progression (`Damage` / `Durability` / `Tier`).

### A. Falx / Curved Blades (`aetherkin:falx-*`)

| Item Code | Display Name | Affinity | Rank I → IV Damage | Rank I → IV Durability | Key Upgrade Materials (R1 / R2 / R3 / R4) | Signature Innate Trait |
|---|---|---|---|---|---|---|
| `aetherkin:falx-chrono` | **Chrono-Edge Falx** | Temporal | `4.8 → 7.4` | `420 → 1650` | `fox-fang` / `fox-chronogland` / `fox-hourglass` / `fox-riftstone` | `+30%` damage vs. Drifters, Shivers & Bowtorns; restores `+1.5%` temporal stability on kill |
| `aetherkin:falx-kiln` | **Kiln-Brand Cleaver** | Pyroclastic | `5.2 → 8.0` | `480 → 1800` | `kiln-obsidianfang` / `kiln-throatsac` / `kiln-hearthruby` / `kiln-magmamantle` | Ignites target for `3s` scorch DoT; right-click on unlit firewood/firepit ignites it like a firestarter |
| `aetherkin:falx-prism` | **Prism-Shard Sabre** | Quartz | `5.0 → 7.6` | `380 → 1550` | `prism-wingblade` / `prism-lens` / `prism-mantle` / `prism-heartstone` | `+1` Attack Tier bonus vs. armored foes (`Tier 7` effective at Rank IV); refracts faint violet light |
| `aetherkin:falx-tide` | **Tide-Fang Cutlass** | Tidal | `4.6 → 7.2` | `440 → 1600` | `tide-fang` / `tide-oilgland` / `tide-crestfin` / `tide-abysspearl` | Full swing speed underwater & in rain; `+25%` damage vs. aquatic/coastal targets |

### B. Hunting Spears & Glaives (`aetherkin:glaive-*`)

| Item Code | Display Name | Affinity | Rank I → IV Damage | Rank I → IV Durability | Key Upgrade Materials (R1 / R2 / R3 / R4) | Signature Innate Trait |
|---|---|---|---|---|---|---|
| `aetherkin:glaive-aurelung` | **Zephyr Storm-Glaive** | Zephyr | `4.5 → 7.1` | `400 → 1550` | `lung-stormfin` / `lung-airbladder` / `lung-galegem` / `wyrm-skygem` | Extended `3.6` block reach; `+20%` damage vs. airborne entities; reduces fall velocity while held |
| `aetherkin:glaive-sovereign` | **Sovereign Storm-Glaive** *(Rank III–IV Apex)* | Zephyr / Storm | `6.8 → 8.8` *(R3–R4)* | `1350 → 2400` | R3: `wyrm-jadeplate` + `wyrm-antlercrown` · R4: `wyrm-skygem` + `wyrm-stormheart` | `3.8` block reach; charged thrust releases a barometric shockwave (`+3` knockback, stuns flyers) |
| `aetherkin:glaive-tide` | **Abyssal Harpoon** | Tidal | `4.4 → 7.0` | `420 → 1500` | `tide-fang` / `tide-filtergill` / `tide-crestfin` / `tide-abysspearl` | Zero drag thrown trajectory through water; retrieves cleanly from underwater targets |
| `aetherkin:glaive-prism` | **Refraction Lance** | Quartz | `4.7 → 7.4` | `380 → 1500` | `prism-talonglass` / `prism-marrow` / `prism-cresthorn` / `prism-heartstone` | High piercing precision (`+25%` Part-Break roll on armored draconids) |

### C. Longbows & Recurves (`aetherkin:bow-*`)

| Item Code | Display Name | Affinity | Rank I → IV Bonus Dmg | Rank I → IV Durability | Key Upgrade Materials (R1 / R2 / R3 / R4) | Signature Innate Trait |
|---|---|---|---|---|---|---|
| `aetherkin:bow-galewing` | **Galewing Recurve** | Zephyr | `+2.2 → +5.0` | `350 → 1450` | `manta-cartilage` / `manta-ozonesac` / `manta-velum` / `manta-skypearl` | `25%` faster draw time; arrows fly flatter with `+30%` velocity in wind/rain |
| `aetherkin:bow-lumen` | **Dawn-Silk Longbow** | Lumen | `+2.0 → +4.6` | `380 → 1500` | `moth-silk` / `moth-antennae` / `moth-sunsilk` / `moth-lumenpearl` | Arrows leave a `12s` bioluminescent light trail illuminating dark caves & twilight sky-hunts |
| `aetherkin:bow-tempest` | **Tempest Whisker-Bow** | Zephyr / Storm | `+2.6 → +5.8` | `420 → 1800` | `lung-whisker` / `lung-ceruleanmane` / `lung-galegem` / `wyrm-antlercrown` | Highest long-range punch; high-charge shots pierce `1` target and trigger airborne stagger |

### D. Warhammers & Maces (`aetherkin:maul-*`)

| Item Code | Display Name | Affinity | Rank I → IV Damage | Rank I → IV Durability | Key Upgrade Materials (R1 / R2 / R3 / R4) | Signature Innate Trait |
|---|---|---|---|---|---|---|
| `aetherkin:maul-kiln` | **Slag-Iron Furnace Maul** | Pyroclastic | `5.8 → 9.2` | `550 → 2100` | `kiln-slagclaw` / `kiln-marrow` / `kiln-hearthruby` / `kiln-magmamantle` | Heavy blunt stun + ember burst; doubles as a Tier `5` emergency smithing/crushing hammer |
| `aetherkin:maul-moss` | **Mossback Bastion Maul** | Lumen / Sylvan | `5.4 → 8.6` | `720 → 2600` | `moss-carapace` + `moss-bogclaw` / `moss-rootplate` / `moss-heartwood` / `moss-elderdome` | Highest weapon durability in Aetherkin; `+45%` Part-Break chance; slowly self-repairs `+1` dur/min in sunlight |

### E. Tower & Buckler Shields (`aetherkin:shield-*`)

| Item Code | Display Name | Type / Affinity | Rank I → IV Flat Block (Active / Passive) | Rank I → IV Durability | Key Upgrade Materials (R1 / R2 / R3 / R4) | Signature Innate Trait |
|---|---|---|---|---|---|---|
| `aetherkin:shield-kiln` | **Basalt Tower Shield** | Tower · Pyroclastic | `8.5/5.0 → 14.5/9.0` | `650 → 2400` | `kiln-basaltplate` / `kiln-throatsac` / `kiln-hearthruby` / `kiln-magmamantle` | Blocks fire/lava splash completely; active blocks sear melee attackers |
| `aetherkin:shield-moss` | **Carapace Bastion Shield** | Tower · Sylvan | `8.0/5.5 → 14.0/9.5` | `850 → 3000` | `moss-carapace` / `moss-rootplate` / `moss-heartwood` / `moss-elderdome` | Highest passive protection & durability; zero knockback while sneaking with shield raised |
| `aetherkin:shield-prism` | **Prism Refraction Buckler** | Buckler · Quartz | `5.5/3.0 → 10.5/6.0` | `420 → 1650` | `prism-carapace` / `prism-lens` / `prism-mantle` / `prism-heartstone` | Zero walk-speed penalty; timed active block reflects `35%` incoming melee/projectile damage |

### F. Greatblades & Polearms (`aetherkin:greatblade-*`)

| Item Code | Display Name | Affinity | Rank I → IV Damage | Rank I → IV Durability | Key Upgrade Materials (R1 / R2 / R3 / R4) | Signature Innate Trait |
|---|---|---|---|---|---|---|
| `aetherkin:greatblade-prism` | **Amethyst Wyvern Greatblade** | Quartz | `6.6 → 10.4` | `480 → 1950` | `prism-wingblade` / `prism-marrow` / `prism-mantle` / `prism-heartstone` | Wide `110°` horizontal cleave; bonus damage against high-HP Indeterminate targets (`≥ 100 HP`) |
| `aetherkin:greatblade-sovereign` | **Mountain-Coiler Greatblade** *(Rank III–IV Apex)* | Zephyr / Storm | `8.8 → 12.2` *(R3–R4)* | `1600 → 2800` | R3: `wyrm-jadeplate` + `wyrm-antlercrown` · R4: `wyrm-coiler-mantle` + `wyrm-stormheart` | Pinnacle Elder Dragon weapon; sweeping storm arc deals bonus damage during rain/wind/temporal storms |

---

## 4. Resonance Socket & Jewel/Charm System

Inspired directly by Monster Hunter Decorations, every Aetherkin weapon exposes **1–3 Resonance Sockets** (`Rank I: 1`, `Rank II: 2`, `Rank III: 2 [1 Major]`, `Rank IV: 3 [2 Major]`). Players craft **Resonance Jewels** (`aetherkin:jewel-*`) from creature organs, gems, clear quartz, and symbiotic flora, then slot or extract them cleanly at a **Resonance Anvil** (or crafting grid with a chisel — zero jewel destruction!).

| Item Code | Display Name | Slot Size | Crafting Core | VS-Native Combat / Survival Effect |
|---|---|---|---|---|
| `aetherkin:jewel-chronocalm` | **Chrono-Calm Jewel** | Standard | `fox-chronogland` + `aetherbloom` | `+1.0%` temporal stability restored per hit (`3s` cooldown) |
| `aetherkin:jewel-riftbane` | **Rift-Bane Jewel** | Major | `prism-lens` + `fox-hourglass` | `+25%` bonus damage vs. Drifters, Shivers, Bowtorns & Locusts |
| `aetherkin:jewel-embersear` | **Ember-Sear Jewel** | Standard | `kiln-embercoal` + `cinderwort` | `+1.5` fire damage + ignites dry blocks/campfires on sneak-use |
| `aetherkin:jewel-furnace` | **Furnace-Core Jewel** | Major | `kiln-throatsac` + `kiln-hearthruby` | `+20%` damage in cold climates (`< 5 °C`) & warms holder `+3 °C` while unsheathed |
| `aetherkin:jewel-lumen` | **Lantern-Trail Jewel** | Standard | `moth-wingscale` + `canopyglowmoss` | Emits warm HSV light (`level 9`) while held; marks struck foes for `15s` |
| `aetherkin:jewel-vitality` | **Nectar-Vitality Jewel** | Major | `moth-nectargland` + `moss-sporecap` | Restores `+0.8 HP` on killing blow (scales gently with healing effectiveness) |
| `aetherkin:jewel-tidal` | **Current-Strider Jewel** | Standard | `tide-dewclaw` + `tideglasskelp` | `+25%` swim speed while weapon/shield is equipped in active or off-hand |
| `aetherkin:jewel-updraft` | **Updraft-Feather Jewel** | Standard | `lung-stormfin` + `cloudspirereed` | `-35%` fall damage while held; slight jump-height boost (`+0.15` blocks) |
| `aetherkin:jewel-breaker` | **Part-Breaker Jewel** | Standard | `moss-bogclaw` + `kiln-slagclaw` | `+25%` Part-Break trigger rate on adult Aetherkin hunts |
| `aetherkin:jewel-carver` | **Master-Carver Jewel** | Standard | `fox-fang` + `prism-talonglass` | Socketable in weapons or **Aetherkin Knives**: `+1` bonus carve pull & `+15%` rare roll |
| `aetherkin:jewel-enduring` | **Amber-Enduring Jewel** | Standard | `moss-ambersap` + `game:clearquartz` | `25%` chance on strike or block to consume `0` durability |
| `aetherkin:jewel-starlight` | **Starlight-Edge Jewel** | Standard | `manta-finspur` + `manta-ozonesac` | `+12%` attack speed / bow draw speed during twilight & night hours |
| `aetherkin:jewel-skygem` | **Sovereign Storm Jewel** | Major | `wyrm-skygem` + `lung-galegem` | `+1.5` flat damage + `+1` Attack Tier during rain, snow, wind, or temporal storms |
| `aetherkin:jewel-apex` | **Mountain-Coiler Heart Jewel** | Major | `wyrm-stormheart` + `prism-heartstone` | `+15%` all damage, `20%` durability save, and `+10%` resistance to temporal stability drain |

---

## 5. Vintage Story `1.22` Technical Blueprint (Fang & Forge Core + Aetherkin Plug-In, Zero Harmony)

To keep **[Fang & Forge](https://github.com/KennyG1990/FangAndForge)** (`fangforge`) and **Aetherkin** cleanly decoupled with **zero compile-time DLL references** in either direction, weapon progression is split strictly into **Fang & Forge Core Engine** vs. **Aetherkin Data & Trait Plug-In**:

### Shared `ITreeAttribute` Schema on Weapon `ItemStack.Attributes`
```json
{
  "fangforgeRank": 3,
  "fangforgeMaxSockets": 2,
  "fangforgeMajorSockets": 1,
  "fangforgeSockets": ["aetherkin:jewel-riftbane", "aetherkin:jewel-enduring"],
  "fangforgePartBreakKills": 14,
  "fangforgeForgedBy": "PlayerName"
}
```
*(Stored under standard `fangforge*` keys in **Fang & Forge** so vanilla-beast weapons and Aetherkin weapons share the exact same upgrade anvil, tooltip renderer, and jewel sockets!)*

### Layer 1: Fang & Forge Core Engine (`fangforge`)
1. **`CollectibleBehaviorUpgradableWeapon` (`fangforge:upgradableweapon`):**
   - Owns `GetAttackPower`, `GetAttackRange`, Rank `1–4` scaling, Part-Break flag assignment (`target.WatchedAttributes.SetBool("fangforgePartBreak", true)`), durability-save rolls, and Monster Hunter-style tooltip rendering (`★★★☆ Elder` + `[◆ Rift-Bane] [◇ Amber-Enduring] [○ Empty]`).
   - Evaluates generic JSON-driven jewel/trait modifiers (flat damage, damage vs. entity tag, weather/underwater multipliers, durability preserve) directly without needing mod-specific C#.
   - Exposes a lightweight runtime delegate bus on `api.ObjectCache["fangforge.weaponTraits"]` (`Dictionary<string, Action<ITreeAttribute>>`) so expansion packs can register custom on-hit or right-click effects with zero DLL coupling.
2. **`ItemSocketCharm` (`fangforge`):** Generic base class for all slottable Jewels/Charms (`attributes.socketProps`: `slotSize`, `traitKey`, `magnitude`).
3. **Dual Upgrade & Socketing Flow:** Supports both 3×3 grid crafting (`OnCreatedByCrafting` preserving `fangforgeSockets` & `fangforgeForgedBy`) and the interactive **`BlockEntityUpgradeAnvil`** (right-click weapon onto anvil, right-click jewel to slot, sneak + chisel to extract without destroying jewels).

### Layer 2: Aetherkin Expansion Pack (`assets/aetherkin/` + optional bridge in `src/`)
- **Pure JSON Assets (`assets/aetherkin/config/fangforge/packs/aetherkin_weapons.json`):** Registers the 18 Aetherkin weapon branches (`aetherkin:{class}-*`), 14 Resonance Jewels (`aetherkin:jewel-*`), and branching recipes referencing `fangforge:upgradableweapon`.
- **Zero-DLL Trait Bridge (`AetherFangForgeBridge.cs`):** At startup, checks `api.ModLoader.IsModEnabled("fangforge")`; if active, registers Aetherkin-only special hit callbacks (e.g., `aetherkin:temporal_stability_on_kill`, `aetherkin:sovereign_storm_shockwave`, `aetherkin:kiln_ignite_block`, `aetherkin:lumen_arrow_trail`) into `api.ObjectCache["fangforge.weaponTraits"]`. When **Fang & Forge** is absent, the bridge rests cleanly with zero errors.
