---
id: aetherkin:canopystag
common_name: Canopy Stag-Drake
binomial: Sylvandraco cervinus
family: Sylvan Cervidraconidae
stage: Stage II (Old-Growth Canopy Glider-Drake & Indeterminate Elder)
affinity: Lumen / Sylvan
habitat_tier: Sky
tameable: true
rideable: true
status: Live Prototype
---

# Canopy Stag-Drake (*Sylvandraco cervinus*)

> *Crowned with amber-dripping redwood antlers and wide leaf-veined gliding wings, the Canopy Stag-Drake threads effortlessly between ancient timber crowns on quiet morning thermals.*

## Infobox

| Field | Value |
|---|---|
| **Mod ID** | `aetherkin:canopystag` |
| **Scientific Name** | *Sylvandraco cervinus* |
| **Family & Stage** | Sylvan Cervidraconidae — Stage II / Indeterminate Elder (Old-Growth Glider-Drake) |
| **Resonance Affinity** | Lumen / Sylvan |
| **Role** | Agile Rideable Forest Sky-Mount, Long-Range Efficiency Glider & Nimble Trophy Quarry |
| **Size & Weight Range** | Starts at `~3.48–5.00` blocks (`0.94×–1.35×`, `192–484 kg`) and **grows with age up to `~11.8` blocks** (`3.20×`, `4,368 kg`) · **Indeterminate Elder Morphology:** grows branched royal amber resin-antlers, symmetric leaf-veined wing-spurs, saddle-clear mossy shoulder crests & twin feathered tail rudders |
| **Vitality** | `76` HP · Fall Damage Multiplier `0.0` |
| **Atlas Core Flight Physics** | Class I `AerodynamicWing` (`225 kg` dry base mass, `62.0 m²` wing area, high AR `7.8`, ultra-low `C_D0: 0.033`, `C_Lmax: 2.42`, `T/W: 2.25`, cruise `10.8 b/s`) — graceful low-drag gliding wing built for quiet long-distance soaring above forest valleys |
| **Procedural Rig** | `AetherRigProfile.CanopyStag()` — 3-joint high-bank (`36°`) agile forest gliding, `AirbrakeFlare` stall cup, 4-link feathered tail spring, antler rack chains & gaze lock (`18` blocks) |
| **Spawn Climate** | `4°C` to `26°C` · Rain `0.40–1.0` · Forest `≥ 0.35` (Old-Growth Redwoods, Pine & Temperate Woodlands) |
| **Natural Density** | Worldgen `0.026` tries/chunk · Solitary (`groupSize 1`, companions: `bramblekit`) · Runtime max `3` (chance `0.0026`) |
| **Activity Peak** | Diurnal (glides sunlit forest ridges by day and perches quietly among high boughs at night) |
| **Diet** | Wild berries, fruit, mushrooms, pine resin, honey & clear quartz (`berry`, `fruit`, `mushroom`, `resin`, `honey`, `clearquartz`) |
| **Taming Requirement** | Hand-feed to `70` Trust + **Brass Resonance Prism** (strictly unrideable while wild!), or ascend a bonded [Bramble Kit](bramble-kit.md) with a **Tideglass Sky-Harness** |
| **Ascension Line** | [Bramble Kit](bramble-kit.md) (Stage I) → **Canopy Stag-Drake** (Stage II / Indeterminate Elder up to `3.2×`) |
| **Implementation Status** | **Live Prototype** (spawns naturally & verified in VS `1.22.8` with Atlas flight physics, Elder morphology, resin-thorn retaliation, bonding & Fang & Forge Sylvan pack) |

---

## 1. Overview & Field Identification

The **Canopy Stag-Drake** is an elegant, high-efficiency woodland sky-drake that trades brute volcanic bulk for razor-sharp bank agility (`36°`), whisper-quiet forest gliding, and unmistakable bark-and-amber stag antlers.

