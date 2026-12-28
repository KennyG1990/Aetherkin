---
id: aetherkin:driftray
common_name: Drift Ray
binomial: Mobula aetheria (juv.)
family: Zephyr Mobulidae
stage: Stage I (Baby Sky-Ray)
affinity: Zephyr / Barometric
habitat_tier: Sky
tameable: true
rideable: false
status: Live Prototype
---

# Drift Ray (*Mobula aetheria* juv.)

> *A round, starry-backed baby sky-ray bobbing waist-high above coastal heather, blinking wide glowing aqua eyes at passing travelers.*

## Infobox

| Field | Value |
|---|---|
| **Mod ID** | `aetherkin:driftray` |
| **Scientific Name** | *Mobula aetheria* (juvenile stage) |
| **Family & Stage** | Zephyr Mobulidae — Stage I (Baby Sky-Ray) |
| **Resonance Affinity** | Zephyr / Barometric |
| **Role** | Gentle Hovering Coastal Companion & Future Cargo Sky-Mount |
| **Size & Weight Range** | Ranges from `~1.0–1.4` blocks at spawn (`0.86×–1.16×`, `12–26 kg`), maturing up to `~1.5` blocks (`1.26×`, `32 kg`) |
| **Vitality** | `14` HP · Fall Damage Multiplier `0.0` |
| **Procedural Rig** | `AetherRigProfile.DriftRay()` — 2-segment glowing wingtips, twin short tail ribbon springs, playful banking up to `28°`, `AirbrakeFlare` |
| **Spawn Climate** | `-20°C` to `38°C` · Rain `0.0–1.0` |
| **Natural Density** | Worldgen `0.038` tries/chunk · Group `1.2 ± 1` · Runtime max `5` · Also accompanies wild [`aetherkin:galewingmanta`](galewing-manta.md) |
| **Activity Peak** | All-Day & Twilight (`~2.4` blocks low hover clearance) |
| **Diet** | Sea-spray spores and tender [Tideglass Kelp](../flora/tideglass-kelp.md) bladders |
| **Taming Requirement** | *(Planned full-mod loop)* [Tideglass Kelp](../flora/tideglass-kelp.md) Fronds + Copper Resonance Prism (`aetherkin:resonanceprism-copper`) |
| **Ascension Line** | **Drift Ray** (Stage I) → [Galewing Manta](galewing-manta.md) (Stage II) |
| **Implementation Status** | **Live Prototype** (spawns naturally & accompanies wild Galewing Mantas in VS `1.22` with `AetherProceduralRig`) |

---

## 1. Overview & Field Identification

The **Drift Ray** is the endearing Stage I juvenile of the soaring [Galewing Manta](galewing-manta.md) — compact, wide-eyed, and buoyant enough to hover effortlessly at head height.

- **Silhouette & Coloration:** Starry twilight-navy dorsal disc over a soft ivory-cream belly, big friendly **glowing aqua eyes** (`"glow": 210`), glowing cyan wingtips (`"glow": 210`), and twin short luminous tail streamers (`"glow": 205`).
- **Ambient Tells:** Leaves delicate twinkling **aqua starlight motes** drifting down beneath its wingtips.

---

## 2. Lore & Ecological Origins

Hatched from translucent buoyant egg-sacs tethered over offshore [Tideglass Kelp](../flora/tideglass-kelp.md) coves (see [World Lore](../WORLD_LORE.md)), baby Drift Rays float lazily along beaches and coastal meadows (`hoverClearance: 2.4` blocks) until their wing chambers expand enough to ride high mountain thermals alongside adult [Galewing Mantas](galewing-manta.md).

---

## 3. Anatomy, Motion & Behavior

- **Wild Routine:** Cruises gently low over plains, hills, and water (`AerodynamicWing`: $S = 7.2\text{ m}^2$, `14 kg`, `v_stall ≈ 3.67 b/s`), obeying real gravity ($g = 9.81\text{ m/s}^2$), air density, and coastal updrafts via `EntityBehaviorAetherFlight`, and calling back to nearby adult [Galewing Mantas](galewing-manta.md) through the `zephyr-mobulidae` 6-mood vocalizer.
- **Readable Body Language (Live Procedural Rig):** Banks cleanly up to `28°` through curves, flexes both wing segments dynamically during climbs/dives, and cups its little wings forward on `AirbrakeFlare`.

---

## 4. Habitat & Natural Spawning

Synced to `assets/aetherkin/entities/driftray.json`:
- `habitat: "Air"`, `-20°C` to `38°C`, rain `0.0–1.0`, valid over land & `game:water-*`, `TriesPerChunk: 0.038`, runtime cap `5`, and pulled natively by wild [Galewing Mantas](galewing-manta.md).

---

## 5. Ecology, Diet & Food Web

Grazes floating kelp spores and tender [Tideglass Kelp](../flora/tideglass-kelp.md) bladders along coastal coves.

---

## 6. Taming & Resonance Bonding

- **Preparation *(Designed)*:** Bring `3` fresh [Tideglass Kelp](../flora/tideglass-kelp.md) fronds and a **Copper Resonance Prism** (`aetherkin:resonanceprism-copper`).
- **Protocol:** Hold a glowing kelp frond calmly along an open shore; once the Drift Ray hovers within arm's reach, feed it and harmonize your Copper Prism.

---

## 7. Breeding, Rearing & Ascension

- **Breeding:** Cannot breed as Stage I.
- **Stage I → II Ascension *(Designed)*:** Feed `5` Tideglass Kelp bundles and fit a crafted **Tideglass Sky-Harness** (`aetherkin:skyharness`, also crafted by **Kin & Craft** Prism Wright villagers) during coastal rain to mature it into a full rideable [Galewing Manta](galewing-manta.md).

---

## 8. Partner Utility, Riding & Combat

Too small (`18 kg`, `14` HP) to ride yet, but serves as a gentle hovering twilight lantern companion around coastal homesteads.

---

## 9. Rare Morphs, Seasonal Variations & Ethical Forage

- **Planned Morphs:** *Pearl-Foam Ray* (pale sky-blue dorsum with white-aqua wingtips).

---

## 10. Field Notes & Cross-References

> *"A Drift Ray will follow a lantern down a beach like a puppy — just mind you don't step in a tide pool while watching it bob."*

- **Evolution Line:** **Stage I Drift Ray** → Stage II [Galewing Manta](galewing-manta.md)
- **Symbiotic Flora:** [Tideglass Kelp](../flora/tideglass-kelp.md)
- **Village Integration:** [Kin & Craft + Society Sim](../SOCIETY_INTEGRATION.md)
