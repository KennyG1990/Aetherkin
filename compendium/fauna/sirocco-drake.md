---
id: aetherkin:siroccodrake
common_name: Sirocco Drake
binomial: Draco siroccus
family: Sirocco Draconidae
stage: Stage II (Thermal Desert Dragon & Indeterminate Elder)
affinity: Pyroclastic / Zephyr
habitat_tier: Sky
tameable: true
rideable: true
status: Live Prototype
---

# Sirocco Drake (*Draco siroccus*)

> *Translucent amber sun-sails catching blistering canyon thermals, spinning columns of golden sand into shrieking badlands squalls.*

## Infobox

| Field | Value |
|---|---|
| **Mod ID** | `aetherkin:siroccodrake` |
| **Scientific Name** | *Draco siroccus* |
| **Family & Stage** | Sirocco Draconidae — Stage II / Indeterminate Elder (High-Aspect Desert Dragon) |
| **Resonance Affinity** | Pyroclastic / Zephyr (Arid Thermal) |
| **Role** | Rideable High-Speed Soaring Sky-Mount, Sandstorm-Maker & Arid Apex Hunter |
| **Size & Weight Range** | Starts at `~3.42–4.90` blocks (`0.95×–1.36×`, `171–427 kg`) and **grows with age up to `~11.5` blocks** (`3.20×`, `3,785 kg`) · **Indeterminate Elder Morphology:** grows sweeping curved canyon horns, towering solar dorsal sail-crests, extended wing-sails & twin tail streamers |
| **Vitality** | `66` HP · Fall Damage Multiplier `0.0` |
| **Atlas Core Flight Physics** | Class I `AerodynamicWing` (`195 kg` dry base mass, `56.0 m²` high-aspect sail area, **AR `8.2`** — highest soaring efficiency in Aetherkin!, `C_D0: 0.032`, `C_Lmax: 2.40`, `T/W: 2.20`, cruise `11.8 b/s`) |
| **Microclimate Forcing** | Localized **`sandstorm`** (`28.0` block base radius up to `68` blocks on Elders/provoked, `+17.5°C` heat surge, `10.8 b/s` squall wind, **`+1.3 b/s` thermal updraft**, `0.78` dust wall, `0.74` fog) via `AetherWeatherManager` |
| **Procedural Rig** | `AetherRigProfile.SiroccoDrake()` — sleek `36°` high-aspect thermal banking, 3-joint sun-sail wing flex, cascading 4-link whip-tail spring & swept horn sway |
| **Spawn Climate** | `16°C` to `48°C` · Rain `0.0–0.38` (Arid Deserts, Red Sandstone Badlands & Dry Mesas) |
| **Natural Density** | Worldgen `0.026` tries/chunk · Solitary (`groupSize 1`, companions: `duneskink`) · Runtime max `3` (chance `0.0026`) |
| **Activity Peak** | Diurnal (masters midday desert thermals and golden dusk sand-winds) |
| **Diet** | Desert game meat, poultry, sun-ripened fruit, cactus, and clear quartz (`meat`, `poultry`, `redmeat`, `fruit`, `cactus`, `clearquartz`) |
| **Taming Requirement** | Hand-feed to `80` Trust + **Brass Resonance Prism** (strictly unrideable while wild!), or ascend a bonded [Dune Skink](dune-skink.md) with a **Tideglass Sky-Harness** |
| **Ascension Line** | [Dune Skink](dune-skink.md) (Stage I) → **Sirocco Drake** (Stage II / Indeterminate Elder up to `3.2×`) |
| **Implementation Status** | **Live Prototype** (spawns naturally & verified in VS `1.22.8` with localized sandstorms, Atlas flight physics, Elder morphology, scorching sand-squall retaliation & Fang & Forge pack) |

---

## 1. Overview & Field Identification

The **Sirocco Drake** is the fastest high-aspect soaring winged mount in Vintage Story's arid frontier — a sleek terracotta-and-gold desert dragon whose broad backlit amber wings glow like stained glass above canyon rims.

- **Silhouette & Coloration:** Streamlined terracotta-copper and deep canyon-ochre dorsal scales over sun-baked cream belly scutes, expansive high-aspect three-joint wings spanned by **translucent glowing golden-amber sun-sail membranes** (`"glow": 175–215`) and dark bronze wrist spurs, swept curved canyon horns, fierce golden slit-pupil eyes (`"glow": 240`), serrated amber neck and back sail-crests (`"glow": 190–205`), brass-buckled leather desert saddle, and a long 4-segment whip-like rudder tail ending in a luminous amber sail-vane (`"glow": 215`).
- **Vocalizations & Ambient Tells:** Crisp high-soaring `sirocco-draconidae` 6-mood calls (`basePitch: 0.94`, range `34` blocks) mixing wind-cutting glide cries, dry fiery warning hisses, and melodic dusk contact calls; encircled by swirling golden sand particles and a rising convective thermal column.
- **Lookalikes:** Dramatically sleeker, longer-winged (AR `8.2`), and sun-amber compared to the heavy basalt ground-dwelling [Kiln Drake](kiln-drake.md) or cool violet [Prism Wyvern](prism-wyvern.md).

