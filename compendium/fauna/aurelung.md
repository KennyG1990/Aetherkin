---
id: aetherkin:aurelung
common_name: Aurelung
binomial: Draco nimbus
family: Zephyr Lungidae
stage: Stage II (Apex Sky-Serpent)
affinity: Zephyr / Storm
habitat_tier: Sky
tameable: true
rideable: true
status: Live Prototype
---

# Aurelung (*Draco nimbus*)

> *A ribbon of jade scales and golden antlers swimming effortlessly through high mountain clouds, trailing pale aqua wind-wisps across the horizon.*

## Infobox

| Field | Value |
|---|---|
| **Mod ID** | `aetherkin:aurelung` |
| **Scientific Name** | *Draco nimbus* |
| **Family & Stage** | Zephyr Lungidae — Stage II (Apex Sky-Serpent) |
| **Resonance Affinity** | Zephyr / Storm |
| **Role** | High-Speed Long-Range Sky Mount & Alpine Expedition Dragon |
| **Size & Weight Range** | Starts at `~4.6–7.1` blocks (`0.95×–1.48×`, `230–615 kg`) and **grows with age up to `~24.8` blocks** (`3.80×`, `4,900 kg`) · **Indeterminate Elder Morphology:** grows `4 → 9` tail segments, `4 → 10` legs & imperial antler crowns |
| **Vitality** | `65` HP · Fall Damage Multiplier `0.0` (immune to fall damage) |
| **Procedural Rig** | `AetherRigProfile.Aurelung()` — 5-link serpentine undulating tail chain (`TailSeg1..4` + `TailPlume`), dual golden whisker spring chains, turn-anticipating dragon head gaze, inward sky-banking up to `36°`, `AirbrakeFlare` |
| **Spawn Climate** | `-25°C` to `34°C` · Rain `0.05–1.0` |
| **Natural Density** | Worldgen `0.028` tries/chunk · Solitary (`groupSize 1`) · Runtime max `3` (chance `0.0025`) |
| **Activity Peak** | All-Day & Twilight (rides high ridge thermals `~6.5+` blocks above peaks) |
| **Diet** | High-altitude cloud moisture, mountain game, and [Cloudspire Reed](../flora/cloudspire-reed.md) jade plumes |
| **Taming Requirement** | Hand-feed favorite diet (`clearquartz`, `meat`, `fish`, `fruit`) to `80` Trust + **Brass Resonance Prism** (`aetherkin:resonanceprism-brass`), or ascend a bonded [Cloudling](cloudling.md) |
| **Ascension Line** | *(Planned Stage I)* Cloudling → **Aurelung** (Stage II) → *(Planned Stage III)* Tempest Sovereign |
| **Implementation Status** | **Live Prototype** (spawns naturally, swims serenely through skies, rideable with 3D flight + 5-layer `AetherProceduralRig` in VS `1.22`) |

---

## 1. Overview & Field Identification

The **Aurelung** is a wingless, noble Eastern sky-serpent that undulates through the open air like a carp swimming through crystal mountain currents.

- **Silhouette & Coloration:** Sleek **jade-turquoise scalloped scales** over a ridged cream-ivory underbelly, crowned with **branched golden-amber antlers**, flowing **golden whiskers and goatee**, luminous **amber-gold dragon eyes** (`"glow": 220`), and a streaming **bioluminescent pale-aqua dorsal mane and tail plume** (`"glow": 180–230`). Saddled mounts carry a curved leather dragon-saddle flanked by twin glowing aqua quartz vials.
- **Vocalizations & Ambient Tells:** Voices the full 6-mood `zephyr-lungidae` acoustic repertoire — resonant baritone throat-chimes when content (`happy`), crackling storm-snarls when provoked (`angry`), hollow wind-moans when hungry or wounded (`sad`), sweeping harmonic courtship calls (`mating`), ambient ridge calls (`random`), and kin `contact` replies answering nearby [Cloudlings](cloudling.md) and [Sovereign Wyrms](sovereign-wyrm.md) — while leaving a curling ribbon of **pale jade-aqua wind wisps** behind its undulating tail.
- **Lookalikes:** Unmistakable in any biome — unlike winged [Prism Wyverns](prism-wyvern.md) or broad [Galewing Mantas](galewing-manta.md), the Aurelung has no wings at all, relying on graceful serpentine wave-motion through barometric currents.

---

## 2. Lore, Atmospheric Flight Physics & Ecological Origins

