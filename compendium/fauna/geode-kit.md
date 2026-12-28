---
id: aetherkin:geodekit
common_name: Geode Kit
binomial: Manis drusilla
family: Cavern Manidae
stage: Stage I (Cavern Pangolin Pup)
affinity: Temporal / Mineral-Quartz
habitat_tier: Cavern
tameable: true
rideable: false
status: Live Prototype
---

# Geode Kit (*Manis drusilla*)

> *A fistful of living limestone and budding amethyst scuttling along karst ledges, curling instantly into a glittering pebble at the snap of a boot.*

## Infobox

| Field | Value |
|---|---|
| **Mod ID** | `aetherkin:geodekit` |
| **Scientific Name** | *Manis drusilla* |
| **Family & Stage** | Cavern Manidae — Stage I (Cavern Pangolin Pup) |
| **Resonance Affinity** | Temporal / Mineral-Quartz |
| **Role** | Skittish Karst Forager & Stage I Armored-Mount Starter |
| **Size & Weight Range** | Starts at `~0.70–0.94` blocks (`0.85×–1.15×`, `9–21 kg`) and matures up to `~1.02` blocks (`1.24×`, `27 kg`) · Compact Juvenile Stage (`indeterminate: false`) |
| **Vitality** | `16` HP · Fall Damage Multiplier `1.0` |
| **Procedural Rig** | `AetherRigProfile.GeodeKit()` — terrain-slope pitch alignment, sniffing head bob, nimble 2-link plated tail spring, and curled-ball `sit` rest posture |
| **Spawn Climate** | `-10°C` to `28°C` · Rain `0.0–0.90` (Limestone Ridges, Karst Hollows & Cool Rocky Slopes) |
| **Natural Density** | Worldgen `0.038` tries/chunk · Group `1.2 ± 1` · Runtime max `5` (chance `0.0035`) |
| **Activity Peak** | Nocturnal (emerges at dusk to forage cave mushrooms, roots, and loose quartz gravel) |
| **Diet** | Clear quartz shards, cave mushrooms, and root vegetables (`clearquartz`, `quartz`, `mushroom`, `vegetable`, `turnip`, `carrot`, `stone`) |
| **Taming Requirement** | Approach slowly (crouch so it does not bolt!), hand-feed to `40` Trust, then attune with a **Copper or Brass Resonance Prism** |
| **Ascension Line** | **Geode Kit** (Stage I) → [Quartzback Pangolin](quartzback.md) (Stage II — via **Temporal Brass Collar**) |
| **Implementation Status** | **Live Prototype** (spawns naturally & verified in VS `1.22.8` with tactical `fleeentity` AI, `AetherProceduralRig` & Fang & Forge support) |

---

## 1. Overview & Field Identification

The **Geode Kit** is a compact, endearing cavern pangolin pup whose pale limestone shingle scales disguise it seamlessly among gravel scree until its dorsal crystals catch twilight.

- **Silhouette & Coloration:** Overlapping warm limestone-gray dermal plates over a soft taupe underbelly, three budding **glowing glacial-cyan and amethyst quartz crystal clusters** rising from its arched back (`"glow": 215–220`), dark slate digging claws, a tapered pale sniffing snout, bright round **mineral-cyan cave eyes** (`"glow": 225`), and a chunky plated tail tipped with a glowing amethyst crystal bud.
- **Vocalizations & Ambient Tells:** Quiet mineral clicking when its dorsal scales shift; leaves faint violet-cyan crystal dust motes drifting upward as it roots through soil and cave moss.
- **Lookalikes:** Easily distinguished from a [Pebble Shell](pebble-shell.md) by its tapering anteater-like snout, overlapping shingle armor instead of a domed moss shell, and crystalline mineral buds instead of mushrooms.

---

## 2. Lore & Ecological Origins

Beneath Vintage Story's chalk, limestone, and slate strata where mineral-rich groundwater percolates through **Temporal Resonance** fissures (see [World Lore](../WORLD_LORE.md)), burrowing **Cavern Manidae** evolved keratin armor plates mineralized directly with dissolved quartz silica. Juvenile Geode Kits hatch soft-scaled inside deep burrow chambers and rapidly mineralize their first cyan-amethyst dorsal buds by swallowing grit, clear quartz splinters, and cavern fungi.

Prospectors value wild Geode Kits as living geological indicators: wherever pups gather along rocky ravines at twilight, clear quartz veins and rich limestone karst caverns almost certainly lie nearby.

---

## 3. Anatomy, Motion & Behavior

Built on a 24-cuboid native armored-quadruped rig driven by `AetherProceduralRig`:

- **Anatomical Adaptations:** Arched shingle carapace (`BackArch`), stubby front excavating claws (`LegFL/FR_Claw`), low-pitched ground-sniffing snout (`Head` → `Snout` → `NoseTip`), and a counter-balancing 2-segment armored tail (`Tail1` → `Tail2`).
- **Wild Routine & Tactical Flee AI:** Unlike bolder surface starters, wild Geode Kits run real **`fleeentity` tactical evasion** (`seekingRange: 8`, `movespeed: 0.028`, `instafleeOnDamageChance: 1.0`, `maxGeneration: 1`), bolting rapidly from sprinting players, wolves, bears, hyenas, and foxes! When safe, they wander gently (`movespeed: 0.0065`) and frequently curl into a tight pebble-like defensive ball (`sit` animation).
- **Readable Body Language (Live Procedural Rig):**
  - **Terrain-Slope Hug:** Pitches its low armored chassis cleanly along steep scree slopes (`SampleHalfLength: 0.40`).
  - **Alert Nose & Tail Sway:** Sniffs curiously toward nearby quartz or root vegetables while its plated tail trails smoothly behind turns.
