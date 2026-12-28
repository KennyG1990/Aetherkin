---
id: aetherkin:mossback
common_name: Mossback
binomial: Testudo sylvestris
family: Sylvan Testudinidae
stage: Stage II (Living-Garden Tortoise)
affinity: Lumen / Sylvan
habitat_tier: Surface
tameable: true
rideable: false
status: Live Prototype
---

# Mossback (*Testudo sylvestris*)

> *A weathered mossy boulder that stands up on four leafy pillars, three warm golden toadstools glowing softly atop its dome like a walking cottage garden.*

## Infobox

| Field | Value |
|---|---|
| **Mod ID** | `aetherkin:mossback` |
| **Scientific Name** | *Testudo sylvestris* |
| **Family & Stage** | Sylvan Testudinidae — Stage II (Living-Garden Tortoise) |
| **Resonance Affinity** | Lumen / Sylvan |
| **Role** | Mobile Herb-Garden Companion, Sturdy Homestead Pack Beast & Living Lantern |
| **Size & Weight Range** | Starts at `~1.8–2.7` blocks (`0.90×–1.35×`, `125–340 kg`) and **grows with age up to `~3.9` blocks** (`1.95×`, `850 kg`) · **Indeterminate Elder Morphology:** grows `4 → 6` pillar legs & a towering living mushroom-tree canopy on its shell |
| **Vitality** | `48` HP · Fall Damage Multiplier `1.0` |
| **Procedural Rig** | `AetherRigProfile.Mossback()` — heavy terrain-slope carapace leveling, slow deliberate breathing heave, gentle head/neck curiosity gaze, sturdy tail sway, `PlantStop` & `StandUp` bridges |
| **Spawn Climate** | `-12°C` to `34°C` · Rain `0.15–1.0` |
| **Natural Density** | Worldgen `0.04` tries/chunk · Solitary (`groupSize 1`) · Runtime max `5` (chance `0.0035`) |
| **Activity Peak** | Diurnal & Rainy Afternoons (unhurried forest grazer; naps deeply in mossy clearings) |
| **Diet** | Herbivorous — vegetables (`vegetable`, weight `1.0`), wild fruits/berries (`fruit`, weight `0.9`), ferns, and [Canopy Glowmoss](../flora/canopy-glowmoss.md) |
| **Taming Requirement** | *(Planned full-mod loop)* Fresh Vegetables / Berries + [Canopy Glowmoss](../flora/canopy-glowmoss.md) + Copper Sylvan Resonance Prism *(currently pettable in prototype)* |
| **Ascension Line** | *(Planned Stage I)* Pebble Shell → **Mossback** (Stage II) |
| **Implementation Status** | **Live Prototype** (spawns naturally & verified in VS `1.22` with full 5-layer `AetherProceduralRig`) |

---

## 1. Overview & Field Identification

The **Mossback** is an ancient-looking, horned woodland tortoise whose bark-ridged dome carries a flourishing miniature garden of ferns, velvety moss, and **warmly glowing amber toadstools**.

- **Silhouette & Coloration:** Broad weathered-bark domed shell upholstered in lush emerald moss, topped with upright green fern fronds and **three golden-capped mushrooms with glowing warm-amber undersides** (`"glow": 175–220`), flanked by twin strapped **woven wicker pack-baskets**; sturdy mossy olive pillar legs; and an armored horned tortoise head bearing a sweeping **curved central rhino-horn and twin golden-brown brow horns**.
- **Vocalizations & Ambient Tells:** Voices the slow, deep `sylvan-testudinidae` 6-mood social vocalizer (low resonant bellows, warm rumble-grunts when fed, defensive snorts when angry, mournful groans when hungry/hurt, twilight courtship calls, and kin `contact` replies with nearby [Pebble Shells](pebble-shell.md)) while drifting gentle **golden-green woodland spores** upward from its miniature mushroom garden.
- **Lookalikes:** When tucked down in its `sit` resting posture amid dense woodland ferns, a Mossback is effortlessly mistaken for a mossy forest stump until its golden toadstools glow at twilight.

---

## 2. Lore & Ecological Origins

In damp temperate forests rich with peat and [Canopy Glowmoss](../flora/canopy-glowmoss.md), slow-moving giant tortoises developed deeply furrowed, bark-like scutes that trap leaf humus and rainwater. Over centuries exposed to quiet **Lumen / Sylvan Resonance** (see [World Lore](../WORLD_LORE.md)), symbiotic mats of Glowmoss and bioluminescent woodland mushrooms rooted directly into their shells.

The partnership benefits both species: the flora gains sunlight, rainwater, and safe mobility away from ground grazers, while the Mossback receives natural camouflage, gentle ambient warmth, and nutrient-rich spore exudates. Settlers across the frontier view a Mossback wandering into a new clearing as proof that the surrounding forest soil is fertile and healthy.

---

## 3. Anatomy, Motion & Behavior

Built on a 35-cuboid armored carapace skeleton driven by `AetherProceduralRig`:

- **Anatomical Adaptations:** Heavy stepped bark-and-moss shell (`ShellDome1/2`) supporting living ferns and toadstools; curved stag/rhino head horns (`HornCenter`, `HornL/R`) push effortlessly through fallen brambles; sturdy woven flank baskets (`BasketL/R`) ride evenly across slopes.
- **Wild Routine:** Lumbers unhurriedly through wooded valleys and glades (`wander` movespeed `0.0045`), wades calmly out of deep water (`getoutofwater`), and settles for long peaceful naps (`sit` durations `6–18s`), retracting its horned head snugly toward its carapace.
- **Readable Body Language (Live Procedural Rig):**
  - **Steady Grounded Slope Tilt:** Smoothly pitches its massive shell across hills (`SampleHalfLength: 0.78`) without rocking violently, keeping its wicker pack baskets steady.
  - **Slow Contemplative Gaze:** Slowly turns its horned head to inspect nearby players within `9` blocks with calm, heavy-lidded eyes.
  - **Deep Unhurried Breathing:** Gentle `0.24 Hz` breathing heave keeps its living garden visibly alive even while resting.
