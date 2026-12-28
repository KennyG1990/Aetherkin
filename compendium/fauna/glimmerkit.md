---
id: aetherkin:glimmerkit
common_name: Glimmerkit
binomial: Vulpes temporalis (juv.)
family: Temporal Vulpinidae
stage: Stage I (Juvenile Starter)
affinity: Temporal / Quartz
habitat_tier: Surface
tameable: true
rideable: false
status: Live Prototype
---

# Glimmerkit (*Vulpes temporalis* juv.)

> *Oversized ears twitching above the clover, trailing a single warm turquoise lantern-tail like a wandering firefly.*

## Infobox

| Field | Value |
|---|---|
| **Mod ID** | `aetherkin:glimmerkit` |
| **Scientific Name** | *Vulpes temporalis* (juvenile stage) |
| **Family & Stage** | Temporal Vulpinidae — Stage I (Juvenile Starter) |
| **Resonance Affinity** | Temporal / Quartz |
| **Role** | Early-Game Starter Companion & Bonding Initiate |
| **Size & Weight Range** | Ranges from `~0.7–1.0` blocks at spawn (`0.85×–1.15×`, `3–6 kg`), maturing up to `~1.0` blocks (`1.22×`, `7 kg`) |
| **Vitality** | `10` HP · Fall Damage Multiplier `1.0` |
| **Procedural Rig** | `AetherRigProfile.Glimmerkit()` — lively 4-link lantern tail spring, playful ear flicks, slope alignment, smooth gaze tracking, `PlantStop` & `StandUp` bridges |
| **Spawn Climate** | `-25°C` to `36°C` · Rain `0.0–1.0` |
| **Natural Density** | Worldgen `0.05` tries/chunk · Group `1.5 ± 1` · Runtime max `8` (chance `0.005`) · Also accompanies wild [`aetherkin:chronofox`](chronofox.md) |
| **Activity Peak** | Diurnal & Twilight (active in sunny meadows and dusk clearings; prefers light level ~18) |
| **Diet** | Sweet berries, wild fruit, small scraps of cooked meat, and [Aetherbloom](../flora/aetherbloom.md) petals |
| **Taming Requirement** | *(Planned full-mod loop)* Sweet Berries + Copper Resonance Prism (lowest entry tier; no brass required) *(currently pettable in prototype)* |
| **Ascension Line** | **Glimmerkit** (Stage I) → [Chronofox](chronofox.md) (Stage II) *(+ planned regional seasonal branches)* |
| **Implementation Status** | **Live Prototype** (spawns naturally & verified in VS `1.22` with full 5-layer `AetherProceduralRig`) |

---

## 1. Overview & Field Identification

The **Glimmerkit** is the juvenile Stage I form of *Vulpes temporalis* and the quintessential **first companion** for new seraph naturalists.

- **Silhouette & Coloration:** Compact, round-faced warm russet-amber kit with creamy cheek tufts, proportionally **oversized dark-tipped ears**, bright expressive eyes, tiny dark-brown paws, and a **single fluffy cream-and-turquoise lantern tail** (`"glow": 220`).
- **Vocalizations & Ambient Tells:** Chirps with a high, playful fox yip (`pitch 1.45 ± 0.15`, slightly more frequent than adults at `idleSoundChance: 0.02`) and leaves faint upward-drifting **aqua sparkles** wherever it hops.
- **Lookalikes:** Easily distinguished from adult [Chronofoxes](chronofox.md) by its half-scale stature (`4 kg` vs. `12 kg`), single glowing tail instead of twin flame tails, and lack of a chest collar.

---

## 2. Lore & Ecological Origins

Every [Chronofox](chronofox.md) begins life as a **Glimmerkit**. Born with only a single nascent resonance filament in its tail, a wild kit absorbs gentle Latent Temporal Resonance from quartz-rich meadows and [Aetherbloom](../flora/aetherbloom.md) pollen over its first several seasons.

Because juvenile resonance is still malleable, Glimmerkits are far more open to forming bonds with seraphs than guarded adult foxes. Historically, frontier naturalists called them *"candle-pups"* because a curious wild kit will sometimes trot along twenty paces behind a lantern-bearing traveler through twilight birch woods, drawn by warm light and sweet smells.

---

## 3. Anatomy, Motion & Behavior

Glimmerkits have quicker breathing, perkier head turns, and bouncier secondary physics than adults (`BreathFreqHz: 0.62` vs. `0.45`, `SpineTurnGain: 0.28`):

- **Anatomical Adaptations:** Large dish-like ears capture faint vibrations from underground quartz veins and distant footsteps; its single 4-segment tail (`Tail_Base` → `Tail_Mid` → `Tail_Glow` → `Tail_Flame`) stays lifted like a beacon in tall grass.
- **Wild Routine:** Trots eagerly across meadows and light woodland (`wander` movespeed `0.007`), frequently sits in sunbeams or flower patches (`sit` durations `4–12s`), splashes swiftly back onto shore if it wades into streams (`getoutofwater`), and tags along behind adult [Chronofoxes](chronofox.md).
- **Readable Body Language (Live Procedural Rig):**
  - **Curious Gaze Lock:** Tilts its oversized head up to look straight into an approaching player's eyes from up to `10` blocks away.
  - **Playful Ear Micro-Life:** Alternates crisp left/right ear flicks while idle; tucks ears flat when startled or sprinting.
  - **Smooth Transitions:** Rises naturally from a seated pose (`StandUp`) before trotting off and absorbs sudden halts with a tiny front-paw recoil (`PlantStop`) while its lantern tail whips softly overhead.
- **Temperament:** Playful, timid around loud noises or predators (wolves/bears), and quick to warm up to gentle crouching players offering berries.