---

## 2. Lore & Ecological Origins

Over arid mesas where thin, sun-heated air penalizes heavy short-winged flyers, **Sirocco Draconidae** solved desert flight through supreme soaring aerodynamics (see [World Lore — Resonant Microclimates](../WORLD_LORE.md)). By radiating stored solar energy across their vast amber wing membranes and dorsal sails, adult Sirocco Drakes actively heat the air directly beneath them — triggering a self-sustaining **`+1.3 b/s` convective thermal updraft** that lifts fine desert grit into a localized **sandstorm** while carrying the dragon effortlessly across entire badlands basins!

Desert outriders forge harvested Sirocco materials into breathable, heat-venting **Sirocco Sunscale** armor and razor-balanced **Sirocco Sand-Lances** built for swift mounted or on-foot desert hunts.

---

## 3. Anatomy, Motion & Behavior

Built on a 50-cuboid streamlined high-aspect desert dragon rig driven by `AetherProceduralRig`, `EntityBehaviorAetherFlight`, and `AetherElderMorphology`:

- **Atlas Core High-Aspect Soaring:** Flies as a Class I `AerodynamicWing` (`56.0 m²` wing area, **AR `8.2`**, ultra-low drag `C_D0: 0.032`, cruise `11.8 b/s`) — excelling at long-distance high-speed gliding and thermal climbing across hot desert basins while obeying real gravity, rider mass, and Fang & Forge wing-shred grounding.
- **Localized Sandstorm Weather-Forcing (`AetherWeatherManager`):** Generates a live `sandstorm` zone (`28` block base radius scaling up to `68` blocks, `+17.5°C` heat wave, `10.8 b/s` crosswind, `+1.3 b/s` rising convective updraft, swirling dust wall particles, and safe thermal exposure mitigated by Sirocco/Kiln/Sovereign armor!).
- **Natural Wild Elemental Retaliation (`AetherElementalAttacks`):** Strictly wild creature biology (zero player magic!) — when attacked while wild, blasts aggressors with a **scorching sand-squall gust** (`7.5` `Fire` damage, `12.0` block range, punishing `0.38` gale knockback!). Bonded mounts never retaliate against their owner.
- **Procedural Elder Morphology (`AetherElderMorphology`):**
  - *Tier 1 (`≥ 1.30×`):* Curved branched canyon brow-horns and taller golden dorsal solar sails.
  - *Tier 2 (`≥ 1.85×`):* Extended golden wing-sail spurs and twin amber tail streamers.
  - *Tier 3 (`≥ 2.55×`, up to `3.20×`):* Ancient Dune Monarch with a towering three-fin solar crest and double rudder tail-vane!

---

## 4. Habitat & Natural Spawning

Synced directly to `assets/aetherkin/entities/siroccodrake.json`:

- **Terrain & Cover:** Open sky above arid deserts, canyon plateaus, red sandstone badlands, and cactus plains (`tryOnlySurface: true`, `habitat: "Air"`, `insideBlockCodes`: `game:air`, `game:tallgrass-*`, `game:flower-*`, `game:cactus-*`).
- **Climate Window:** Hot, dry climates (`16°C` to `48°C`, rainfall `0.0–0.38`).
- **Social Structure:** Solitary soaring desert apex hunters (`TriesPerChunk: 0.026`, `groupSize: 1`, runtime cap `3`) often accompanied below by a Stage I [Dune Skink](dune-skink.md).

---

## 5. Ecology, Diet & Food Web

- **Wild Diet:** Arid carnivore & fruit forager (`meat`, `poultry`, `redmeat`, `fruit`, `cactus`, `clearquartz`), swooping on desert hares, hyenas, and sun-ripened cactus fruit.
- **Symbiotic Flora:** Cruises warm sandstone rims bordering [Cinderwort](../flora/cinderwort.md) basins and dry desert scrub.
- **Ecological Role:** Thermal-riding badlands apex predator whose localized dust squalls sculpt arid valleys and signal clear midday soaring currents.

---

## 6. Taming & Resonance Bonding

Wild Sirocco Drakes spawn strictly **untamed** (`rideable` runs after `aetherecology` with no wild `tamed` flag):

- **Preparation:** Pack `4` pieces of desert meat, cactus fruit, or clear quartz and a crafted **Brass Resonance Prism** (`aetherkin:resonanceprism-brass`).
- **Approach & Trust Protocol:**
  1. Approach calmly when the drake circles low over open sandstone flats; never strike a wild drake you hope to tame (retaliatory scorching sand-squall!).
  2. Hand-feed meat, fruit, or clear quartz (`+22` Trust per feeding) until Trust reaches `80/100`.
  3. Attune your **Brass Resonance Prism** to seal the bond (`tamed = true`, `generation = 2`).
