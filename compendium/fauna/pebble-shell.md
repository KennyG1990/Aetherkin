---
id: aetherkin:pebbleshell
common_name: Pebble Shell
binomial: Testudo sylvestris (juv.)
family: Sylvan Testudinidae
stage: Stage I (Baby Mushroom Tortoise)
affinity: Lumen / Sylvan
habitat_tier: Surface
tameable: true
rideable: false
status: Live Prototype
---

# Pebble Shell (*Testudo sylvestris* juv.)

> *A palm-sized mossy cobblestone toddling through woodland ferns, crowned by a single glowing golden toadstool like a walking nightlight.*

## Infobox

| Field | Value |
|---|---|
| **Mod ID** | `aetherkin:pebbleshell` |
| **Scientific Name** | *Testudo sylvestris* (juvenile stage) |
| **Family & Stage** | Sylvan Testudinidae — Stage I (Baby Mushroom Tortoise) |
| **Resonance Affinity** | Lumen / Sylvan |
| **Role** | Cozy Garden Pet, Mini Nightlight & Future Living-Garden Pack Tortoise |
| **Size & Weight Range** | Ranges from `~0.7–1.0` blocks at spawn (`0.85×–1.15×`, `12–26 kg`), maturing up to `~1.1` blocks (`1.25×`, `31 kg`) |
| **Vitality** | `18` HP · Fall Damage Multiplier `1.0` |
| **Procedural Rig** | `AetherRigProfile.PebbleShell()` — steady terrain-slope shell tilt, gentle breathing heave, slow curious gaze tracking, sturdy tail sway, `PlantStop` & `StandUp` bridges |
| **Spawn Climate** | `-12°C` to `34°C` · Rain `0.15–1.0` |
| **Natural Density** | Worldgen `0.042` tries/chunk · Group `1.3 ± 1` · Runtime max `6` · Also accompanies wild [`aetherkin:mossback`](mossback.md) |
| **Activity Peak** | Diurnal & Damp Afternoons (loves mossy woodland shade and vegetable gardens) |
| **Diet** | Wild berries, turnip/carrot slices, and [Canopy Glowmoss](../flora/canopy-glowmoss.md) tufts |
| **Taming Requirement** | *(Planned full-mod loop)* Berries or Vegetables + [Canopy Glowmoss](../flora/canopy-glowmoss.md) + Copper Resonance Prism (`aetherkin:resonanceprism-copper`) *(currently pettable in prototype)* |
| **Ascension Line** | **Pebble Shell** (Stage I) → [Mossback](mossback.md) (Stage II) |
| **Implementation Status** | **Live Prototype** (spawns naturally & accompanies wild Mossbacks in VS `1.22` with `AetherProceduralRig`) |

---

## 1. Overview & Field Identification

The **Pebble Shell** is the unmistakable, single-mushroom Stage I juvenile of the giant [Mossback](mossback.md).

- **Silhouette & Coloration:** Chunky olive-green baby tortoise with twin curved **golden brow-horns**, bright dark eyes (`"glow": 150`), a weathered-bark pebble shell cushioned in lush green moss, and **one proud golden toadstool mushroom** glowing warmly underneath (`"glow": 185–225`).
- **Ambient Tells:** Drifts faint **golden-green spores** up from its solitary toadstool cap.

---

## 2. Lore & Ecological Origins

Hatched from buried humus clutches beneath old-growth trees (see [World Lore](../WORLD_LORE.md)), every baby **Pebble Shell** picks up its first symbiotic mushroom spore and patch of [Canopy Glowmoss](../flora/canopy-glowmoss.md) within days of emerging. As it grows across its first wet seasons, that solitary glowing toadstool spreads into the lush three-mushroom woodland garden of an adult [Mossback](mossback.md).

---

## 3. Anatomy, Motion & Behavior

- **Wild Routine:** Waddles steadily across mossy clearings (`wander` movespeed `0.0052`), avoids deep cold streams (`getoutofwater`), and tucks in for long serene naps (`sit` `5–15s`).
- **Readable Body Language (Live Procedural Rig):** Smoothly levels its mossy dome across slopes (`SampleHalfLength: 0.38`) and turns its horned head gently toward crouching players within `8` blocks.

---

## 4. Habitat & Natural Spawning

Synced to `assets/aetherkin/entities/pebbleshell.json`:
- Surface woodlands (`-12°C` to `34°C`, rain `0.15–1.0`, `TriesPerChunk: 0.042`, runtime cap `6`), and pulled natively by wild [Mossbacks](mossback.md).

---

## 5. Ecology, Diet & Food Web

Gentle forest herbivore grazing fallen berries, root vegetables, and damp [Canopy Glowmoss](../flora/canopy-glowmoss.md).

---

## 6. Taming & Resonance Bonding

- **Prototype Note:** Directly `pettable` (`minGeneration: 0`) in the live build.
- **Full Loop *(Designed)*:** Feed fresh berries or [Canopy Glowmoss](../flora/canopy-glowmoss.md) tufts from the front so it doesn't startle into its shell, then attune a **Copper Resonance Prism** (`aetherkin:resonanceprism-copper`).

---

## 7. Breeding, Rearing & Ascension

- **Breeding:** Cannot breed as Stage I.
- **Stage I → II Ascension *(Designed)*:** Feed `4` servings of vegetables + Glowmoss in damp woodland rain and attune a **Brass Resonance Prism** (`aetherkin:resonanceprism-brass`) to bloom its full three-toadstool garden dome and wicker baskets as a sturdy [Mossback](mossback.md).

---

## 8. Partner Utility, Riding & Combat

Placid (`18 kg`, `18` HP) homestead garden companion whose glowing toadstool brightens dark doorsteps and farmyards.

---

## 9. Rare Morphs, Seasonal Variations & Ethical Forage

- **Planned Morphs:** *Red-Cap Pebble* (spotted crimson woodland mushroom cap).

---

## 10. Field Notes & Cross-References

> *"The single best starter pet for a quiet farmer: feed a Pebble Shell turnip tops, and it'll light up your garden fence every evening."*

- **Evolution Line:** **Stage I Pebble Shell** → Stage II [Mossback](mossback.md)
- **Symbiotic Flora:** [Canopy Glowmoss](../flora/canopy-glowmoss.md)
- **Village Integration:** [Kin & Craft + Society Sim](../SOCIETY_INTEGRATION.md)
