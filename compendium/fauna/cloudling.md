---
id: aetherkin:cloudling
common_name: Cloudling
binomial: Draco nimbus (juv.)
family: Zephyr Lungidae
stage: Stage I (Juvenile Sky-Serpent)
affinity: Zephyr / Storm
habitat_tier: Sky
tameable: true
rideable: false
status: Live Prototype
---

# Cloudling (*Draco nimbus* juv.)

> *A palm-length ribbon of bright jade scales bobbing playfully above alpine wildflowers, stubby golden antler-nubs catching the mountain breeze.*

## Infobox

| Field | Value |
|---|---|
| **Mod ID** | `aetherkin:cloudling` |
| **Scientific Name** | *Draco nimbus* (juvenile stage) |
| **Family & Stage** | Zephyr Lungidae — Stage I (Juvenile Sky-Serpent) |
| **Resonance Affinity** | Zephyr / Storm |
| **Role** | Hovering Aerial Companion & Future Apex Sky-Mount |
| **Size & Weight Range** | Ranges from `~1.2–1.7` blocks at spawn (`0.86×–1.18×`, `16–32 kg`), maturing up to `~1.8` blocks (`1.28×`, `38 kg`) |
| **Vitality** | `18` HP · Fall Damage Multiplier `0.0` |
| **Procedural Rig** | `AetherRigProfile.Cloudling()` — lively 3-link serpentine wave tail (`TailSeg1/2/Plume`), curious dragon gaze tracking, playful banking up to `32°`, `AirbrakeFlare` |
| **Spawn Climate** | `-25°C` to `34°C` · Rain `0.05–1.0` |
| **Natural Density** | Worldgen `0.032` tries/chunk · Solitary · Runtime max `4` · Also spawns alongside wild [`aetherkin:aurelung`](aurelung.md) |
| **Activity Peak** | Diurnal & Breezy Afternoons (`~3.4` blocks hover clearance) |
| **Diet** | Sweet mountain berries, insects, and [Cloudspire Reed](../flora/cloudspire-reed.md) plumes |
| **Taming Requirement** | *(Planned full-mod loop)* [Cloudspire Reed](../flora/cloudspire-reed.md) Plumes + Copper Resonance Prism (`aetherkin:resonanceprism-copper`) |
| **Ascension Line** | **Cloudling** (Stage I) → [Aurelung](aurelung.md) (Stage II) |
| **Implementation Status** | **Live Prototype** (spawns naturally & accompanies wild Aurelungs in VS `1.22` with `AetherProceduralRig`) |

---

## 1. Overview & Field Identification

The **Cloudling** is the lively juvenile stage of the majestic [Aurelung](aurelung.md), drifting effortlessly just above tree height with inquisitive amber eyes and a tiny glowing aqua tail plume.

- **Silhouette & Coloration:** Bright jade-turquoise baby scales, soft cream cheeks and belly, tiny unbranched **golden antler nubs**, glowing amber-gold eyes (`"glow": 210`), and glowing pale-aqua back fins ending in a bright tail plume (`"glow": 190–220`).
- **Vocalizations & Ambient Tells:** Leaves gentle drifting **pale jade wind-wisps** as it loops lazily through clearings, and voices bright, high-pitched juvenile `zephyr-lungidae` calls (`+0.42` juvenile pitch offset) across all 6 social moods — playful flute-like `happy` chirps, plaintive `sad` cheeps when hungry, startled `angry` hisses, curious `random` trills, and lively `contact` call-and-response exchanges with nearby parent [Aurelungs](aurelung.md) and [Sovereign Wyrms](sovereign-wyrm.md).
- **Lookalikes:** Half the length and far rounder-faced than an adult [Aurelung](aurelung.md), lacking long whiskers, branched antlers, and a dragon saddle.

---

## 2. Lore, Atmospheric Flight Physics & Ecological Origins

