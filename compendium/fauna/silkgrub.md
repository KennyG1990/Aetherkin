---
id: aetherkin:silkgrub
common_name: Silkgrub
binomial: Phalaena lucerna (juv.)
family: Sylvan Saturniidae
stage: Stage I (Bioluminescent Canopy Caterpillar)
affinity: Lumen / Sylvan
habitat_tier: Surface
tameable: true
rideable: false
status: Live Prototype
---

# Silkgrub (*Phalaena lucerna* juv.)

> *A plump ribbon of glowing seafoam-aqua segments inching across mossy ferns, golden antenna tufts bobbing toward the nearest blossom.*

## Infobox

| Field | Value |
|---|---|
| **Mod ID** | `aetherkin:silkgrub` |
| **Scientific Name** | *Phalaena lucerna* (larval stage) |
| **Family & Stage** | Sylvan Saturniidae — Stage I (Canopy Caterpillar) |
| **Resonance Affinity** | Lumen / Sylvan |
| **Role** | Gentle Orchard Pet, Luminous Silk Producer & Future Canopy Glider |
| **Size & Weight Range** | Ranges from `~0.8–1.0` blocks at spawn (`0.85×–1.15×`, `3–7 kg`), maturing up to `~1.1` blocks (`1.22×`, `8 kg`) |
| **Vitality** | `9` HP · Fall Damage Multiplier `1.0` |
| **Procedural Rig** | `AetherRigProfile.Silkgrub()` — undulating 3-segment crawler body chain (`Tail1/2/3`), bobbing golden antenna springs, terrain-slope pitch, curious head gaze |
| **Spawn Climate** | `-10°C` to `34°C` · Rain `0.15–1.0` |
| **Natural Density** | Worldgen `0.042` tries/chunk · Group `1.5 ± 1` · Runtime max `6` · Also accompanies wild [`aetherkin:lumenmoth`](lumenmoth.md) |
| **Activity Peak** | Diurnal & Twilight (inching through woodland brush and flower glades) |
| **Diet** | Tree leaves, sweet flowers, and [Canopy Glowmoss](../flora/canopy-glowmoss.md) tufts |
| **Taming Requirement** | *(Planned full-mod loop)* [Canopy Glowmoss](../flora/canopy-glowmoss.md) + Copper Resonance Prism (`aetherkin:resonanceprism-copper`) *(currently pettable in prototype)* |
| **Ascension Line** | **Silkgrub** (Stage I) → [Lumenmoth](lumenmoth.md) (Stage II) |
| **Implementation Status** | **Live Prototype** (spawns naturally & accompanies wild Lumenmoths in VS `1.22` with `AetherProceduralRig`) |

---

## 1. Overview & Field Identification

The **Silkgrub** is the charming, glowing larval stage of the giant [Lumenmoth](lumenmoth.md).

- **Silhouette & Coloration:** Plump 4-segment velvety **seafoam-aqua and cream** caterpillar dotted with softly **glowing pale-gold dorsal nodes** (`"glow": 215`), glossy dark insect eyes (`"glow": 160`), and tiny golden feathery antenna tufts.
- **Ambient Tells:** Trails delicate drifting **lime-gold luminous spores** through tall grass.

---

## 2. Lore & Ecological Origins

Emerging from golden canopy cocoons spun by adult [Lumenmoths](lumenmoth.md), wild Silkgrubs graze damp [Canopy Glowmoss](../flora/canopy-glowmoss.md) and sweet forest foliage to build the luminous silk reserves needed for metamorphosis (see [World Lore](../WORLD_LORE.md)).

---

## 3. Anatomy, Motion & Behavior

- **Wild Routine:** Inches patiently along mossy glades (`wander` movespeed `0.0048`) and curls neatly into a glowing crescent when resting (`sit` `5–14s`).
- **Readable Body Language (Live Procedural Rig):** All three trailing body segments ripple smoothly on cascading springs while both golden antennae twitch curiously toward approaching travelers within `7` blocks.

---

## 4. Habitat & Natural Spawning

Synced to `assets/aetherkin/entities/silkgrub.json`:
- Surface woodlands & canopies (`-10°C` to `34°C`, rain `0.15–1.0`, `TriesPerChunk: 0.042`, runtime cap `6`), and pulled natively by wild [Lumenmoths](lumenmoth.md).

---

## 5. Ecology, Diet & Food Web

Pure woodland herbivore nourished by leaves, blossoms, and [Canopy Glowmoss](../flora/canopy-glowmoss.md).

---

## 6. Taming & Resonance Bonding

- **Prototype Note:** Directly `pettable` (`minGeneration: 0`) in the live build.
- **Full Loop *(Designed)*:** Hand-offer `2` [Canopy Glowmoss](../flora/canopy-glowmoss.md) tufts and attune a **Copper Resonance Prism** (`aetherkin:resonanceprism-copper`).

---

## 7. Breeding, Rearing & Ascension

- **Breeding:** Larval stage cannot breed.
- **Stage I → II Ascension *(Designed)*:** Feed `4` Glowmoss tufts in a sheltered forest glade and apply a **Tideglass Sky-Harness** (`aetherkin:skyharness`) at damp twilight to trigger metamorphosis into a full rideable four-winged [Lumenmoth](lumenmoth.md).

---

## 8. Partner Utility, Riding & Combat

Tiny (`5 kg`, `9` HP) non-combat homestead pet that sheds stray threads of soft luminous silk near orchard gardens.

---

## 9. Rare Morphs, Seasonal Variations & Ethical Forage

- **Planned Morphs:** *Moon-Silk Grub* (pale silvery-blue segments maturing into a Luna-Frost Lumenmoth).

---

## 10. Field Notes & Cross-References

> *"Don't brush a glowing green caterpillar off your oak sapling — feed it Glowmoss and by next autumn it'll fly you over the treetops."*

- **Evolution Line:** **Stage I Silkgrub** → Stage II [Lumenmoth](lumenmoth.md)
- **Symbiotic Flora:** [Canopy Glowmoss](../flora/canopy-glowmoss.md)
- **Village Integration:** [Kin & Craft + Society Sim](../SOCIETY_INTEGRATION.md)
