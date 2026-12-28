---
id: aetherkin:example_creature
common_name: Example Creature
binomial: Genus species
family: Family Name
stage: Stage I / Stage II / Stage III
affinity: Temporal / Zephyr / Lumen / Pyroclastic / Tidal
habitat_tier: Surface / Canopy / Sky / Coastal / Cavern
tameable: true
rideable: false
status: Planned | Live Prototype
---

# [Common Name] (*Genus species*)

> *One-sentence evocative field epigraph capturing the creature's presence in the wild.*

## Infobox

| Field | Value |
|---|---|
| **Mod ID** | `aetherkin:<code_name>` |
| **Scientific Name** | *Genus species* |
| **Family & Stage** | `<Family>` — Stage `<I / II / III>` |
| **Resonance Affinity** | `<Affinity>` |
| **Role** | `<Starter Companion / Tracking Partner / Flying Mount / Homestead Helper>` |
| **Size & Weight** | Hitbox `<W> × <H>` blocks · `<kg>` kg |
| **Vitality** | `<HP>` HP · Fall Damage Multiplier `<1.0 / 0.0>` |
| **Procedural Rig** | `AetherRigProfile.<Preset>()` — `<key motion traits>` |
| **Spawn Climate** | `<minTemp>°C` to `<maxTemp>°C` · Rain `<minRain>–<maxRain>` |
| **Natural Density** | Worldgen `<TriesPerChunk>` / chunk · Group `<avg ± var>` |
| **Activity Peak** | `<Diurnal / Crepuscular / Nocturnal / All-Day>` |
| **Diet** | `<Primary wild foods & symbiotic flora>` |
| **Taming Requirement** | `<Lure food + Resonance Prism tier/oil>` |
| **Ascension Line** | `<Stage I>` → `<Stage II>` → `<Stage III / Branched>` |
| **Implementation Status** | `<Live Prototype (VS 1.22) / Planned>` |

---

## 1. Overview & Field Identification

Describe how a traveler spots and recognizes this creature from a distance:
- **Silhouette & Coloration:** Distinct proportions, plumage/pelt/scales, and bioluminescent `"glow"` markers visible at twilight or night.
- **Vocalizations & Ambient Tells:** Calls, pitch, and signature particle motes.
- **Lookalikes:** How to distinguish it from vanilla wildlife or its own juvenile/adult stages.

---

## 2. Lore & Ecological Origins

Explain *why* this species evolved in Vintage Story's world:
- Connection to local rock strata, weather, or Latent Temporal Resonance (no "random magic").
- Regional folklore, seraph naturalist observations, and historical uses.

---

## 3. Anatomy, Motion & Behavior

Document both natural history and **observable procedural body language** players can read in-game:
- **Anatomical Adaptations:** Specialized organs, tail/wing structure, mineral growths.
- **Wild Routine:** Wandering, resting, gliding, sheltering, or companion-pack behavior.
- **Body Language & Flow States:** How its `AetherProceduralRig` signals intent (e.g., gaze locking on an approaching player, ear flicks, `PlantStop` recoil, `StandUp` rise, `AirbrakeFlare` wing cup, banking lean, tail sway).
- **Temperament:** Curiously bold, skittish, territorial, or protective of young.

---

## 4. Habitat & Natural Spawning

Give exact, verifiable spawning rules (synced to `assets/aetherkin/entities/<code>.json`):
- **Terrain & Cover:** Surface vs. air clearance, valid `insideBlockCodes`, elevation preferences.
- **Climate Window:** Temperature and rainfall ranges; seasonal shifts.
- **Social Structure:** Solitary, pair-bonded, or accompanied by companion species (`companions`).

---

## 5. Ecology, Diet & Food Web

- **Wild Diet:** What it hunts or forages in nature (matching `creatureDiet` food tags).
- **Symbiotic Flora:** Direct links to plants in `compendium/flora/` it depends on.
- **Ecological Role:** Pollinator, rift calmer, scavenger, predator, or prey.

---

## 6. Taming & Resonance Bonding

Actionable guide for players looking to tame this creature:
- **Preparation:** Required food/lures, Resonance Prism tuning, armor/approach cautions.
- **Approach & Trust Protocol:** Step-by-step behavior (crouching, reading ear/wing cues, offering treats, waiting out startle states).
- **What Breaks Trust:** Mistakes that spook or aggro the creature (sprinting, loud combat, wrong biome/time).
- **Bond Confirmation:** Visual/audio cue when the bond locks in and how to command basic states (Follow / Stay / Sit / Mount).

---

## 7. Breeding, Rearing & Ascension

Actionable guide for breeders and progression-minded players:
- **Courtship & Pairing:** Minimum bond/generation, preferred food trough or hand-feeding, seasonal or biome triggers.
- **Nesting & Gestation / Hatching:** Nest materials (linking flora/blocks), incubation/gestation duration, temperature safety.
- **Juvenile Rearing:** Feeding cadence, socialization (petting/handling), environmental hazards.
- **Ascension Protocol:** Exact requirements to advance Stage I → Stage II (or branched variants): bond threshold, diet, climate/time window, and crafted **Ascension Catalyst**.

---

## 8. Partner Utility, Riding & Combat

- **Exploration & Mobility:** Mount speed, vertical flight/glide handling, controls, passenger/saddlebag capacity, or scouting perks.
- **Homestead & Crafting Utility:** Passive auras, foraging assistance, light/warmth, or resource interaction.
- **Combat Profile:** Health, defensive vs. passive stance, safe escape triggers.

---

## 9. Rare Morphs, Seasonal Variations & Ethical Forage

- **Coat / Glow Morphs:** Rare natural color or luminescence variations and where they appear.
- **Seasonal Adaptation:** Winter coat thickening, glow intensity changes, or migratory behavior.
- **Non-Lethal Forage & Sheds:** Shed crystals, down, shed scales, or oil collected through grooming/nesting rather than slaughter.

---

## 10. Field Notes & Cross-References

> *"Short in-world field-journal quote from a seraph naturalist."*

- **Evolution Line:** Link previous/next stages in `../fauna/`.
- **Symbiotic Flora:** Link required plants in `../flora/`.
- **Related Lore:** Link relevant sections of [WORLD_LORE.md](../WORLD_LORE.md).
