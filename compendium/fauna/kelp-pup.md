---
id: aetherkin:kelppup
common_name: Kelp Pup
binomial: Canis pelagius (juv.)
family: Haline Canidae
stage: Stage I (Amphibious Otter-Pup)
affinity: Tidal / Haline
habitat_tier: Coastal
tameable: true
rideable: false
status: Live Prototype
---

# Kelp Pup (*Canis pelagius* juv.)

> *A fluffy sea-teal otter-pup tumbling through shallow reeds on bright pink webbed paws, yipping happily at every splash.*

## Infobox

| Field | Value |
|---|---|
| **Mod ID** | `aetherkin:kelppup` |
| **Scientific Name** | *Canis pelagius* (juvenile stage) |
| **Family & Stage** | Haline Canidae — Stage I (Amphibious Otter-Pup) |
| **Resonance Affinity** | Tidal / Haline |
| **Role** | Playful Coastal Starter Companion & Future Amphibious Tracker |
| **Size & Weight Range** | Ranges from `~0.7–1.0` blocks at spawn (`0.85×–1.15×`, `5–11 kg`), maturing up to `~1.0` blocks (`1.22×`, `13 kg`) |
| **Vitality** | `12` HP · Fall Damage Multiplier `1.0` |
| **Procedural Rig** | `AetherRigProfile.KelpPup()` — lively spine turn curve, 2-link glowing aqua tail spring, cute coral ear flicks, slope alignment, curious gaze tracking, `PlantStop` & `StandUp` bridges |
| **Spawn Climate** | `-15°C` to `36°C` · Rain `0.10–1.0` |
| **Natural Density** | Worldgen `0.042` tries/chunk · Group `1.5 ± 1` · Runtime max `6` · Also accompanies wild [`aetherkin:tidehound`](tidehound.md) |
| **Activity Peak** | Diurnal & Rainy Shorelines (fearless little swimmer) |
| **Diet** | Fish scraps, berries, and tender [Tideglass Kelp](../flora/tideglass-kelp.md) shoots |
| **Taming Requirement** | *(Planned full-mod loop)* Fish Scraps + Copper Resonance Prism (`aetherkin:resonanceprism-copper`) *(currently pettable in prototype)* |
| **Ascension Line** | **Kelp Pup** (Stage I) → [Tidehound](tidehound.md) (Stage II) |
| **Implementation Status** | **Live Prototype** (spawns naturally & accompanies wild Tidehounds in VS `1.22` with `AetherProceduralRig`) |

---

## 1. Overview & Field Identification

The **Kelp Pup** is the soft, otter-like juvenile stage of the sleek scaled [Tidehound](tidehound.md).

- **Silhouette & Coloration:** Plush sea-teal baby fur over a pale seafoam belly, cute cream muzzle, dark glossy eyes (`"glow": 155`), tiny coral-pink ear nubs and webbed paws, and a playful tail tipped in **glowing aqua** (`"glow": 195`).
- **Vocalizations & Ambient Tells:** Bright playful yip (`pitch 1.38 ± 0.14`) and faint drifting **aqua mist droplets**.

---

## 2. Lore & Ecological Origins

Born in reed-lined riverside burrows before their hard hydrodynamic scales and tall coral crests grow in, **Kelp Pups** stay thickly furred for warmth in icy coastal surf (see [World Lore](../WORLD_LORE.md)). Raised alongside [Tideglass Kelp](../flora/tideglass-kelp.md) beds, their waterproof coat lets them dive fearlessly into ponds and creeks from their first week of life.

---

## 3. Anatomy, Motion & Behavior

- **Wild Routine:** Bounds energetically along shores and shallow streams (`wander` movespeed `0.0085`, never panics in water!), resting in playful sits (`sit` `4–11s`).
- **Readable Body Language (Live Procedural Rig):** Expressive coral ear-nubs flick independently while listening, tail wags on a bouncy 2-link spring, and wide eyes track players within `10` blocks.

---

## 4. Habitat & Natural Spawning

Synced to `assets/aetherkin/entities/kelppup.json`:
- Surface & shallow water (`game:air`, `game:tallgrass-*`, `game:flower-*`, `game:water-*`), `-15°C` to `36°C`, rain `0.10–1.0`, `TriesPerChunk: 0.042`, runtime cap `6`, and pulled natively by wild [Tidehounds](tidehound.md).

---

## 5. Ecology, Diet & Food Web

Nibbles small fish, pond snails, and tender [Tideglass Kelp](../flora/tideglass-kelp.md) fronds.

---

## 6. Taming & Resonance Bonding

- **Prototype Note:** Directly `pettable` (`minGeneration: 0`) in the live build.
- **Full Loop *(Designed)*:** Toss fish scraps along a shoreline, pet gently once it sits, and harmonize a **Copper Resonance Prism** (`aetherkin:resonanceprism-copper`).

---

## 7. Breeding, Rearing & Ascension

- **Breeding:** Cannot breed as Stage I.
- **Stage I → II Ascension *(Designed)*:** Feed `4` Tideglass Kelp & fish treats during wet weather and attune with a **Brass Resonance Prism** (`aetherkin:resonanceprism-brass`) by the water to bloom its full coral crest and scales as an adult [Tidehound](tidehound.md).

---

## 8. Partner Utility, Riding & Combat

Playful (`8 kg`, `12` HP) shoreline companion that follows effortlessly across rivers and alerts fishers to coastal kelp shelves.

---

## 9. Rare Morphs, Seasonal Variations & Ethical Forage

- **Planned Morphs:** *Seafoam Pup* (pale icy-teal coat found along northern snowy coastlines).

---

## 10. Field Notes & Cross-References

> *"Kin & Craft's village children adore Kelp Pups — leave a wooden bucket of water in the yard and you'll find one splashing in it by noon."*

- **Evolution Line:** **Stage I Kelp Pup** → Stage II [Tidehound](tidehound.md)
- **Symbiotic Flora:** [Tideglass Kelp](../flora/tideglass-kelp.md)
- **Village Integration:** [Kin & Craft + Society Sim](../SOCIETY_INTEGRATION.md)