- **Temperament:** Exceptionally gentle, patient, and slow to startle; relies on its thick `48` HP armored shell rather than panic-fleeing.

---

## 4. Habitat & Natural Spawning

Synced directly to `assets/aetherkin/entities/mossback.json`:

- **Terrain & Cover:** Surface-only (`tryOnlySurface: true`); inhabits mossy woodlands, meadows, wildflower clearings, and light winter snow (`game:air`, `game:tallgrass-*`, `game:flower-*`, `game:snowlayer-*`).
- **Climate Window:** Cool-temperate to warm moist forests (`-12°C` to `34°C`, rainfall `0.15–1.0`).
- **Social Structure:** Solitary calm wanderers (`TriesPerChunk: 0.04`, `groupSize: 1`, runtime cap `5`).

---

## 5. Ecology, Diet & Food Web

- **Wild Diet:** Pure herbivore favoring root vegetables (`vegetable`, weight `1.0`), sweet woodland berries/fruits (`fruit`, weight `0.9`), and damp [Canopy Glowmoss](../flora/canopy-glowmoss.md).
- **Symbiotic Flora:** Inseparable from [Canopy Glowmoss](../flora/canopy-glowmoss.md), which grows directly on its carapace and shares its moist woodland range with nocturnal [Lumenmoths](lumenmoth.md).
- **Ecological Role:** Living forest-floor seed and mushroom-spore disperser; turns deadwood glades into fertile herb patches.

---

## 6. Taming & Resonance Bonding

> **Prototype Note:** Live prototype Mossbacks include `pettable` (`minGeneration: 0`). The full bonding ritual below defines the target full-mod gameplay loop.

- **Preparation *(Designed)*:** Easily accessible in the **Copper Age** — bring fresh turnips, carrots, or berries, `2–3` tufts of [Canopy Glowmoss](../flora/canopy-glowmoss.md), and a **Copper Sylvan Resonance Prism**.
- **Approach & Trust Protocol *(Designed)*:**
  1. Walk up slowly in front of the Mossback so it sees you cleanly (sudden movement from behind makes it tuck its head into its shell).
  2. Hand-feed fresh turnips, berries, or Glowmoss tufts; when its head extends fully and warm golden spores thicken above its mushrooms, pet its brow ridge gently.
  3. Raise your **Sylvan Resonance Prism** to complete the bond and attach woven wicker pack baskets.
- **What Breaks Trust:** Striking its shell with axes/pickaxes or leaving it stranded in arid sun-baked desert sand without water.
- **Bond Confirmation:** Gives a slow approving head nod as its three golden toadstools flare warmly; unlocks Follow, Homestead Graze, and Pack-Basket access.

---

## 7. Breeding, Rearing & Ascension

- **Courtship & Pairing *(Designed)*:** Two bonded Mossbacks fed **Carapace Poultice** (vegetables + [Canopy Glowmoss](../flora/canopy-glowmoss.md)) in a shaded damp garden during Spring/Autumn bury a leathery clutch in moist soil.
- **Nesting & Hatching *(Designed)*:** Eggs incubate `16` in-game days in warm damp humus/peat (`8°C–26°C`), hatching a palm-sized, single-mushroom Stage I *Pebble Shell*.
- **Juvenile Rearing & Ascension *(Planned)*:** Nurture a *Pebble Shell* with berries and shaded rain showers; applying a crafted **Carapace Poultice & Wicker Saddle-Strap** during rain blooms its full three-toadstool dome as it ascends into a sturdy **Mossback**.

---

## 8. Partner Utility, Riding & Combat

- **Homestead & Foraging Utility *(Designed)*:**
  - **Mobile Pack-Garden:** Twin woven wicker side-baskets carry heavy harvest hauls (ore, logs, produce) slowly but safely back to camp.
  - **Renewable Mushroom & Moss Harvest:** Periodically yields fresh edible woodland mushrooms and [Canopy Glowmoss](../flora/canopy-glowmoss.md) trimmed gently from its shell!
  - **Soft Nightlight:** Glowing carapace toadstools cast cozy golden light around forest camps and garden yards.
- **Combat Profile:** Armored `48` HP passive tank — hunkers down defensively under its dome rather than chasing enemies.

---

## 9. Rare Morphs, Seasonal Variations & Ethical Forage

- **Coat & Glow Morphs *(Planned)*:**
  - *Bolete-Autumn Morph* (autumn forests): russet-copper ferns and deep crimson-gold toadstools.
  - *Dew-Quartz Morph* (near Aetherbloom glades): pale blue-cyan glowing cap mushrooms along its moss dome.
- **Non-Lethal Forage *(Designed)*:** Trimming overgrown fronds with a knife yields **Carapace Glowmoss** and **Golden Shell Mushrooms** with zero harm to the tortoise.

---

## 10. Field Notes & Cross-References

> *"A Mossback won't win any race against a horse or a Manta — but it'll haul four crates of copper ore up a mountain trail in the pouring rain while growing your supper right on its back."* — Homesteaders' Field Guide, Vol. II

- **Evolution Line:** *(Planned Stage I)* Pebble Shell → **Stage II Mossback**
- **Symbiotic Flora:** [Canopy Glowmoss](../flora/canopy-glowmoss.md)
- **World Context:** [World Lore — The Resonance Awakening](../WORLD_LORE.md)
