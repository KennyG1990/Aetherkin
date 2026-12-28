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
- **Vocalizations & Ambient Tells:** Moves in dignified silence (`idleSoundChance: 0.0`), leaving a curling ribbon of **pale jade-aqua wind wisps** drifting behind its undulating tail.
- **Lookalikes:** Unmistakable in any biome — unlike winged [Prism Wyverns](prism-wyvern.md) or broad [Galewing Mantas](galewing-manta.md), the Aurelung has no wings at all, relying on graceful serpentine wave-motion through barometric currents.

---

## 2. Lore & Ecological Origins

Unlike heavy winged drakes that muscle through air with wingbeats, *Draco nimbus* evolved along freezing alpine passes where high-pressure storm fronts and **Latent Temporal Resonance** converge (see [World Lore](../WORLD_LORE.md)). Hollow golden-keratin antlers act as natural barometric antennae while resonant scales along its spine neutralize gravity (`ApplyGravity => !Alive`), letting the serpent "swim" effortlessly across jet streams.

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
