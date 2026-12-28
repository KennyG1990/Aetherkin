---
id: aetherkin:kilndrake
common_name: Kiln Drake
binomial: Salamandra fornax
family: Pyroclastic Draconidae
stage: Stage II (Heavy Forge Drake)
affinity: Pyroclastic / Kiln
habitat_tier: Surface
tameable: true
rideable: false
status: Live Prototype
---

# Kiln Drake (*Salamandra fornax*)

> *Cracked obsidian armor glowing like a banked charcoal bloomery, warm amber wings folded tight across heavy forge-plated shoulders.*

## Infobox

| Field | Value |
|---|---|
| **Mod ID** | `aetherkin:kilndrake` |
| **Scientific Name** | *Salamandra fornax* |
| **Family & Stage** | Pyroclastic Draconidae — Stage II (Heavy Forge Drake) |
| **Resonance Affinity** | Pyroclastic / Kiln |
| **Role** | Heavy Armored Guard Partner, Smithy Heat Companion & Cold-Weather Ally |
| **Size & Weight Range** | Starts at `~2.3–3.4` blocks (`0.94×–1.35×`, `160–390 kg`) and **grows with age up to `~6.0` blocks** (`2.40×`, `1,650 kg`) · **Indeterminate Elder Morphology:** grows `4 → 6` titan legs, volcanic dorsal chimneys & twin caldera horns |
| **Vitality** | `60` HP · Fall Damage Multiplier `1.0` |
| **Procedural Rig** | `AetherRigProfile.KilnDrake()` — terrain-slope pitch alignment, breathing ember wing-mantle flare, 3-link heavy armored tail spring, gaze tracking, `PlantStop` & `StandUp` bridges |
| **Spawn Climate** | `-5°C` to `48°C` · Rain `0.0–0.85` |
| **Natural Density** | Worldgen `0.032` tries/chunk · Solitary (`groupSize 1`) · Runtime max `4` (chance `0.003`) |
| **Activity Peak** | Diurnal & Twilight (basks on sun-warmed stone and curls snugly when resting) |
| **Diet** | Heavy meats (`meat`, weight `1.0`), roasted game, charcoal nuggets, and [Cinderwort](../flora/cinderwort.md) bulbs |
| **Taming Requirement** | *(Planned full-mod loop)* Ember-Spiced Jerky ([Cinderwort](../flora/cinderwort.md)) + Tin-Bronze/Iron Pyroclastic Resonance Prism *(currently pettable in prototype)* |
| **Ascension Line** | *(Planned Stage I)* Cinder Newt → **Kiln Drake** (Stage II) |
| **Implementation Status** | **Live Prototype** (spawns naturally & verified in VS `1.22` with full 5-layer `AetherProceduralRig`) |

---

## 1. Overview & Field Identification

The **Kiln Drake** is a broad-shouldered, basalt-plated terrestrial drake whose cracked charcoal hide radiates the steady cherry-orange glow of a smithy hearth.

- **Silhouette & Coloration:** Thick obsidian-gray magma-cracked scales veined in glowing orange, heavy forged iron-bronze vambraces and chest harness, an intensely **glowing molten furnace chest and belly** (`"glow": 240`), fiery slit eyes and ember jaw slits (`"glow": 235–240`), swept ember-tipped obsidian horns, and **folded glowing amber-orange leathery wings** (`"glow": 215–220`) flared across its back.
- **Vocalizations & Ambient Tells:** Voices the deep gravelly `pyroclastic-draconidae` 6-mood vocal set — bellows-like ambient rumbles (`random`), warm hearth-purr content growls (`happy`), crackling cinder-snort furnace roars (`angry`), low smoky groans when wounded or soaked (`sad`), booming territorial courtship grumbles (`mating`), and `contact` answer-back rumbles with nearby [Cinder Newts](cinder-newt.md) — while shedding steady upward-drifting **orange forge sparks** around its shoulders and chest vents.
- **Lookalikes:** Unmistakable at any distance — far heavier, lower-slung, and warmer-glowing than any flying dragon or vanilla bear.

