---
id: aetherkin:pyroclastwyvern
common_name: Pyroclast Wyvern
binomial: Calderadraco basalticus
family: Caldera Draconidae
stage: Stage II (Volcanic Basalt Wyvern & Indeterminate Elder)
affinity: Pyroclastic / Kiln
habitat_tier: Sky
tameable: true
rideable: true
status: Live Prototype
---

# Pyroclast Wyvern (*Calderadraco basalticus*)

> *Obsidian-plated wings veined with molten amber ride searing caldera thermals, casting drifting ash-haze and volcanic heat-domes across basalt ridges.*

## Infobox

| Field | Value |
|---|---|
| **Mod ID** | `aetherkin:pyroclastwyvern` |
| **Scientific Name** | *Calderadraco basalticus* |
| **Family & Stage** | Caldera Draconidae — Stage II / Indeterminate Elder (Volcanic Basalt Wyvern) |
| **Resonance Affinity** | Pyroclastic / Kiln |
| **Role** | Rideable Heavy Thermal Sky-Mount, Volcanic Heat-Dome Maker & Armored Blunt-Weak Boss Quarry |
| **Size & Weight Range** | Starts at `~4.22–6.16` blocks (`0.96×–1.40×`, `311–813 kg`) and **grows with age up to `~17.6` blocks** (`4.00×`, `11,832 kg`) · **Indeterminate Elder Morphology:** grows branched obsidian anvil-horns, symmetric volcanic wing-spurs, saddle-clear magma chimneys & triple-flail molten basalt mace tail |
| **Vitality** | `88` HP · Fall Damage Multiplier `0.0` |
| **Atlas Core Flight Physics** | Class I `AerodynamicWing` (`345 kg` dry base mass, `72.0 m²` wing area, AR `6.4`, `C_D0: 0.041`, `C_Lmax: 2.35`, `T/W: 2.40`, cruise `11.2 b/s`) — broad high-thrust volcanic wing planform engineered for heavy climb & thermal soaring |
| **Microclimate Forcing** | Localized volcanic **`heatwave`** (`30.0` block base radius up to `~72.8` blocks on agitated `4.0×` Elders, global cap `76`, `+22.0°C` heat-dome, `7.5 b/s` ash-wind, `+1.8 b/s` rising thermal updraft, `0.0` rain, `0.62` ash haze, `0.15` volcanic static lightning) via `AetherWeatherManager` |
| **Procedural Rig** | `AetherRigProfile.PyroclastWyvern()` — 3-joint heavy volcanic wing banking (`32°`), `AirbrakeFlare` stall cup, cascading 4-link flail tail spring, curved anvil horn chains & gaze lock (`20` blocks) |
| **Spawn Climate** | `4°C` to `42°C` · Rain `0.0–0.65` (Basalt Cliffs, Volcanic Ridges, Dry Highlands & Caldera Spires) |
| **Natural Density** | Worldgen `0.022` tries/chunk · Solitary (`groupSize 1`, companions: `cinderwhelp`) · Runtime max `3` (chance `0.0022`) |
| **Activity Peak** | All-Day (soars volcanic thermals day and night, glowing vividly against dark storm skies) |
| **Diet** | Charcoal, coal, raw meat, poultry, clear quartz & ores (`charcoal`, `coal`, `meat`, `redmeat`, `poultry`, `clearquartz`, `ore`) |
| **Taming Requirement** | Hand-feed to `80` Trust + **Brass Resonance Prism** (strictly unrideable while wild!), or ascend a bonded [Cinder Whelp](cinder-whelp.md) with a **Tideglass Sky-Harness** |
| **Ascension Line** | [Cinder Whelp](cinder-whelp.md) (Stage I) → **Pyroclast Wyvern** (Stage II / Indeterminate Elder up to `4.0×`) |
| **Implementation Status** | **Live Prototype** (spawns naturally & verified in VS `1.22.8` with localized volcanic heatwaves, Atlas flight physics, Elder morphology, molten cinder-cone retaliation & Fang & Forge Blunt-Maul pack) |

---

## 1. Overview & Field Identification

The **Pyroclast Wyvern** is an imposing, obsidian-armored apex wyvern of basalt cliffs and arid volcanic highlands — instantly unmistakable by its wide ash-charcoal wings laced with glowing molten fissures and its heavy club-spiked basalt tail-flail.

- **Silhouette & Coloration:** Dark basalt-charcoal armor scutes over warm ash-slate underbelly, sweeping 3-joint dark wings lit from within by **glowing molten-amber membrane veins** (`"glow": 185–225`), twin heavy outward-curved **obsidian anvil brow-horns**, glowing fiery-amber slit eyes (`"glow": 240`), dorsal ember vents (`"glow": 210`), a fitted oiled-leather saddle, and a heavy 4-segment tail terminating in a **chunky spiked volcanic basalt flail-mace**.
- **Vocalizations & Ambient Tells:** Deep, anvil-resonant `caldera-draconidae` 6-mood voice (`basePitch: 0.74`, range `36` blocks) combining furnace-roar angry warnings, deep volcanic rumbles, and resonant contact calls; constantly sheds drifting incandescent ember motes.
- **Lookalikes:** Winged, aerial, and far longer-tailed than the ground-bound forge-guardian [Kiln Drake](kiln-drake.md), and armored in charcoal basalt & ember orange rather than golden sand-sails ([Sirocco Drake](sirocco-drake.md)).