---

## 4. Habitat & Natural Spawning

Synced directly to `assets/aetherkin/entities/glimmerkit.json`:

- **Terrain & Cover:** Surface-only (`tryOnlySurface: true`); inhabits open air, tall grass (`game:tallgrass-*`), snow layers (`game:snowlayer-*`), and flower meadows (`game:flower-*`).
- **Climate Window:** Broad temperate adaptability (`-25°C` to `36°C`, rainfall `0.0–1.0`), making Glimmerkits discoverable right near typical Vintage Story starting zones.
- **Social Structure:** Spawns in small playful pairs/siblings (`avg 1.5 ± 1`) or natively alongside wild adult [Chronofoxes](chronofox.md).

---

## 5. Ecology, Diet & Food Web

- **Wild Diet:** Prefers soft, sweet forage — wild cranberries, currants, blueberries, crushed [Aetherbloom](../flora/aetherbloom.md) petals, and tiny insect or meat morsels.
- **Symbiotic Flora:** Relies on [Aetherbloom](../flora/aetherbloom.md) meadows both for tall-grass cover and for trace quartz nectar essential to healthy tail luminescence.
- **Ecological Role:** Low-tier omnivorous forager and meadow pollinator; vulnerable to wolves and hyenas if separated from an adult Chronofox or bonded seraph.

---

## 6. Taming & Resonance Bonding

> **Prototype Note:** Live prototype Glimmerkits already support `pettable` (`minGeneration: 0`). The Copper Prism flow below describes the full-mod starter bonding loop.

- **Preparation:** Easily achievable in the **Copper Age** — carry a handful of fresh berries (currants or blueberries), `1–2` [Aetherbloom](../flora/aetherbloom.md) petals, and a basic **Copper Resonance Prism**.
- **Approach & Trust Protocol:**
  1. Crouch slowly within `5` blocks; wait until the Glimmerkit turns its head to lock eyes and flicks an ear forward.
  2. Drop or hand-offer berries; after `2–3` feedings, it will trot closer and sit at your feet.
  3. Pet gently (empty hand) to calm its skittishness, then raise the Copper Resonance Prism once aqua sparkles double around its tail.
- **What Breaks Trust:** Sprinting, jumping repeatedly right on top of it, swinging tools, or allowing hostile mobs nearby during feeding.
- **Bond Confirmation:** Emits an excited high-pitched double-yip and circles the player once; unlocks Follow, Sit, and Homestead Tether states.

---

## 7. Breeding, Rearing & Ascension

- **Breeding:** As a Stage I juvenile, Glimmerkits **cannot breed** until they ascend into adult [Chronofoxes](chronofox.md).
- **Rearing Care *(Designed)*:** Feed regularly with berries or light meat scraps and pet once per day to build **Resonance Maturity**. Keep sheltered during heavy blizzards or deep-rift nights until matured.
- **Stage I → Stage II Ascension Protocol *(Designed)*:**
  1. **Bond & Mileage:** Reach high trust + travel at least `2` full in-game days alongside your Glimmerkit.
  2. **Botanical Diet:** Feed `4` servings of [Aetherbloom](../flora/aetherbloom.md) Nectar across separate dusk cycles.
  3. **Crafted Catalyst:** Equip a crafted **Brass & Quartz Temporal Collar** (brass ingot + clear quartz + Aetherbloom oil) during **dusk or twilight**.
  4. **Result:** The kit's single tail bifurcates into twin cyan flame-tails and it matures seamlessly into a full adult [Chronofox](chronofox.md) (inheriting bond level, name, and generation).
- **Planned Branched Ascensions *(Future Volumes)*:**
  - *Frostveil Fox:* Ascending in winter (`< -8°C`) with a Silver-Quartz Collar.
  - *Solstice Fox:* Ascending at noon in warm savanna (`> 26°C`) with a Sun-Amber Collar.

---

## 8. Partner Utility, Riding & Combat

- **Exploration & Early Survival *(Designed)*:** Cannot be ridden (`4 kg`), but acts as a living **twilight lantern-scout** — its glowing tail gently marks trails at dusk, and its keen nose occasionally alerts players to nearby berry bushes, surface quartz bits, and wild [Aetherbloom](../flora/aetherbloom.md).
- **Homestead Comfort:** Playful morale companion around camps and farms; safe around poultry once bonded.
- **Combat Profile:** Fragile (`10` HP) non-combatant. Automatically flees behind the player or retreats to a safe distance whenever hostilities begin.

---

## 9. Rare Morphs, Seasonal Variations & Ethical Forage

- **Coat & Glow Morphs *(Planned)*:**
  - *Dewdrop Kit:* Rare mint-green tail flame found near spring waterfalls.
  - *Starlight Kit:* Rare indigo-tipped ears that preserve a deeper midnight highlight upon ascending.
- **Seasonal Adaptation:** Curls tightly beside warm firepits or campfires during winter nights.
- **Non-Lethal Forage:** Petting a happy Glimmerkit occasionally yields a pinch of **Glimmer Fuzz** (mild luminous tinder for starter torches).

---

## 10. Field Notes & Cross-References

> *"If you want a loyal Chronofox, never try to corner an old wild one first. Win the trust of a Glimmerkit with sweet currants, craft its brass collar by your own anvil, and it will walk beside you through every rust storm to come."* — Apprentice Tamer's Primer, Ch. 1

- **Evolution Line:** **Stage I Glimmerkit** → Stage II [Chronofox](chronofox.md)
- **Symbiotic Flora:** [Aetherbloom](../flora/aetherbloom.md)
- **World Context:** [World Lore — The Resonance Awakening](../WORLD_LORE.md)