- **Bond Confirmation:** Golden desert sparks swirl around its sun-sails with a soaring harmonic call; right-click to mount or sneak + right-click for daily shed scales / Follow toggle.

---

## 7. Breeding, Rearing & Ascension

- **Direct Ascension Path:** Bonding a wild [Dune Skink](dune-skink.md) (`40` Trust) and equipping a crafted **Tideglass Sky-Harness** (`aetherkin:skyharness`) ascends it straight into a loyal, rideable Sirocco Drake.
- **Indeterminate Elder Growth:** Continues growing steadily with age (`+0.26/year`) and feeding (`+0.025/feeding`) up to **`3.20×` scale (`~11.5` blocks)** — producing prized **Silver Crown** (`≥ 1.85×`) and **Gold Crown** (`≥ 2.55×`) badlands monarchs!

---

## 8. Partner Utility, Riding & Combat

- **Exploration & Mobility (Bonded High-Speed Sky-Mount):**
  - Swiftest winged aerodynamic cruiser in Aetherkin (`cruiseSpeed: 0.37`, `ascendSpeed: 0.19`, `descendSpeed: 0.16`, zero fall damage).
  - Controls: **WASD** steers, **Space** climbs, **Ctrl** descends, **Shift** dismounts cleanly.
- **Physical Forged Hunter Gear (Fang & Forge + Standalone — Zero Player Magic):**
  - **Sirocco Sunscale Armor** (`aetherkin:armor-{head,body,legs}-sirocco`): Agile Protection **Tier 4** (`0.87` relative protection, `1.45` flat DR, `1320` durability, `+4%` walk speed, low `0.5°C` heat-venting warmth) desert dragon-scale armor. With Fang & Forge: 2pc *Desert Strider* (`+10%` walk speed, `+14%` ranged/spear power), 3pc *Sirocco Thermal Runner* (`+20%` ranged, `+16%` melee + active physical desert heat-venting via `aetherkin:sirocco_3pc`).
  - **Sirocco Sand-Lance** (`aetherkin:spear-sirocco`): Long-reach `4.2`-block Tier 5 aerodynamic desert hunting spear (`5.6` base attack, `8.4` throw damage, `840` durability; Rank I–IV upgradable up to `8.6` dmg / Tier 6; `+26%` damage vs animals, hyenas, locusts & bowtorns).
  - **Sirocco-Sun Trophy Jewel** (`aetherkin:jewel-siroccosun`): Major socketable weapon jewel (`+22%` damage vs hyenas, locusts, bowtorns & animals) forged from Sirocco Amber-Heart, Sand-Fang, and Clear Quartz!
- **Combat Profile & Hunting Weaknesses (Fang & Forge):** `66` HP fast aerial quarry (`3` carve pulls). Breakable zones: `head` (*Sirocco Sand-Fang* & Crown-stamped *Sirocco Amber-Heart*), `wings` (grounds flyer via Wing-Shred + bonus *Sirocco Sail-Membranes*), `tail` (*Sirocco Sun-Scales*), `limbs`. Weak to `pierce` and `frost` weapons.

---

## 9. Rare Morphs, Seasonal Variations & Ethical Forage

- **Coat & Glow Morphs *(Planned)*:**
  - *Obsidian-Dune Morph* (basalt deserts): dark smoky-bronze scales framing bright molten-gold sun-sails.
  - *Sandstone Mirage Morph*: pale rose-sandstone hide with translucent honey-amber membranes.
- **Non-Lethal Forage & Trophy Carves:** Bonded Sirocco Drakes shed `2` **Sirocco Sun-Scales** daily (`sun_shed`) when fed and groomed. Under Fang & Forge, all 4 materials (*Sirocco Sun-Scale*, *Sirocco Sail-Membrane*, *Sirocco Sand-Fang*, *Sirocco Amber-Heart*) craft directly into Sirocco Sunscale armor, the Sirocco Sand-Lance, and Sirocco-Sun Trophy Jewels with zero wasted items.

---

## 10. Field Notes & Cross-References

> *"You hear the sand hiss across your leather cloak a full minute before the shadow crosses the canyon floor. Nothing with wings outruns a Sirocco Drake on a July noon thermal — and nothing feels finer under a saddle."* — Badlands Outrider V. Calderon

- **Evolution Line:** [Stage I Dune Skink](dune-skink.md) → **Stage II / Elder Sirocco Drake**
- **Symbiotic Flora:** [Cinderwort](../flora/cinderwort.md)
- **World Context:** [World Lore — Resonant Microclimates](../WORLD_LORE.md) · [Weather Influence API](../../docs/specs/WEATHER_INFLUENCE_API.md)