---

## 2. Lore & Ecological Origins

Unlike the terrestrial [Kiln Drake](kiln-drake.md) that burrows into slag heaps, **Caldera Draconidae** evolved immense `72 m²` volcanic wing sails to ride the searing convective plumes rising from basalt fissures (see [World Lore — Resonant Microclimates](../WORLD_LORE.md)). By venting superheated mineral gases from their internal **Molten Cinder-Sacs** (`aetherkin:pyro-magmasac`), a Pyroclast Wyvern surrounds itself with a localized `+22°C` volcanic **heatwave & ash-haze plume**, thinning surrounding air into rising convective columns while keeping frost at bay even atop icy mountain peaks.

Master hunters forge cracked **Caldera Anvil-Horns** and **Obsidian Flail-Spikes** into the **Pyroclast Caldera-Maul** — a devastating blunt Monster Hunter great-hammer built to shatter heavy carapaces and horn crowns.

---

## 3. Anatomy, Motion & Behavior

Built on a native 52-cuboid winged wyvern rig powered by `AetherProceduralRig`, `EntityBehaviorAetherFlight`, and `AetherElderMorphology`:

- **Atlas Core Volcanic Aerodynamics:** Flies as a heavy Class I `AerodynamicWing` (`345 kg` dry base mass, `72.0 m²` wing area, AR `6.4`, `C_Lmax: 2.35`, high `T/W: 2.40`, cruise `11.2 b/s`), climbing steeply out of deep canyons and responding physically to altitude air-density lapse, rider armor mass, and Fang & Forge wing-shred grounding.
- **Volcanic Heat-Dome & Updraft Forcing (`AetherWeatherManager`):** Drives a live server-authoritative `heatwave` microclimate (`30.0` block base radius scaling up to `~72.8` blocks on agitated `4.0×` Elders, global cap `76`, `+22.0°C` heat spike, `7.5 b/s` ash wind, `+1.8 b/s` powerful thermal updraft, `0.62` ash haze, `0.15` volcanic static lightning).
- **Natural Wild Elemental Retaliation (`AetherElementalAttacks`):** Strictly wild volcanic wyvern biology (zero player magic!) — when struck while wild, it orbits as an apex flyer and unleashes a searing **molten cinder-cone breath** (`8.5` `EnumDamageType.Fire`, `12.0` block range, `0.30` knockback). Bonded Pyroclast Wyverns never retaliate against their bonded partner.
- **Procedural Elder Morphology (`AetherElderMorphology`):**
  - *Tier 1 (`≥ 1.35×`):* Branched obsidian anvil-crown horns.
  - *Tier 2 (`≥ 2.05×`):* Symmetric volcanic mid-wing spurs and glowing dorsal magma chimneys (strictly clear of the riding saddle).
  - *Tier 3 (`≥ 3.15×`, up to `4.00×`):* Ancient Caldera Sovereign with a dorsal basalt tail-ridge and a **triple-flail molten mace tail**!

---

## 4. Habitat & Natural Spawning

Synced directly to `assets/aetherkin/entities/pyroclastwyvern.json`:

- **Terrain & Cover:** Open sky above warm basalt cliffs, arid plateaus, and dry highland ridges (`tryOnlySurface: true`, `habitat: "Air"`, `insideBlockCodes`: `game:air`, `game:tallgrass-*`, `game:flower-*`).
- **Climate Window:** Temperate-to-hot dry climates (`4°C` to `42°C`, rainfall `0.0–0.65`).
- **Social Structure:** Solitary territorial sky-wyverns (`TriesPerChunk: 0.022`, `groupSize: 1`, runtime cap `3`) occasionally accompanied below by a Stage I [Cinder Whelp](cinder-whelp.md).

---

## 5. Ecology, Diet & Food Web

- **Wild Diet:** Lithovorous apex carnivore (`charcoal`, `coal`, `meat`, `redmeat`, `poultry`, `clearquartz`, `ore`), devouring both highland game and carbon-rich coal/quartz deposits to stoke its internal cinder-sacs.
- **Symbiotic Flora:** Roosts above rocky scree beds rich in [Cinderwort](../flora/cinderwort.md).
- **Ecological Role:** Heavy volcanic apex predator and heat-dome engine that reshapes thermal currents across dry mountain chains.

---

## 6. Taming & Resonance Bonding

Wild Pyroclast Wyverns spawn strictly **untamed** (`rideable` runs after `aetherecology`):