- **Silhouette & Coloration:** Dappled olive-moss body scales lined with warm redwood-bark dorsal ridges and pale lichen belly, wide **sunlit leaf-veined gliding wing-membranes** (`"glow": 185–225` along glowing amber veins), a tall **branched bark-and-amber antler rack** with forward brow-tines, warm amber eyes (`"glow": 240`), a fitted forest-craft leather saddle, and a long 4-segment rudder tail tipped with a wide feathered fan.
- **Vocalizations & Ambient Tells:** Clear, resonant `sylvan-cervidraconidae` elk-bellow & wind-glide vocalizations (`basePitch: 0.92`, range `30` blocks) spanning echoing territorial bugles, soft mating duets, and gentle happy trills; drifts warm golden forest pollen motes along its wingtips.
- **Lookalikes:** Much sleeker, antler-crowned, and warm olive-amber compared to the marine aqua [Tempest Leviathan](tempest-leviathan.md) or heavy volcanic [Pyroclast Wyvern](pyroclast-wyvern.md), and distinctly winged unlike the ground-striding [Bogstalker](bogstalker.md).

---

## 2. Lore & Ecological Origins

Across Vintage Story's oldest untouched redwood and temperate pine belts, **Sylvan Cervidraconidae** serve as the aerial shepherds of the canopy. Their wide, ultra-low-drag wing membranes (`C_D0: 0.033`, AR `7.8`) let them glide for miles on gentle woodland valley thermals without exhausting stamina, while hardened sap glands along their brow-antlers weep aromatic golden resin that lures pollinators and seals minor wing tears mid-flight.

---

## 3. Anatomy, Motion & Behavior

Built on a native 56-cuboid antlered glider-dragon rig powered by `AetherProceduralRig`, `EntityBehaviorAetherFlight`, and `AetherElderMorphology`:

- **Atlas Core High-Efficiency Gliding:** Flies as an agile Class I `AerodynamicWing` (`225 kg` base mass, `62.0 m²` wing area, AR `7.8`, `C_D0: 0.033`, `C_Lmax: 2.42`, cruise `10.8 b/s`), excelling at low-effort gliding, quick ridge turns (`36°` bank), and safe woodland descents while obeying real gravity, payload weight, and Fang & Forge wing-shred grounding.
- **Natural Wild Elemental Retaliation (`AetherElementalAttacks`):** Strictly wild woodland biology (zero player magic!) — when struck while wild, it circles tightly overhead and snaps a pressurized **resin-thorn volley** (`7.0` `PiercingAttack`, `11.5` block range, `0.28` knockback). Bonded Canopy Stag-Drakes never retaliate against their bonded partner.
- **Procedural Elder Morphology (`AetherElderMorphology`):**
  - *Tier 1 (`≥ 1.30×`):* Branched royal amber resin-antlers.
  - *Tier 2 (`≥ 1.85×`):* Symmetric leaf-veined mid-wing spurs and mossy dorsal crests (placed strictly clear of the riding saddle).
  - *Tier 3 (`≥ 2.55×`, up to `3.20×`):* Ancient Redwood Patriarch with a towering royal antler rack and **twin feathered tail-rudder plumes**!

---

## 4. Habitat & Natural Spawning

Synced directly to `assets/aetherkin/entities/canopystag.json`:

- **Terrain & Cover:** Open sky above dense old-growth redwood, pine, and temperate forests (`tryOnlySurface: true`, `habitat: "Air"`, `minForest: 0.35`, `insideBlockCodes`: `game:air`, `game:tallgrass-*`, `game:flower-*`, `game:fern-*`).
- **Climate Window:** Temperate humid woodlands (`4°C` to `26°C`, rainfall `0.40–1.0`).
- **Social Structure:** Solitary woodland gliders (`TriesPerChunk: 0.026`, `groupSize: 1`, runtime cap `3`) often accompanied below by a Stage I [Bramble Kit](bramble-kit.md).

---

## 5. Ecology, Diet & Food Web

- **Wild Diet:** Canopy browser & sap-feeder (`berry`, `fruit`, `mushroom`, `resin`, `honey`, `clearquartz`), stripping hilltop berry thickets, honeycombs, and weeping pine trunks.
- **Symbiotic Flora:** Roosts above mossy timber trunks colonized by [Canopy Glowmoss](../flora/canopy-glowmoss.md).
- **Ecological Role:** Diurnal canopy grazer, high-canopy seed disperser, and nimble aerial scout.

---

## 6. Taming & Resonance Bonding

Wild Canopy Stag-Drakes spawn strictly **untamed** (`rideable` runs after `aetherecology`):

- **Preparation:** Pack `4` wild berries, mushrooms, pine resin, or honeycombs plus a crafted **Brass Resonance Prism** (`aetherkin:resonanceprism-brass`).
- **Approach & Trust Protocol:**
  1. Approach peacefully in sunlit forest clearings with fruit or resin in hand.
  2. Hand-feed (`+22` Trust per feeding) until Trust reaches `70/100`.
  3. Attune with your **Brass Resonance Prism** to complete the bond (`tamed = true`, `generation = 2`).
