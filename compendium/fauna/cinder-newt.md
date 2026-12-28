---
id: aetherkin:cindernewt
common_name: Cinder Newt
binomial: Salamandra fornax (juv.)
family: Pyroclastic Draconidae
stage: Stage I (Fiery-Tailed Salamander)
affinity: Pyroclastic / Kiln
habitat_tier: Surface
tameable: true
rideable: false
status: Live Prototype
---

# Cinder Newt (*Salamandra fornax* juv.)

> *A cheerful russet-orange salamander waddling across warm gravel, carrying a bright hearth-flame bobbing atop its curled tail.*

## Infobox

| Field | Value |
|---|---|
| **Mod ID** | `aetherkin:cindernewt` |
| **Scientific Name** | *Salamandra fornax* (juvenile stage) |
| **Family & Stage** | Pyroclastic Draconidae — Stage I (Fiery-Tailed Salamander) |
| **Resonance Affinity** | Pyroclastic / Kiln |
| **Role** | Hearth Companion, Pocket Warmth Buddy & Future Forge Drake |
| **Size & Weight Range** | Ranges from `~0.7–1.0` blocks at spawn (`0.85×–1.15×`, `6–13 kg`), maturing up to `~1.1` blocks (`1.24×`, `15 kg`) |
| **Vitality** | `15` HP · Fall Damage Multiplier `1.0` |
| **Procedural Rig** | `AetherRigProfile.CinderNewt()` — bouncy spine turn curve, 2-link flame-tail spring, terrain-slope alignment, curious gaze tracking, `PlantStop` & `StandUp` bridges |
| **Spawn Climate** | `-5°C` to `48°C` · Rain `0.0–0.85` |
| **Natural Density** | Worldgen `0.038` tries/chunk · Group `1.2 ± 1` · Runtime max `5` · Also accompanies wild [`aetherkin:kilndrake`](kiln-drake.md) |
| **Activity Peak** | Diurnal & Twilight (loves dry sunlit stone and campfires) |
| **Diet** | Cooked meat scraps, warm charcoal crumbs, and [Cinderwort](../flora/cinderwort.md) buds |
| **Taming Requirement** | *(Planned full-mod loop)* Seared Meat + [Cinderwort](../flora/cinderwort.md) + Copper Resonance Prism (`aetherkin:resonanceprism-copper`) *(currently pettable in prototype)* |
| **Ascension Line** | **Cinder Newt** (Stage I) → [Kiln Drake](kiln-drake.md) (Stage II) |
| **Implementation Status** | **Live Prototype** (spawns naturally & accompanies wild Kiln Drakes in VS `1.22` with `AetherProceduralRig`) |

---

## 1. Overview & Field Identification

The **Cinder Newt** is the bright, friendly Stage I juvenile of the heavy armored [Kiln Drake](kiln-drake.md).

- **Silhouette & Coloration:** Warm russet-orange spotted lizard scales over a pale cream belly, chunky dark basalt dorsal nubs, wide expressive glowing amber eyes (`"glow": 215`), and an unmistakable upturned tail crowned by a **bright flickering orange ember-flame** (`"glow": 240`).
- **Ambient Tells:** Emits lively rising **golden-orange sparks** from its tail tip wherever it scurries.

---

## 2. Lore & Ecological Origins

Before developing heavy charcoal armor and molten chest plates, every [Kiln Drake](kiln-drake.md) hatches beside warm volcanic gravel or a seraph's hearth as a curious **Cinder Newt** (see [World Lore](../WORLD_LORE.md)). Its soft russet hide sheds excess Pyroclastic Resonance harmlessly through its tail flame — keeping the little newt warm on cool mountain nights and guiding lost siblings back to the burrow.

---

## 3. Anatomy, Motion & Behavior

- **Wild Routine:** Scurries briskly across dry hills (`wander` movespeed `0.007`), scrambles rapidly out of puddles (`getoutofwater`, priority `1.8`), and sits frequently to warm itself (`sit` `4–12s`).
- **Readable Body Language (Live Procedural Rig):** Lively `0.62 Hz` breathing pulse, bouncy `0.30` spine turn curve, and a cascading 2-link tail spring that whips its little flame playfully behind every hop.

---

## 4. Habitat & Natural Spawning

Synced to `assets/aetherkin/entities/cindernewt.json`:
- Surface-only (`-5°C` to `48°C`, rain `0.0–0.85`, `TriesPerChunk: 0.038`, runtime cap `5`), and pulled natively as a companion by wild [Kiln Drakes](kiln-drake.md).

---

## 5. Ecology, Diet & Food Web

Eats insects, seared meat morsels, and tender [Cinderwort](../flora/cinderwort.md) shoots; avoids rainstorms and deep water.

---

## 6. Taming & Resonance Bonding

- **Prototype Note:** Directly `pettable` (`minGeneration: 0`) in the live build.
- **Full Loop *(Designed)*:** Feed warm cooked meat or [Cinderwort](../flora/cinderwort.md) buds beside a dry campfire and attune a **Copper Resonance Prism** (`aetherkin:resonanceprism-copper`).

---

## 7. Breeding, Rearing & Ascension

- **Breeding:** Cannot breed as Stage I.
- **Stage I → II Ascension *(Designed)*:** Keep sheltered near hearth warmth, feed `4` [Cinderwort](../flora/cinderwort.md) Ember-Spiced Jerky servings, and attune with a **Brass Resonance Prism** (`aetherkin:resonanceprism-brass`) beside a lit bloomery or forge to harden its obsidian plates into an adult [Kiln Drake](kiln-drake.md).

---

## 8. Partner Utility, Riding & Combat

Tiny (`9 kg`, `15` HP) hearth companion whose glowing tail acts as a cheerful mobile torch and wards off mild nighttime chill around campfires.

---

## 9. Rare Morphs, Seasonal Variations & Ethical Forage

- **Planned Morphs:** *Blue-Flame Newt* (rare near iron-rich caves: charcoal spots with white-blue tail tip).

---

## 10. Field Notes & Cross-References

> *"Leave the forge door cracked in October and a Cinder Newt will curl right beside your bellows before midnight."*

- **Evolution Line:** **Stage I Cinder Newt** → Stage II [Kiln Drake](kiln-drake.md)
- **Symbiotic Flora:** [Cinderwort](../flora/cinderwort.md)
- **Village Integration:** [Kin & Craft + Society Sim](../SOCIETY_INTEGRATION.md)