Unlike heavy winged drakes that rely solely on broad airfoil wings, *Draco nimbus* evolved along freezing alpine passes where dense mountain air, ridge updrafts, and **Latent Temporal Resonance** converge (see [World Lore — Atmospheric Flight Physics](../WORLD_LORE.md#5-atmospheric-flight-physics--why-wingless-dragons-can-fly)). Every Aurelung flies under real gravity ($g = 9.81\text{ m/s}^2$) and **Atlas Core** atmospheric laws through **Archimedes-Assisted Serpentine Aero-Swimming** (`BarometricSerpentine`):

- **Hollow Quartz-Lattice Bones & Segmented Zephyr Swim-Bladders (`aetherkin:lung-airbladder`):** Clear-quartz nutrition produces an ultra-lightweight open-lattice skeleton paired with compartmentalized dorsal **Zephyr Swim-Bladders** filled with symbiotic metabolic hydrogen ($\text{H}_2$). At sea level, these chambers trim **`~89%`** of the dragon's `260 kg` base dry weight via Archimedes buoyancy, leaving it slightly heavier than air (`~11%` apparent weight) so it swims through the sky like an eel through water. As Indeterminate Elders grow longer (`4 → 9` tail segments), extra segmented chambers scale static lift alongside mass.
- ***Chrysopelea* Rib-Flare & Storm-Crest Fin (`aetherkin:lung-stormfin`) Thrust:** Flattening its ribs into a lifting-body cross-section while driving agile lateral S-waves along its spine pushes its dorsal **Storm-Crest Fins** against the air for effortless `~10.2 b/s` wave cruising, tight valley banking, and rider-carrying climb lift. Compressing bladder valves lets an Aurelung dump volume and dive steeply under gravity with brief vapor vents.
- **Cold-Air Advantage, Sky Ceiling & Bladder-Vent Vulnerability:** Dense cold mountain air increases both bladder buoyancy and fin thrust, whereas scorching deserts force noticeably harder S-wave undulation and the top-of-world warm thermal inversion (`y > MapSizeY - 56`) imposes a smooth natural flight ceiling matching **Atlas Core** airships. Carrying heavy-armored riders raises apparent weight and widens dorsal fin flare; in **Fang & Forge** encounters, a `core`/`carapace` break or **Concussive Flash-Charge** vents its swim-bladders (`buoyancyFraction` dropping to `0.35`), dropping the dragon under real gravity until it re-pressurizes.

Old frontier ballads claim Aurelungs only descend from the clouds where [Cloudspire Reeds](../flora/cloudspire-reed.md) sing cleanly in pure mountain wind. Seeing an Aurelung circle a valley after winter thaw is universally taken as a sign of a fertile, storm-spared spring.

---

## 3. Anatomy, Motion & Behavior

Built around a 56-cuboid articulated serpentine skeleton (`Neck`, `Head`, `WhiskerL/R`, `TailSeg1..4`, `TailPlume`), every curve flows organically via `AetherProceduralRig`:

- **Anatomical Adaptations:** Five sequentially hinged tail segments create a continuous traveling S-wave in both `hover` and `fly`; four tucked clawed limbs carry golden ankle tufts; dual trailing whiskers sense crosswinds.
- **Wild Routine:** Cruises high above valleys and peaks (`hoverClearance: 6.5` blocks above ground, `wildGlideSpeed: 0.055`), carving wide solitary circles through open skies.
- **Readable Body Language (Live Procedural Rig):**
  - **Serpentine Turn Cascade:** Turning smoothly leans the body inward up to `36°` while the dragon head leads the turn and all five tail segments + golden whiskers cascade behind on damped springs.
  - **Sky-to-Ground Gaze:** Turns its antlered head to watch approaching riders or ground observers within `16` blocks.
  - **Aerodynamic `AirbrakeFlare`:** Braking hard from `Fly` to `Hover` pitches the forebody upward dramatically as its tail coils and settles.
- **Temperament:** Regally aloof and non-aggressive in the wild; neither flees frantically nor attacks unprovoked.

---

## 4. Habitat & Natural Spawning

Synced directly to `assets/aetherkin/entities/aurelung.json`:

- **Terrain & Cover:** `habitat: "Air"` (`tryOnlySurface: true`), spawning over open air, meadows, snowfields, and mountain wildflowers (`insideBlockCodes`: `game:air`, `game:tallgrass-*`, `game:snowlayer-*`, `game:flower-*`).
- **Climate Window:** Cold-alpine to warm-temperate (`-25°C` to `34°C`, rainfall `0.05–1.0`).
- **Social Structure:** Rare solitary sky wanderers (`TriesPerChunk: 0.028`, `groupSize: 1`, runtime cap `3`), making every wild sighting feel memorable.

---

## 5. Ecology, Diet & Food Web

- **Wild Diet:** Sustains itself primarily on atmospheric barometric currents, high-altitude mist, occasional mountain game, and mature [Cloudspire Reed](../flora/cloudspire-reed.md) plumes.
- **Symbiotic Flora:** Strongly bonded to [Cloudspire Reed](../flora/cloudspire-reed.md) for acoustic beacons, diet, and Storm-Zephyr Prism oil; occasionally grazes floating [Tideglass Kelp](../flora/tideglass-kelp.md) spores along sea cliffs.
- **Ecological Role:** Apex high-altitude disperser of alpine reed seeds and natural barometer of approaching storms.

---

## 6. Taming & Resonance Bonding

> **Live Bonding Requirement:** Wild Aurelungs spawn **untamed** and refuse wild riders — earn Trust with their preferred diet and attune a **Brass Resonance Prism** before mounting (or ascend a bonded [Cloudling](cloudling.md)).

- **Preparation *(Designed)*:** Build a hilltop perch ringed with **Harmonic Wind-Chime Beacons** crafted from [Cloudspire Reed](../flora/cloudspire-reed.md), bring `6` fresh Jade Plume Bundles, and craft a **Gold-Brass Storm Resonance Prism** infused with Storm-Zephyr oil.
- **Approach & Trust Protocol *(Designed)*:**
  1. Ring or erect your Cloudspire Wind-Chime on an open cliff (`Y ≥ 125`) during clear twilight or crisp breeze.
  2. When a passing Aurelung answers the harmony and coils down into an `AirbrakeFlare` hover, stand still with lowered tools and offer Jade Plume Bundles.
  3. Match its gaze calmly — once its aqua mane flares bright and its whiskers settle forward, raise the **Storm Resonance Prism** to bind.
- **What Breaks Trust:** Firing arrows or throwing spears at a circling dragon, taming inside cluttered forest canopies, or attempting attunement during heavy hailstorms.
- **Bond Confirmation:** A resonant chime echoes across the ridge, twin quartz saddle vials kindle bright cyan, and the Aurelung drops to waist-height hover for mounting.

---

## 7. Breeding, Rearing & Ascension

- **Courtship & Pairing *(Designed)*:** Two bonded Aurelungs fed fresh Cloudspire Plumes on an elevated stone perch above `Y = 130` during Spring or Autumn perform a twin ascending cloud-spiral.
- **Nesting & Hatching *(Designed)*:** Lays a single pearlescent **Jade Cloud-Egg** that incubates for `16` in-game days in a Cloudspire-lined open-air nest exposed to wind, hatching a tiny Stage I *Cloudling*.
- **Juvenile Rearing & Ascension *(Planned)*:** Raise a *Cloudling* on reed plumes and frequent open-sky glides; equipping a **Golden Antler-Charm Harness** atop a mountain peak during twilight rain ascends it into an adult **Aurelung**.

---

## 8. Partner Utility, Riding & Combat

- **Live Flight Controls (`EntityBehaviorAetherFlight`):**
  - **Mount:** Right-click the dragon saddle (`Rider` AP).
  - **Steer:** `W / A / S / D` steers smoothly at the fastest cruise speed in the roster (`0.34`, sprint boost `1.45×` = `0.493`).
  - **Altitude:** `Space` ascends swiftly (`0.18`); `Ctrl` descends (`0.16`, while `Shift` dismounts cleanly); zero fall damage (`fallDamageMultiplier: 0.0`).
- **Expedition Utility *(Designed)*:** Premier continental explorer — outpaces [Galewing Mantas](galewing-manta.md) across mountain ranges and stays remarkably nimble in tight valley turns despite its length.
- **Combat Profile:** Durable `65` HP apex mount; proud and resilient enough to shrug off stray arrows while carrying its rider cleanly out of danger.

---

## 9. Rare Morphs, Seasonal Variations & Ethical Forage

- **Coat & Glow Morphs *(Planned)*:**
  - *Imperial Gold Morph* (ultra-rare above alpine peaks): radiant amber-gold scales with warm sunset-ivory mane.
  - *Winter Frostlung* (sub-zero tundra `< -15°C`): glacial silver-blue scales with pale diamond-white wisps.
- **Non-Lethal Forage *(Designed)*:** Periodically sheds a **Shed Jade Scale** or **Antler Velvet** at its nesting perch (prized for high-tier windproof cloaks and Prism inlays).

---

## 10. Field Notes & Cross-References

> *"A Galewing Manta carries your freight like a river barge; an Aurelung carries your spirit like a gust over snow-peaks. Once you have ridden a jade serpent above the cloud deck at sunrise, walking feels like a rumor."* — Chronicles of the Northern Passes

- **Evolution Line:** *(Planned Stage I)* Cloudling → **Stage II Aurelung**
- **Symbiotic Flora:** [Cloudspire Reed](../flora/cloudspire-reed.md) · secondary [Tideglass Kelp](../flora/tideglass-kelp.md)
- **World Context:** [World Lore — The Resonance Awakening](../WORLD_LORE.md)