- **Temperament:** Shy and skittish while wild (`generation < 2`), becoming an affectionate, unflinching subterranean companion once bonded (`generation = 2` disables fleeing from its partner!).

---

## 4. Habitat & Natural Spawning

Synced directly to `assets/aetherkin/entities/geodekit.json`:

- **Terrain & Cover:** Surface and cavern-mouth rocky terrain (`tryOnlySurface: true`, `insideBlockCodes`: `game:air`, `game:tallgrass-*`, `game:flower-*`, `game:snowlayer-*`).
- **Climate Window:** Cool-temperate to mild highlands (`-10°C` to `28°C`, rainfall `0.0–0.90`), avoiding extreme glacial ice caps and drowned rainforests.
- **Social Structure:** Often spawns near an adult [Quartzback Pangolin](quartzback.md) (`companions` pairing) or in solitary/paired juvenile burrows (`TriesPerChunk: 0.038`, `groupSize: 1.2 ± 1`, runtime cap `5`).

---

## 5. Ecology, Diet & Food Web

- **Wild Diet:** Lithovorous insectivore/forager consuming clear quartz shards, loose mineral pebbles, cave mushrooms, and crisp root vegetables like turnips and carrots (`dietKeywords: ["clearquartz", "quartz", "mushroom", "vegetable", "turnip", "carrot", "stone"]`).
- **Symbiotic Flora:** Frequently forages along dusk-lit [Aetherbloom](../flora/aetherbloom.md) outcrops where quartz-enriched soil sustains both blossoms and burrowing grubs.
- **Ecological Role:** Aerates rocky scree soils and spreads fungal spores through shallow cave entrances while serving as guarded offspring of formidable adult Quartzbacks.

---

## 6. Taming & Resonance Bonding

- **Preparation:** Pack `2–3` clear quartz shards, mushrooms, or turnips/carrots plus a **Copper or Brass Resonance Prism**.
- **Approach & Trust Protocol:**
  1. Wild Geode Kits bolt when approached aggressively (`fleeentity`, range `8` blocks) — approach gently around rocky cover or intercept calmly while it curls in a resting hollow.
  2. Offer clear quartz, mushrooms, or root vegetables (`+22` Trust per feeding; `2` feedings reach the `40` Trust bond threshold).
  3. Attune with your **Resonance Prism** — once bonded (`generation = 2`), its skittish `fleeentity` reflex stops completely!
- **What Breaks Trust:** Chasing it across rocks, hitting it (triggers immediate `fleeondamage` bolt), or attacking a nearby adult Quartzback.
- **Bond Confirmation:** Amethyst-cyan sparkles shimmer across its budding scales; sneak + right-click toggles Follow/Stay.

---

## 7. Breeding, Rearing & Ascension

- **Courtship & Pairing:** Bonded adult [Quartzback Pangolins](quartzback.md) dig shallow shale nests lined with mushrooms and gravel, rearing single stout Geode Kits.
- **Juvenile Rearing:** Feeding quartz and root vegetables steadily builds weight and scale density up to `1.24×` maturity.
- **Ascension Protocol (Live In-Game):**
  - Interact with a **bonded Geode Kit** while holding a crafted **Temporal Brass Collar** (`aetherkin:temporalcollar`, consumed on Ascension; a Brass Resonance Prism bonds the pup first without bypassing its catalyst).
  - Your pup immediately matures into a full armored, rideable bonded [Quartzback Pangolin](quartzback.md)!

---

## 8. Partner Utility, Riding & Combat

- **Exploration & Mobility:** Too compact to ride (`rideable: false`), but its glowing dorsal crystals act as a friendly living beacon when following you through twilight ravines and mine entrances.
- **Homestead & Crafting Utility:** Once bonded and well-fed (`satiety ≥ 40%`), empty-hand interaction once per day harvests ethical shed quartz shards (`perkKind: "quartz_shed"`).
- **Combat Profile:** Non-combatant juvenile (`16` HP) that relies on fleeing (`fleeentity`) and curling up rather than fighting.

---

## 9. Rare Morphs, Seasonal Variations & Ethical Forage

- **Coat & Glow Morphs *(Planned)*:**
  - *Chalk-Opal Pup* (chalk strata): pale ivory scales with iridescent blue-white quartz buds.
  - *Basalt-Garnet Pup* (volcanic borders): charcoal plates with warm rose-quartz dorsal tips.
- **Non-Lethal Forage & Fang & Forge Drops:** Daily ethical grooming collects shed crystal shards harmlessly. Under Fang & Forge, wild juveniles drop only common shingle-plates (`aetherkin:qback-plate`) and small claws (`aetherkin:qback-claw`) — never rare geode-sacs or trophy heart-geodes.

---

## 10. Field Notes & Cross-References

> *"Heard pebbles clinking behind the limestone wall and swung my lantern around expecting a drifter — instead, two bright blue eyes peeked out from a curled-up ball of quartz scales, eyeing the turnip in my pack."* — Prospector D. Halvorsen's Mine Log

- **Evolution Line:** **Stage I Geode Kit** → [Stage II Quartzback Pangolin](quartzback.md)
- **Symbiotic Flora:** [Aetherbloom](../flora/aetherbloom.md)
- **World Context:** [World Lore — The Resonance Awakening](../WORLD_LORE.md)
