---
id: aetherkin:prismwyvern
common_name: Prism Wyvern
binomial: Draco crystallinus
family: Quartz Draconidae
stage: Stage II (Adult Crystalline Wyvern)
affinity: Temporal / Quartz
habitat_tier: Sky
tameable: true
rideable: true
status: Live Prototype
---

# Prism Wyvern (*Draco crystallinus*)

> *Dark slate scales crowned in faceted amethyst, its luminous crystal wing-blades humming softly like struck quartz glass in twilight air.*

## Infobox

| Field | Value |
|---|---|
| **Mod ID** | `aetherkin:prismwyvern` |
| **Scientific Name** | *Draco crystallinus* |
| **Family & Stage** | Quartz Draconidae — Stage II (Adult Crystalline Wyvern) |
| **Resonance Affinity** | Temporal / Quartz |
| **Role** | Agile Crystal Sky-Mount, Cavern Scout & Ore Resonator |
| **Size & Weight Range** | Starts at `~3.2–4.7` blocks (`0.95×–1.38×`, `185–470 kg`) and **grows with age up to `~9.5` blocks** (`2.80×`, `2,750 kg`) · **Indeterminate Elder Morphology:** grows tiered amethyst crests, crystal wing-spurs & 3-pronged tail fan |
| **Vitality** | `55` HP · Fall Damage Multiplier `0.0` (immune to fall damage) |
| **Procedural Rig** | `AetherRigProfile.PrismWyvern()` — 3-segment crystal wing flex (`Inner/Mid/Tip`), 3-link crystal-tipped tail spring, dragon head gaze & turn anticipation, inward banking up to `34°`, `AirbrakeFlare` |
| **Spawn Climate** | `-22°C` to `34°C` · Rain `0.0–1.0` |
| **Natural Density** | Worldgen `0.03` tries/chunk · Solitary (`groupSize 1`) · Runtime max `4` (chance `0.003`) |
| **Activity Peak** | Crepuscular & Nocturnal (wings refract starlight and twilight brilliantly) |
| **Diet** | Mineral-rich quartz grit, mountain game, and [Aetherbloom](../flora/aetherbloom.md) nectar |
| **Taming Requirement** | Hand-feed favorite diet (`clearquartz`, `meat`, `berry`) to `80` Trust + **Brass Resonance Prism** (`aetherkin:resonanceprism-brass`), or ascend a bonded [Quartz Hatchling](quartz-hatchling.md) |
| **Ascension Line** | *(Planned Stage I)* Quartz Hatchling → **Prism Wyvern** (Stage II) |
| **Implementation Status** | **Live Prototype** (spawns naturally, glides cleanly, rideable with 3D flight + 5-layer `AetherProceduralRig` in VS `1.22`) |

---

## 1. Overview & Field Identification

The **Prism Wyvern** pairs rugged volcanic-slate draconic armor with razor-faceted, glowing **amethyst-and-prism-white quartz wings and horns**.

- **Silhouette & Coloration:** Dark charcoal-slate scaled hide with pale lavender-grey underbelly, fierce horned dragon skull with glowing **violet-amethyst slit eyes** (`"glow": 230`), swept translucent-looking crystalline crown horns, broad 3-segment wings framed by glowing **amethyst crystal blades** (`"glow": 200–225`), and an articulated tail ending in a glowing quartz spike cluster.
- **Vocalizations & Ambient Tells:** Sheds shimmering **violet-lavender prism motes** from its crystal wing edges and voices the `quartz-draconidae` 6-mood acoustic profile — glassy chiming `happy` trills, piercing quartz-edge `angry` screeches, mournful crystalline `sad` whines, harmonic twilight `mating` resonance calls, ambient `random` wing-chimes, and kin `contact` replies with nearby [Quartz Hatchlings](quartz-hatchling.md) and wyverns.
- **Lookalikes:** Sharper, darker, and more angular than the serene [Galewing Manta](galewing-manta.md) or wingless [Aurelung](aurelung.md).

---

## 2. Lore & Ecological Origins