Hatched from pearlescent cloud-eggs atop windy [Cloudspire Reed](../flora/cloudspire-reed.md) nests (see [World Lore — Atmospheric Flight Physics](../WORLD_LORE.md#5-atmospheric-flight-physics--why-wingless-dragons-can-fly)), young Cloudlings stay airborne under real gravity ($g = 9.81\text{ m/s}^2$) through miniature **Archimedes-Assisted Serpentine Aero-Swimming** (`BarometricSerpentine`):

- **Featherlight Quartz Bones & Downy Zephyr Swim-Bladders (`aetherkin:lung-airbladder`):** With a base dry mass of only `14 kg` and an airy quartz-lattice frame, a Cloudling's segmented juvenile **Zephyr Swim-Bladders** (colonized early with hydrogenogenic gut flora) cancel **`~90%`** of its sea-level weight via Archimedes buoyancy — leaving just `~10%` apparent weight.
- **Rib-Flattening & S-Wave Drift-Swimming:** Flattening its supple ribs like a tiny *Chrysopelea* gliding snake and rippling its 3-segment tail & dorsal crest fin (`aetherkin:lung-stormfin`) propels it cleanly at `~4.5–5.0 b/s`, while compressing its bladders lets it drop rapidly toward cover in a venting descent.
- **Alpine Cold-Air Lift & Environmental Limits:** Dense chilly foothill air gives Cloudlings their easiest lift, while the top-of-world warm inversion ceiling (`y > MapSizeY - 56`) caps climb height naturally, and sharp concussive shockwaves (such as a Fang & Forge **Concussive Flash-Charge**) temporarily vent their delicate bladders and drop them to ground level. Because they have not yet grown full wind-sensing whiskers, wild juveniles stay low (`~3.4` blocks above grass) near sheltering valleys or trail behind adult Aurelungs and Sovereign Wyrms until their antlers branch.

---

## 3. Anatomy, Motion & Behavior

- **Anatomical Adaptations:** Three-segment agile undulating tail (`TailSeg1` → `TailSeg2` → `TailPlume`) gives tight hovering control in mountain gusts.
- **Wild Routine:** Drifts nose-first in buoyant low sky-circles (`wildGlideSpeed: 0.045`, `hoverClearance: 3.4` blocks).
- **Readable Body Language (Live Procedural Rig):** Locks curious golden eyes onto players within `12` blocks, banks playfully up to `32°` through curves, and flares nose-up cleanly when slowing to a hover.

---

## 4. Habitat & Natural Spawning

Synced to `assets/aetherkin/entities/cloudling.json`:
- `habitat: "Air"`, `-25°C` to `34°C`, rain `0.05–1.0`, `TriesPerChunk: 0.032`, runtime cap `4`, and pulled as a natural companion by wild [Aurelungs](aurelung.md).

---

## 5. Ecology, Diet & Food Web

Grazes tender [Cloudspire Reed](../flora/cloudspire-reed.md) plumes, highland dew, and occasional alpine insects; relies on adult Aurelungs and windy heights for safety from ground predators.

---

## 6. Taming & Resonance Bonding

- **Preparation *(Designed)*:** Craft a **Copper Resonance Prism** (`aetherkin:resonanceprism-copper`, also crafted by **Kin & Craft** Prism Wright villagers) and carry `3` fresh [Cloudspire Reed](../flora/cloudspire-reed.md) Plumes.
- **Protocol:** Stand calmly on an elevated ridge holding a reed plume aloft; once the Cloudling hovers at eye level and tilts its head curiously, offer the plume and attune your Copper Prism.

---

## 7. Breeding, Rearing & Ascension

- **Breeding:** Stage I juveniles cannot breed until maturing into [Aurelungs](aurelung.md).
- **Stage I → II Ascension *(Designed)*:** Feed `5` Cloudspire Plumes across breezy days, build strong bond mileage, and equip a crafted **Tideglass Sky-Harness** (`aetherkin:skyharness`) atop a high windy overlook during twilight rain to ascend your Cloudling into a full rideable [Aurelung](aurelung.md).

---

## 8. Partner Utility, Riding & Combat

Too small (`22 kg`) to ride yet, but serves as a joyful hovering aerial scout that drifts calmly beside its bonded owner and stays immune to fall damage (`18` HP).

---

## 9. Rare Morphs, Seasonal Variations & Ethical Forage

- **Planned Morphs:** *Sun-Dew Cloudling* (warm golden-jade summer hue) and *Frost-Wisp Cloudling* (pale glacial blue in deep winter snow).

---

## 10. Field Notes & Cross-References

> *"If you want to fly an Aurelung without climbing to the roof of the world, befriend a curious Cloudling in the foothills and grow together."*

- **Evolution Line:** **Stage I Cloudling** → Stage II [Aurelung](aurelung.md)
- **Symbiotic Flora:** [Cloudspire Reed](../flora/cloudspire-reed.md)
- **Village Integration:** [Kin & Craft + Society Sim](../SOCIETY_INTEGRATION.md)
