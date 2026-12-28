---
id: aetherkin:tidehound
common_name: Tidehound
binomial: Canis pelagius
family: Haline Canidae
stage: Stage II (Amphibious Coastal Tracker)
affinity: Tidal / Haline
habitat_tier: Coastal
tameable: true
rideable: false
status: Live Prototype
---

# Tidehound (*Canis pelagius*)

> *Ocean-teal scales flashing through lakeside reeds, coral crest flared wide as it bounds effortlessly from wet gravel into cold surf.*

## Infobox

| Field | Value |
|---|---|
| **Mod ID** | `aetherkin:tidehound` |
| **Scientific Name** | *Canis pelagius* |
| **Family & Stage** | Haline Canidae — Stage II (Amphibious Coastal Tracker) |
| **Resonance Affinity** | Tidal / Haline |
| **Role** | Fast Coastal Scout, Amphibious Tracker & River/Shore Companion |
| **Size & Weight Range** | Ranges from `~1.4–2.0` blocks at spawn (`0.88×–1.22×`, `31–69 kg`), maturing up to `~2.2` blocks (`1.38×`, `94 kg`) |
| **Vitality** | `26` HP · Fall Damage Multiplier `1.0` |
| **Procedural Rig** | `AetherRigProfile.Tidehound()` — agile spine turn curving, 3-link crescent rudder-tail spring, expressive coral ear-frill flicks, terrain-slope pitch, gaze tracking, `PlantStop` & `StandUp` bridges |
| **Spawn Climate** | `-15°C` to `36°C` · Rain `0.10–1.0` |
| **Natural Density** | Worldgen `0.04` tries/chunk · Group `1.5 ± 1` · Runtime max `6` (chance `0.004`) |
| **Activity Peak** | Diurnal & Dawn/Dusk (energetic shore runner and tireless swimmer) |
| **Diet** | Fish, coastal meat (`meat`, weight `1.0`), shellfish, and [Tideglass Kelp](../flora/tideglass-kelp.md) fronds |
| **Taming Requirement** | *(Planned full-mod loop)* Fresh Fish + [Tideglass Kelp](../flora/tideglass-kelp.md) Oil + Copper/Bronze Tidal Resonance Prism *(currently pettable in prototype)* |
| **Ascension Line** | *(Planned Stage I)* Kelp Pup → **Tidehound** (Stage II) |
| **Implementation Status** | **Live Prototype** (spawns naturally & verified in VS `1.22` with full 5-layer `AetherProceduralRig`) |

---

## 1. Overview & Field Identification

The **Tidehound** is a sleek, athletic amphibious drake-hound equally comfortable sprinting across wet cobble beaches and slicing through deep bays.

- **Silhouette & Coloration:** Glossy **sea-teal scalloped scales** over a pale cream underbelly, bright **coral-crimson webbed paws**, a swept **coral head crest and dorsal fin** threaded with **glowing aqua veins** (`"glow": 195–200`), fanned coral ear-frills, glowing sea-glass eyes (`"glow": 215`), and a muscular 4-segment tail tipped in a broad **crescent coral-and-aqua swimming fin**.
- **Vocalizations & Ambient Tells:** Emits a low resonant bark-yip (`pitch 0.85 ± 0.12`) and throws cool drifting **aqua sea-spray droplets** off its flanks as it trots.
- **Lookalikes:** Larger and scaled with unmistakable crimson fins, distinguishing it immediately from furry woodland [Chronofoxes](chronofox.md) or vanilla wolves.

---

## 2. Lore & Ecological Origins

Along cool estuaries, rocky tide pools, and salt-marsh shelves infused with **Tidal / Haline Resonance** (see [World Lore](../WORLD_LORE.md)), coastal otter-canids grazing around luminous [Tideglass Kelp](../flora/tideglass-kelp.md) beds evolved sleek hydrodynamic scales, webbed paws, and pressure-sensitive coral frills capable of sensing submerged fish schools and shifting tides.

Coastal seraph fishers and ferrymen adopted Tidehounds as tireless shore-runners and storm-watch companions. Unlike land-bound foxes or fire-loving [Kiln Drakes](kiln-drake.md) that scramble hastily out of rivers, Tidehounds leap joyously straight through streams and rainstorms without ever breaking stride.

---

## 3. Anatomy, Motion & Behavior

Built on a 26-cuboid athletic quadruped skeleton driven by `AetherProceduralRig`:

- **Anatomical Adaptations:** Broad webbed coral paws double as swim paddles and mud-shoes; coral ear-frills (`EarL/R`) fold flush when sprinting or diving; its crescent rudder tail steers sharp turns.
- **Wild Routine:** Patrols coastlines, lakeshores, and rainy grasslands at the briskest ground pace in the roster (`wander` movespeed `0.010`), deliberately **lacking** the land-creature water-avoidance task so it freely wades and swims alongside shorelines; rests briefly in alert seated postures (`sit` `4–12s`).
- **Readable Body Language (Live Procedural Rig):**
  - **Whip-Quick Spine & Rudder Tail:** High `SpineTurnGain` (`0.26`) curves neck, torso, and all three rudder-tail segments fluidly into sharp zigzag chases.
  - **Expressive Coral Ear-Frills:** Alternates crisp independent ear-frill flicks while listening, pinning them streamlined backward during `Run` or `PlantStop`.
  - **Curious Gaze Lock:** Watches passing boats or travelers up to `11` blocks away.