---

## 2. Lore & Ecological Origins

Across sun-baked basalt ridges and geothermal gravel badlands where **Pyroclastic Resonance** warms the bedrock (see [World Lore](../WORLD_LORE.md)), heavy salamander-drakes evolved an internal mineral-oxidizing furnace fueled by grazing [Cinderwort](../flora/cinderwort.md) bulbs and swallowing iron-rich gravel.

Because thick basalt carapace plates, iron-rich slag bones, and dense mineral furnace organs give Kiln Drakes a **`540 kg` base dry mass** (scaling steeply into multi-ton Elders) — **more than `4×` the bulk density** of hollow-boned winged flyers or buoyant Lung dragons — real gravity ($g = 9.81\text{ m/s}^2$, `AetherFlightMode.Terrestrial`) keeps them **strictly terrestrial** (see [World Lore — Atmospheric Flight Physics](../WORLD_LORE.md#5-atmospheric-flight-physics--why-wingless-dragons-can-fly)). If a bonded Kiln Drake boards a small **Atlas Core / Horizons & Hulls** airship deck, its real biological mass genuinely trims and weighs down the hull! Rather than flying, their folded ember-warm wings serve exclusively as heat radiators, threat displays, and stabilizers when charging down rocky slopes. Seraph blacksmiths treasure bonded Kiln Drakes above almost any other homestead partner — a resting Kiln Drake curled beside a smithy radiates comforting winter warmth and turns an outpost into a fortress.

---

## 3. Anatomy, Motion & Behavior

Built on a 38-cuboid heavy armored quadruped rig driven by `AetherProceduralRig`:

- **Anatomical Adaptations:** Reinforced basalt leg plates, glowing thoracic heat vents (`FurnaceChest`, `EmberVentL/R`), folded heat-radiating wings (`WingL/R_Inner` → `Tip`), and a 3-segment spiked tail.
- **Wild Routine:** Patrols rocky hillsides and dry grasslands with heavy deliberate strides (`wander` movespeed `0.007`), climbs rapidly out of cold water (`getoutofwater`, priority `1.8` — Kiln Drakes strongly dislike soaking!), and settles frequently into coiled resting crouches (`sit` durations `5–15s`).
- **Readable Body Language (Live Procedural Rig):**
  - **Furnace-Breath Wing Mantle:** Wings rise and settle slowly with its deep `0.32 Hz` breathing rhythm, flaring outward aggressively during `Run` or sudden `PlantStop` halts.
  - **Heavy Terrain-Slope Alignment:** Pitches its massive torso smoothly uphill and downhill across craggy terrain (`SampleHalfLength: 0.85`).
  - **Steady Guard Gaze:** Turns its horned drake head deliberately to track any approaching creature within `12` blocks.
- **Temperament:** Stoic, territorial if struck, and fiercely loyal once fed and bonded.

---

## 4. Habitat & Natural Spawning

Synced directly to `assets/aetherkin/entities/kilndrake.json`:

- **Terrain & Cover:** Surface-only (`tryOnlySurface: true`); inhabits open rocky terrain, dry grass, scrub, and warm clearings (`game:air`, `game:tallgrass-*`, `game:flower-*`, `game:snowlayer-*`).
- **Climate Window:** Cool-temperate to scorching arid (`-5°C` to `48°C`, rainfall `0.0–0.85`), avoiding soaked rainforests and deep sub-zero tundra.
- **Social Structure:** Solitary prowlers (`TriesPerChunk: 0.032`, `groupSize: 1`, runtime cap `4`).

---

## 5. Ecology, Diet & Food Web

- **Wild Diet:** Carnivore (`meat`, weight `1.0`) supplemented by mineral charcoal and hot-spiced [Cinderwort](../flora/cinderwort.md) bulbs to stoke its internal furnace.
- **Symbiotic Flora:** Directly tied to [Cinderwort](../flora/cinderwort.md) for diet, bonding jerky, heatproof harness wax, and Pyroclastic Prism oil.
- **Ecological Role:** Heavy rocky-terrain apex grazer/predator that keeps wolves and aggressive beasts well away from its basking ridge.

---

## 6. Taming & Resonance Bonding

> **Prototype Note:** Live prototype Kiln Drakes include `pettable` (`minGeneration: 0`). The full bonding ritual below defines the target full-mod gameplay loop.

- **Preparation *(Designed)*:** Craft `4–6` pieces of **Ember-Spiced Jerky** (seared meat + crushed [Cinderwort](../flora/cinderwort.md)) and a **Tin-Bronze or Iron Pyroclastic Resonance Prism** treated with Cinderwort tallow oil.
- **Approach & Trust Protocol *(Designed)*:**
  1. Approach calmly on dry stone during daylight (never during rain or near deep water, which agitates wild drakes).
  2. Watch its folded wings: **flared high wings** mean stand back; **relaxed breathing wings** mean it is receptive.
  3. Toss Ember-Spiced Jerky within `4` blocks; after `3–4` feedings, the drake sits and banks its ember glow to a calm golden warmth.
  4. Raise your **Pyroclastic Resonance Prism** to seal the bond.
- **What Breaks Trust:** Throwing water buckets, driving it into rivers, attacking it, or offering raw soggy food.
- **Bond Confirmation:** Chest furnace pulses bright amber-gold once with a low satisfied rumble; unlocks Guard, Follow, and Hearth-Rest commands.

---

## 7. Breeding, Rearing & Ascension

- **Courtship & Pairing *(Designed)*:** Two bonded Kiln Drakes fed Ember-Spiced Jerky beside an active firepit or stone hearth produce a heat-baked **Basalt Clutch Egg**.
- **Nesting & Hatching *(Designed)*:** Must be incubated `14` in-game days on a warm **charcoal/ash bed within `4` blocks of an active firepit or bloomery**, hatching an adorable fiery-tailed Stage I *Cinder Newt*.
- **Juvenile Rearing & Ascension *(Planned)*:** Raise a *Cinder Newt* near hearth warmth on meat scraps and Cinderwort bulbs; fitting a forged **Iron-Bronze Furnace Harness** beside a lit bloomery ascends it into a full armored **Kiln Drake**.

---

## 8. Partner Utility, Riding & Combat

- **Homestead & Forge Utility *(Designed)*:**
  - **Living Winter Hearth:** Resting beside a Kiln Drake radiates gentle ambient warmth (`+8°C` local buffer) during blizzards.
  - **Bloomery Helper *(Planned)*:** Bonded Kiln Drakes resting near a smithy slightly stretch charcoal fuel efficiency and guard workshops from nighttime drifters.
- **Combat Profile:** Tanky `60` HP heavy bruiser — the toughest grounded defender in the core roster, built to hold choke points and protect homestead yards.

---

## 9. Rare Morphs, Seasonal Variations & Ethical Forage

- **Coat & Glow Morphs *(Planned)*:**
  - *Blue-Kiln Steel Morph* (rare in high-iron magnetite ridges): deep blue-black iron scales with white-blue forge-hot vents.
  - *Copper-Slag Morph* (warm arid canyons): oxidized bronze-green plates over fiery amber vents.
- **Non-Lethal Forage *(Designed)*:** Scraping cooled slag beads from its resting stones yields **Kiln-Tempered Slag Grit** (useful abrasive for sharpening tools and polishing Iron Prisms).

---

## 10. Field Notes & Cross-References

> *"The winter my firewood ran short, Old Cinder curled beside the anvil and kept the whole smithy thawed till April. Feed a Kiln Drake Cinderwort and keep it dry, and it'll guard your door better than an iron gate."* — Journal of Blacksmith H. Vance

- **Evolution Line:** *(Planned Stage I)* Cinder Newt → **Stage II Kiln Drake**
- **Symbiotic Flora:** [Cinderwort](../flora/cinderwort.md)
- **World Context:** [World Lore — The Resonance Awakening](../WORLD_LORE.md)