- **Preparation:** Bring `4` lumps of charcoal, coal, raw meat, or clear quartz plus a crafted **Brass Resonance Prism** (`aetherkin:resonanceprism-brass`).
- **Approach & Trust Protocol:**
  1. Approach calmly without provoking its molten cinder-cone breath.
  2. Hand-feed charcoal, coal, or meat (`+22` Trust per feeding) until Trust reaches `80/100`.
  3. Attune with your **Brass Resonance Prism** to complete the bond (`tamed = true`, `generation = 2`).
- **Bond Confirmation:** Glowing ember-gold sparkles burst with a deep resonant trill; right-click to mount or `Sneak + Right-Click` to collect daily shed basalt scales / toggle Follow.

---

## 7. Breeding, Rearing & Ascension

- **Direct Ascension Path:** Bonding a wild [Cinder Whelp](cinder-whelp.md) (`40` Trust) and equipping a crafted **Tideglass Sky-Harness** (`aetherkin:skyharness`) is the safest way to raise a loyal Pyroclast Wyvern mount.
- **Indeterminate Elder Growth:** Grows steadily with age (`+0.28/year`) and feeding (`+0.026/feeding`) up to **`4.00×` scale (`~17.6` blocks)** — yielding **Silver Crown** (`≥ 2.05×`) and **Gold Crown** (`≥ 3.15×`) volcanic hunts!

---

## 8. Partner Utility, Riding & Combat

- **Exploration & Mobility (Bonded Heavy Thermal Mount):**
  - High-thrust armored aerial mount (`cruiseSpeed: 0.35`, `ascendSpeed: 0.19`, `descendSpeed: 0.16`, zero fall damage) ideal for carrying heavily armored hunters over mountain passes and cold biomes.
- **Physical Forged Hunter Gear (Fang & Forge + Standalone — Zero Player Magic):**
  - **Pyroclast Basaltplate Armor** (`aetherkin:armor-{head,body,legs}-pyroclast`): Heavy Protection **Tier 4** obsidian-basalt plate (`0.91` relative protection, `1.70` flat DR, `1520` durability). With Fang & Forge: 2pc *Caldera Bastion* (`+16%` melee power, `+4` Max HP), 3pc *Obsidian Furnace-Guard* (`+22%` melee, `+12%` ranged + dual-extreme physical thermal regulation via `aetherkin:pyroclast_3pc`).
  - **Pyroclast Caldera-Maul** (`aetherkin:maul-pyroclast`): Heavy Tier 5 Blunt Monster Hunter Great-Maul (`5.9` base damage → `9.0` Rank IV, `880`→`2320` durability, innate `+25%` Part-Break buildup, `+22%` Blunt KO Slugger + `+1.5s` Topple, `+22%` vs drifters/shivers/locusts/bears).
  - **Caldera-Break Trophy Jewel** (`aetherkin:jewel-calderabreak`): Major socketable jewel granting **`+35%` Part-Break buildup** on any Fang & Forge weapon!
- **Combat Profile & Hunting Weaknesses (Fang & Forge):** `88` HP heavily armored boss-tier flyer (`3` carve pulls). Breakable zones: `head` (guaranteed Crown-stamped *Caldera Anvil-Horn*), `wings` (grounds flyer + basalt scales & cinder-sacs), `tail` (*Obsidian Flail-Spikes*), `carapace` (cracks obsidian armor plates for Slash exposure!), `limbs`. Weak to **Blunt Mauls** and **Frost** weapons!

---

## 9. Rare Morphs, Seasonal Variations & Ethical Forage

- **Coat & Glow Morphs *(Planned)*:**
  - *Obsidian-Glass Morph*: mirror-black scales with white-hot core veins.
  - *Red-Scoria Morph*: rust-terracotta volcanic plating with deep crimson ember seams.
- **Non-Lethal Forage & Trophy Carves:** Bonded Pyroclast Wyverns shed `2` **Pyroclast Basalt-Scales** daily (`pyro_shed`). Under Fang & Forge, all 4 materials (*Pyroclast Basalt-Scale*, *Caldera Anvil-Horn*, *Molten Cinder-Sac*, *Obsidian Flail-Spike*) craft cleanly into Pyroclast Basaltplate, the Pyroclast Caldera-Maul, and Caldera-Break Jewels with zero dead-end items.

---

## 10. Field Notes & Cross-References

> *"Never swing a thin blade at a Pyroclast's back until your hammer-man cracks its basalt plates — once those seams split, the whole wyvern buckles."* — Hunter's Guild Caldera Dossier

- **Evolution Line:** [Stage I Cinder Whelp](cinder-whelp.md) → **Stage II / Elder Pyroclast Wyvern**
- **Symbiotic Flora:** [Cinderwort](../flora/cinderwort.md)
- **World Context:** [World Lore — Resonant Microclimates](../WORLD_LORE.md) · [Weather Influence API](../../docs/specs/WEATHER_INFLUENCE_API.md)