- **Temperament:** Energetic, social in small pairs (`avg 1.5 ± 1`), playful with calm travelers offering fish, and loyal once bonded.

---

## 4. Habitat & Natural Spawning

Synced directly to `assets/aetherkin/entities/tidehound.json`:

- **Terrain & Cover:** Surface & shallow-water compatible (`insideBlockCodes` includes `game:air`, `game:tallgrass-*`, `game:flower-*`, and `game:water-*`).
- **Climate Window:** Cold-coastal to warm-subtropical (`-15°C` to `36°C`, rainfall `0.10–1.0`).
- **Social Structure:** Spawns solo or in lively pairs (`avg 1.5 ± 1`, `TriesPerChunk: 0.04`, runtime cap `6`).

---

## 5. Ecology, Diet & Food Web

- **Wild Diet:** Agile coastal predator feeding on fish, river game (`meat`, weight `1.0`), and tender [Tideglass Kelp](../flora/tideglass-kelp.md) tips for buoyant mineral balance.
- **Symbiotic Flora:** Shares coastal ecosystems with [Tideglass Kelp](../flora/tideglass-kelp.md) (diet, harness waterproofing oil, and Tidal Prism infusion).
- **Ecological Role:** Shoreline scavenger/fisher and natural scout along maritime waterways.

---

## 6. Taming & Resonance Bonding

> **Prototype Note:** Live prototype Tidehounds include `pettable` (`minGeneration: 0`). The full bonding ritual below defines the target full-mod gameplay loop.

- **Preparation *(Designed)*:** Bring `3–5` fresh fish or raw poultry, `2` [Tideglass Kelp](../flora/tideglass-kelp.md) Fronds, and a **Copper or Tin-Bronze Tidal Resonance Prism** oiled with Tideglass oil.
- **Approach & Trust Protocol *(Designed)*:**
  1. Approach along a shoreline or shallow beach; Tidehounds trust fastest during gentle rain or near water.
  2. Toss fresh fish into shallow water or onto wet sand; watch its coral ear-frills perk forward and its rudder tail wag briskly.
  3. Offer a Tideglass frond by hand, then harmonize your **Tidal Resonance Prism** to complete the bond.
- **What Breaks Trust:** Cornering it far inland in parched desert heat, hitting its packmate, or swinging spears nearby.
- **Bond Confirmation:** Splashes excitedly in a tight circle with a burst of aqua mist droplets; unlocks Follow, Swim-Escort, and Fetch/Scout commands.

---

## 7. Breeding, Rearing & Ascension

- **Courtship & Pairing *(Designed)*:** Two bonded Tidehounds fed fresh fish + Tideglass fronds near a sheltered sandy shore nest (`> 4°C`) pair readily in Spring or Summer.
- **Nesting & Gestation *(Designed)*:** Gestation lasts `11` days in a dry reed-lined riverside den, yielding `1–2` fluffy amphibious Stage I *Kelp Pups*.
- **Juvenile Rearing & Ascension *(Planned)*:** Raise a *Kelp Pup* on fish scraps and shoreline swims; fitting a **Tideglass-Oiled Leather Courier Harness** during coastal rain matures it into a full finned **Tidehound**.

---

## 8. Partner Utility, Riding & Combat

- **Exploration & Shoreline Utility *(Designed)*:** Tireless sprint-and-swim companion that never gets stranded across wide rivers or archipelagos; alerts owners to underwater [Tideglass Kelp](../flora/tideglass-kelp.md) beds and coastal ruins.
- **Light Pack Courier *(Designed)*:** Compact waterproof leather harness carries dry essentials (bandages, rations, Prism lenses) safely across river crossings.
- **Combat Profile:** Nimble `26` HP flanker that excels at harrying threats along marshy and coastal terrain.

---

## 9. Rare Morphs, Seasonal Variations & Ethical Forage

- **Coat & Glow Morphs *(Planned)*:**
  - *Abyssal Indigo Morph* (cold northern fjords): deep navy scales with pale electric-cyan crest fins.
  - *Reef-Gold Morph* (warm southern lagoons): turquoise scales with sunset-orange fin tips.
- **Non-Lethal Forage *(Designed)*:** Sheds trace **Brine-Glass Scales** after wet coastal runs (used to waterproof boots and polish Tidal Prisms).

---

## 10. Field Notes & Cross-References

> *"A fox hates a river crossing and a Kiln Drake acts like rain is an insult — but a Tidehound dives off the jetty before your raft even leaves the rope."* — Dockmaster's Almanac

- **Evolution Line:** *(Planned Stage I)* Kelp Pup → **Stage II Tidehound**
- **Symbiotic Flora:** [Tideglass Kelp](../flora/tideglass-kelp.md)
- **World Context:** [World Lore — The Resonance Awakening](../WORLD_LORE.md)
