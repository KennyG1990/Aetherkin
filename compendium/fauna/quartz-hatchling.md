---
id: aetherkin:quartzhatchling
common_name: Quartz Hatchling
binomial: Draco crystallinus (juv.)
family: Quartz Draconidae
stage: Stage I (Wingless Crystal Lizard)
affinity: Temporal / Quartz
habitat_tier: Surface
tameable: true
rideable: false
status: Live Prototype
---

# Quartz Hatchling (*Draco crystallinus* juv.)

> *A stout little charcoal lizard studded with tiny glowing amethyst spikes, peering out from rocky tall grass with wide violet eyes.*

## Infobox

| Field | Value |
|---|---|
| **Mod ID** | `aetherkin:quartzhatchling` |
| **Scientific Name** | *Draco crystallinus* (juvenile stage) |
| **Family & Stage** | Quartz Draconidae — Stage I (Wingless Crystal Lizard) |
| **Resonance Affinity** | Temporal / Quartz |
| **Role** | Ground Companion & Future Crystalline Sky-Mount |
| **Size & Weight Range** | Ranges from `~0.8–1.0` blocks at spawn (`0.86×–1.16×`, `8–16 kg`), maturing up to `~1.1` blocks (`1.24×`, `19 kg`) |
| **Vitality** | `16` HP · Fall Damage Multiplier `1.0` |
| **Procedural Rig** | `AetherRigProfile.QuartzHatchling()` — lively spine turn curve, 2-link crystal-bud tail spring, terrain-slope alignment, curious gaze tracking, `PlantStop` & `StandUp` bridges |
| **Spawn Climate** | `-22°C` to `34°C` · Rain `0.0–1.0` |
| **Natural Density** | Worldgen `0.036` tries/chunk · Group `1.2 ± 1` · Runtime max `5` · Also accompanies wild [`aetherkin:prismwyvern`](prism-wyvern.md) |
| **Activity Peak** | Diurnal & Twilight (scurries across rocky hills and quartz meadows) |
| **Diet** | Small meat scraps, clear quartz grit, and [Aetherbloom](../flora/aetherbloom.md) petals |
| **Taming Requirement** | *(Planned full-mod loop)* Clear Quartz Bit + [Aetherbloom](../flora/aetherbloom.md) Petals + Copper Resonance Prism (`aetherkin:resonanceprism-copper`) *(currently pettable in prototype)* |
| **Ascension Line** | **Quartz Hatchling** (Stage I) → [Prism Wyvern](prism-wyvern.md) (Stage II) |
| **Implementation Status** | **Live Prototype** (spawns naturally & accompanies wild Prism Wyverns in VS `1.22` with `AetherProceduralRig`) |

---

## 1. Overview & Field Identification

The **Quartz Hatchling** is the wingless, earthbound Stage I form of the [Prism Wyvern](prism-wyvern.md) — compact, sturdy, and unmistakably gem-studded.

- **Silhouette & Coloration:** Dark slate-gray baby dragon scales, pale lavender underbelly, large luminous **violet-amethyst eyes** (`"glow": 230`), small faceted amethyst spikes sprouting along its head and spine (`"glow": 215–220`), and a glowing prism bud at the tip of its tail (`"glow": 225`).
- **Ambient Tells:** Sheds delicate upward **violet crystal sparkles** as it trots across grass and gravel.

---

## 2. Lore & Ecological Origins

Before a [Prism Wyvern](prism-wyvern.md) ever spreads crystal wing-blades across the sky, it begins life as a nimble rock-scrambling **Quartz Hatchling** (see [World Lore](../WORLD_LORE.md)). Emerging from geode eggs without wings, hatchlings forage clear-quartz pebbles and twilight [Aetherbloom](../flora/aetherbloom.md) petals to slowly grow the mineral lattice that will eventually unfurl into flight prisms.

---

## 3. Anatomy, Motion & Behavior

- **Wild Routine:** Trots eagerly across hillsides (`wander` movespeed `0.007`), avoids deep cold water (`getoutofwater`), and curls comfortably on sunlit rocks (`sit` `4–12s`).
- **Readable Body Language (Live Procedural Rig):** High `SpineTurnGain` (`0.28`) whips its crystal-tipped tail naturally around corners; tilts its wide violet eyes smoothly toward crouching players within `9` blocks.

---

## 4. Habitat & Natural Spawning

Synced to `assets/aetherkin/entities/quartzhatchling.json`:
- Surface-only (`-22°C` to `34°C`, rain `0.0–1.0`, `TriesPerChunk: 0.036`, runtime cap `5`), and spawns natively alongside wild [Prism Wyverns](prism-wyvern.md).

---

## 5. Ecology, Diet & Food Web

Nibbles meat scraps, crushed quartz grit, and twilight [Aetherbloom](../flora/aetherbloom.md) petals; relies on its slate-stone camouflage and watchful adult wyverns for protection.

---

## 6. Taming & Resonance Bonding

- **Prototype Note:** Directly `pettable` (`minGeneration: 0`) in the live build.
- **Full Loop *(Designed)*:** Offer clear quartz bits glazed with [Aetherbloom](../flora/aetherbloom.md) nectar, pet gently once it sits, and harmonize a **Copper Resonance Prism** (`aetherkin:resonanceprism-copper`).

---

## 7. Breeding, Rearing & Ascension

- **Breeding:** Cannot breed as Stage I.
- **Stage I → II Ascension *(Designed)*:** Feed glazed quartz + meat across `4` twilight cycles and apply a **Brass Resonance Prism** (`aetherkin:resonanceprism-brass`) + **Tideglass Sky-Harness** (`aetherkin:skyharness`) on an open rocky peak at dusk to sprout its full crystal wings as a rideable [Prism Wyvern](prism-wyvern.md).

---

## 8. Partner Utility, Riding & Combat

Non-rideable (`11 kg`, `16` HP) early prospecting buddy — its dorsal crystals hum softly near surface quartz stones and shallow ore seams.

---

## 9. Rare Morphs, Seasonal Variations & Ethical Forage

- **Planned Morphs:** *Rose-Quartz Hatchling* (pink crystal spikes) and *Smoky-Slate Hatchling* (amber-tinted dorsal buds).

---

## 10. Field Notes & Cross-References

> *"Keep your quartz bits tucked inside a closed pouch around a Quartz Hatchling — they treat raw crystals like candy."*

- **Evolution Line:** **Stage I Quartz Hatchling** → Stage II [Prism Wyvern](prism-wyvern.md)
- **Symbiotic Flora:** [Aetherbloom](../flora/aetherbloom.md)
- **Village Integration:** [Kin & Craft + Society Sim](../SOCIETY_INTEGRATION.md)