Where deep **quartz geodes, amethyst vugs, and slate strata** absorb steady Latent Temporal Resonance (see [World Lore](../WORLD_LORE.md)), rock-dwelling drakes developed a unique mineral metabolism. By ingesting fine quartz grit and grazing twilight [Aetherbloom](../flora/aetherbloom.md) meadows, *Draco crystallinus* precipitates crystalline lattice plates directly along its wing digits, dorsal spine, and tail tip.

Those wing prisms are not dead stone — grown atop hollow avian-style wing bones, they form swept mid-aspect aerodynamic airfoils (`AerodynamicWing`: $S = 44.0\text{ m}^2$, $AR = 6.2$, `180 kg` base dry mass) that obey real gravity ($g = 9.81\text{ m/s}^2$) and **Atlas Core** atmospheric physics (see [World Lore — Atmospheric Flight Physics](../WORLD_LORE.md#5-atmospheric-flight-physics--why-wingless-dragons-can-fly)). Built as a fast dive-and-zoom cruiser (`v_stall ≈ 5.44 b/s` wild / `6.48 b/s` mounted at sea level; cruise `10.5 b/s`), a Prism Wyvern carries its weight nearly for free at cruising airspeed and climbs swiftly along orographic ridge updrafts, whereas hovering or pulling nose-high below stall speed drains stamina rapidly and dips the nose to recover airspeed. Carrying a rider in heavy steel or Quartzback plate armor noticeably lengthens its takeoff run and raises stall speed; thinning mountain air and the top-of-world warm inversion (`y > MapSizeY - 56`) set a smooth natural altitude ceiling, and a **Fang & Forge** `wings` shred cuts effective wing area (`0.45 S`) to force the wyvern down under real gravity.

---

## 3. Anatomy, Motion & Behavior

Built on a 38-cuboid winged wyvern skeleton driven by `AetherProceduralRig`:

- **Anatomical Adaptations:** Three-segment sweeping crystalline wings (`WingL/R_Inner` → `Mid` → `Tip`) combine rigid-looking gem shards with elastic joint articulation; amethyst talons grip cliff faces effortlessly.
- **Wild Routine:** Patrols elevated valleys, rocky ridges, and clearings at `~5.0` blocks clearance (`wildGlideSpeed: 0.05`), banking in deliberate wide loops.
- **Readable Body Language (Live Procedural Rig):**
  - **Sharp Wing Sweep & Banking:** Rolls cleanly inward up to `34°` through banked turns while outer crystal wingtips sweep backward at cruising speed and flex dynamically during climbs/dives.
  - **Predatory Gaze Lock:** Tracks approaching players up to `15` blocks away with synchronized neck and horned head movement.
  - **Airbrake Wing Cup:** Abrupt deceleration from `Fly` to `Hover` triggers `AirbrakeFlare`, flaring the amethyst wings forward and whipping the crystal-tipped tail downward.
- **Temperament:** Alert and proud, yet calm unless provoked; respects travelers who approach with glowing quartz or Aetherbloom oil rather than drawn bows.

---

## 4. Habitat & Natural Spawning

Synced directly to `assets/aetherkin/entities/prismwyvern.json`:

- **Terrain & Cover:** `habitat: "Air"` (`tryOnlySurface: true`); spawns cleanly across open skies, meadows, rocky hills, and snowfields (`game:air`, `game:tallgrass-*`, `game:snowlayer-*`, `game:flower-*`).
- **Climate Window:** Cold-temperate to warm highlands (`-22°C` to `34°C`, rainfall `0.0–1.0`).
- **Social Structure:** Solitary aerial scouts (`TriesPerChunk: 0.03`, `groupSize: 1`, runtime cap `4`).

---

## 5. Ecology, Diet & Food Web

- **Wild Diet:** Carnivorous hunter supplemented by trace mineral ingestion (clear quartz bits and crushed amethyst) and twilight [Aetherbloom](../flora/aetherbloom.md) nectar.
- **Symbiotic Flora:** Relies on [Aetherbloom](../flora/aetherbloom.md) oil for clean resonance balance and responds to the acoustic pitch of alpine [Cloudspire Reeds](../flora/cloudspire-reed.md).
- **Ecological Role:** Aerial apex scout of quartz highlands; keeps cliffside pests in check and naturally highlights temporal-quartz corridors.

---

## 6. Taming & Resonance Bonding

> **Live Bonding Requirement:** Wild Prism Wyverns spawn **untamed** and refuse wild riders — earn Trust with their preferred diet and attune a **Brass Resonance Prism** before mounting, or ascend a bonded [Quartz Hatchling](quartz-hatchling.md).

- **Preparation *(Designed)*:** Bring `4–6` **Clear Quartz Crystals** glazed in [Aetherbloom](../flora/aetherbloom.md) Nectar, fresh meat, and a **Brass-Quartz Temporal Resonance Prism**.
- **Approach & Trust Protocol *(Designed)*:**
  1. Stand on an open rocky outcrop or quartz seam at twilight holding a glazed quartz crystal aloft.
  2. When the wyvern banks inward and hovers overhead, toss the glazed quartz + meat cleanly into open space without stepping underneath its wings.
  3. Once its violet eye glow softens and its crystal tail sways rhythmically, harmonize your **Temporal Resonance Prism** to bind.
- **What Breaks Trust:** Striking its crystal wings with pickaxes/weapons, loud combat nearby, or attempting to tether it inside tight subterranean tunnels too narrow for its wingspan.
- **Bond Confirmation:** A ringing quartz harmonic echoes across all six wing prisms, and the wyvern descends gently to ground hover.

---

## 7. Breeding, Rearing & Ascension

- **Courtship & Pairing *(Designed)*:** Two bonded Prism Wyverns housed near a quartz-lined cliff roost and fed Aetherbloom-glazed meat produce a faceted **Geode Egg**.
- **Nesting & Hatching *(Designed)*:** Incubates for `15` in-game days nestled atop at least `4` clear quartz blocks (`10°C–28°C`), hatching a small wingless Stage I *Quartz Hatchling*.
- **Juvenile Rearing & Ascension *(Planned)*:** Raise a *Quartz Hatchling* on meat scraps and Aetherbloom petals; presenting a **Polished Amethyst Wing-Catalyst** at dusk sprouts its full crystalline wings as it ascends into a **Prism Wyvern**.

---

## 8. Partner Utility, Riding & Combat

- **Live Flight Controls (`EntityBehaviorAetherFlight`):**
  - **Mount:** Right-click the wyvern saddle (`Rider` AP).
  - **Steer:** `W / A / S / D` steers crisply (`cruiseSpeed: 0.32`, sprint boost `1.45×` = `0.464`).
  - **Altitude:** `Space` climbs (`0.17`); `Ctrl` descends (`0.15`, while `Shift` dismounts cleanly); `fallDamageMultiplier: 0.0`.
- **Prospecting Utility *(Designed)*:** When gliding low over stone cliffs or open canyons, a bonded Prism Wyvern's wing prisms chime softly above rich quartz, amethyst, or silver seams.
- **Combat Profile:** Sturdy `55` HP agile aerial defender; swift vertical getaway and high resilience against minor strikes.

---

## 9. Rare Morphs, Seasonal Variations & Ethical Forage

- **Coat & Glow Morphs *(Planned)*:**
  - *Citrine Prism Morph* (arid canyons): sandstone-gray hide with warm honey-amber quartz blades.
  - *Glacial Quartz Morph* (high northern snowfields): pale frost-slate scales with ice-cyan wing prisms.
- **Non-Lethal Forage *(Designed)*:** Gently brushing loose crystal splinters after flights yields **Resonant Quartz Dust** (used for Prism lens polishing and luminous glasscraft).

---

## 10. Field Notes & Cross-References

> *"You hear a Prism Wyvern a heartbeat before you see it — not a roar, but the clean ringing chime of six glass bells slicing the dusk wind."* — Prospector's Field Log

- **Evolution Line:** *(Planned Stage I)* Quartz Hatchling → **Stage II Prism Wyvern**
- **Symbiotic Flora:** [Aetherbloom](../flora/aetherbloom.md) · secondary [Cloudspire Reed](../flora/cloudspire-reed.md)
- **World Context:** [World Lore — The Resonance Awakening](../WORLD_LORE.md)