- **Bond Confirmation:** Golden-green sparkles flash with a clear stag-drake bugle; right-click to mount or `Sneak + Right-Click` to collect daily shed bark-scales / toggle Follow.

---

## 7. Breeding, Rearing & Ascension

- **Direct Ascension Path:** Bonding a forest-floor [Bramble Kit](bramble-kit.md) (`40` Trust) and equipping a crafted **Tideglass Sky-Harness** (`aetherkin:skyharness`) raises a fully bonded Canopy Stag-Drake mount with `100` Trust.
- **Indeterminate Elder Growth:** Continues maturing with age (`+0.24/year`) and feeding (`+0.024/feeding`) up to **`3.20×` scale (`~11.8` blocks)** — qualifying for **Silver Crown** (`≥ 1.85×`) and **Gold Crown** (`≥ 2.55×`) woodland trophies!

---

## 8. Partner Utility, Riding & Combat

- **Exploration & Mobility (Bonded Agile Glider-Mount):**
  - Nimble, low-drag forest glider (`cruiseSpeed: 0.34`, `ascendSpeed: 0.17`, `descendSpeed: 0.15`, zero fall damage) prized by scouts, rangers, and cartographers for tight turns and long-range valley soaring.
- **Physical Forged Hunter Gear (Fang & Forge + Standalone — Zero Player Magic):**
  - **Sylvan Canopy-Guard Armor** (`aetherkin:armor-{head,body,legs}-canopy`): Sleek Protection **Tier 4** leather-scale woodland armor (`0.88` relative protection, `1.50` flat DR, `1380` durability, **`+4%` walk speed & `+4%` ranged accuracy per piece**!). With Fang & Forge: 2pc *Redwood Stride* (`+14%` walk speed, `+14%` ranged power), 3pc *Canopy Stalker* (`+20%` ranged, `+14%` melee + physical forest sprint endurance via `aetherkin:canopy_3pc`).
  - **Canopy Antler-Lance** (`aetherkin:spear-canopy`): Graceful Tier 5 resin-tipped hunting spear (`4.25` reach, `5.6` melee / `8.5` thrown base damage → `8.6` Rank IV; `+26%` damage vs animals, wolves, bears & hyenas).
  - **Sylvan-Heart Trophy Jewel** (`aetherkin:jewel-sylvanheart`): Major socketable jewel granting `+22%` damage vs animals, predators & draconids!
- **Combat Profile & Hunting Weaknesses (Fang & Forge):** `76` HP agile woodland boss quarry (`3` carve pulls). Breakable zones: `head` (guaranteed Crown-stamped *Amber Resin-Antler*), `wings` (grounds flyer + *Leaf-Veined Patagium*), `tail` (*Redwood Bark-Scales*), `limbs` (*Canopy Thorn-Claws*). Weak to `fire` and `slash` weapons.

---

## 9. Rare Morphs, Seasonal Variations & Ethical Forage

- **Coat & Glow Morphs *(Planned)*:**
  - *Golden-Larch Morph*: warm honey-gold autumn wing membranes with bronze bark antlers.
  - *Deep-Spruce Morph*: rich evergreen-black scales with pale chartreuse resin tips.
- **Non-Lethal Forage & Trophy Carves:** Bonded Canopy Stag-Drakes shed `2` **Redwood Bark-Scales** daily (`canopy_shed`). Under Fang & Forge, all 4 materials (*Redwood Bark-Scale*, *Amber Resin-Antler*, *Leaf-Veined Patagium*, *Canopy Thorn-Claw*) craft cleanly into Sylvan Canopy-Guard armor, the Canopy Antler-Lance, and Sylvan-Heart Jewels with zero dead-end items.

---

## 10. Field Notes & Cross-References

> *"If you hear an elk's bugle coming from eighty feet straight overhead, look up — you're standing under a Redwood Patriarch's glide path."* — Timberland Ranger's Field Notes

- **Evolution Line:** [Stage I Bramble Kit](bramble-kit.md) → **Stage II / Elder Canopy Stag-Drake**
- **Symbiotic Flora:** [Canopy Glowmoss](../flora/canopy-glowmoss.md)
- **World Context:** [World Lore — The Resonance Awakening](../WORLD_LORE.md)
