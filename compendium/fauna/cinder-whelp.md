---
id: aetherkin:cinderwhelp
common_name: Cinder Whelp
binomial: Calderadraco basalticus (juvenile)
family: Caldera Draconidae
stage: Stage I (Volcanic Basalt Juvenile)
affinity: Pyroclastic / Kiln
habitat_tier: Surface
tameable: true
rideable: false
status: Live Prototype
---

# Cinder Whelp (*Calderadraco basalticus*, juvenile)

> *Compact obsidian scales crackle with orange spine-vents as this hardy volcanic hatchling scampers across warm basalt ledges hunting charcoal embers and quartz seams.*

## Infobox

| Field | Value |
|---|---|
| **Mod ID** | `aetherkin:cinderwhelp` |
| **Scientific Name** | *Calderadraco basalticus* (Stage I juvenile) |
| **Family & Stage** | Caldera Draconidae — Stage I Juvenile (Volcanic Basalt Hatchling) |
| **Resonance Affinity** | Pyroclastic / Kiln |
| **Role** | Volcanic Basalt Companion & Direct Ascension Juvenile for the [Pyroclast Wyvern](pyroclast-wyvern.md) |
| **Size & Weight Range** | Starts at `~0.73–0.99` blocks (`0.85×–1.15×`, `10.1–23.8 kg`) and matures smoothly up to `~1.07` blocks (`1.24×`, `29.5 kg`) prior to Ascension |
| **Vitality** | `17` HP · Agile volcanic ridge wildlife |
| **Atlas Core Physics** | Class III `Terrestrial` (`16 kg` dry base mass, `scale^2.85`) — true deck weight aboard Atlas Core watercraft & airships |
| **Microclimate Forcing** | Localized warm ember **`heatwave`** (`10.0` block base radius, `+7.5°C` warmth, `2.0 b/s` ash drift, `+0.5 b/s` rising thermal, `0.0` rain, `0.25` ash haze) via `AetherWeatherManager` |
| **Procedural Rig** | `AetherRigProfile.CinderWhelp()` — terrain-slope alignment, spine turn bending, breathing cycle, 2-link tail spring & gaze tracking (`10` blocks) |
| **Spawn Climate** | `4°C` to `42°C` · Rain `0.0–0.65` (Basalt Scree, Warm Ridges, Arid Plateaus & Caldera Cliffs) |
| **Natural Density** | Worldgen `0.032` tries/chunk · `groupSize 1.2 ± 1` · Runtime max `4` (chance `0.003`) · Also spawns as companion to wild [Pyroclast Wyverns](pyroclast-wyvern.md) |
| **Activity Peak** | All-Day (basks on sun-warmed basalt columns by day and glows like banked coals at night) |
| **Diet** | Charcoal, coal, raw meat & clear quartz (`charcoal`, `coal`, `meat`, `redmeat`, `clearquartz`) |
| **Taming Requirement** | Hand-feed to `40` Trust + **Copper Resonance Prism** (`aetherkin:resonanceprism-copper`) |
| **Ascension Line** | **Cinder Whelp** (Stage I) → [Pyroclast Wyvern](pyroclast-wyvern.md) (Stage II / Indeterminate Elder) via **Tideglass Sky-Harness** (`aetherkin:skyharness`) |
| **Implementation Status** | **Live Prototype** (spawns naturally & verified in VS `1.22.8` with live bonding, Ascension, 6-mood vocalizations, ember microclimate & Fang & Forge drops) |

---

## 1. Overview & Field Identification

The **Cinder Whelp** is the tough, ember-vented Stage I hatchling of the **Caldera Draconidae** lineage — sporting stubby folded volcanic wing-buds that hint at the colossal wingspan it will develop upon Ascension.

- **Silhouette & Coloration:** Dark charcoal-obsidian dorsal armor over warm ash-grey belly scutes, paired **stubby folded basalt wing-buds**, glowing molten-orange spine vents (`"glow": 190–210`), fierce amber eyes (`"glow": 235`), and a ridged dark-slate tail tipped with glowing ember plates (`"glow": 220`).
- **Vocalizations & Ambient Tells:** Gravelly, higher-pitched `caldera-draconidae` chirps and ember-rattles (`basePitch: 0.74` + `+0.44` juvenile offset, range `36` blocks) answered by deep resonant bellows from nearby adult [Pyroclast Wyverns](pyroclast-wyvern.md); trails drifting orange ember sparks.
- **Lookalikes:** Distinguished from the wingless furnace-dwelling [Cinder Newt](cinder-newt.md) by its angular obsidian wing-buds, darker basalt plating, and wider ridge-climbing stance.

---

## 2. Lore & Ecological Origins

Hatched inside sun-baked volcanic vents and basalt scree fields beside patches of [Cinderwort](../flora/cinderwort.md), young **Cinder Whelps** swallow raw charcoal and quartz fragments to coat their gizzard chambers in heat-retaining slag. This mineral digestion feeds their dorsal thermal vents — creating a warm `+7.5°C` ember microclimate that protects the brood through freezing highland nights until their wing-buds harden enough to ride rising caldera thermals.

---

## 3. Anatomy, Motion & Behavior

Built on a 22-cuboid native volcanic hatchling rig with 6 animations (`idle`, `walk`, `run`, `sit`, `hurt`, `die`) and `AetherRigProfile.CinderWhelp()`:

- **Cautious Ridge Runner (`fleeentity`):** Wild hatchlings (`maxGeneration: 1`) scramble swiftly away from players and predators (`movespeed: 0.032`); once bonded (`generation >= 2`), they follow loyally and keep watch around campfires and bloomeries.
- **Thermal Microclimate (`AetherWeatherManager`):** Radiates a cozy `10.0`-block warm thermal pocket (`+7.5°C`, `+0.5 b/s` updraft, `0.25` light ash drift).
- **Procedural Body Language:** Aligns cleanly to steep basalt scree slopes, swings its 2-link tail on sharp turns, and tracks approaching travelers within `10` blocks.

---

## 4. Habitat & Natural Spawning

Synced directly to `assets/aetherkin/entities/cinderwhelp.json`:

- **Terrain & Cover:** Warm dry highlands, basalt cliffs, and sun-baked rocky plateaus (`tryOnlySurface: true`, `insideBlockCodes`: `game:air`, `game:tallgrass-*`, `game:flower-*`).
- **Climate Window:** Cool-temperate to hot arid zones (`4°C` to `42°C`, rainfall `0.0–0.65`).
- **Social Structure:** Small rocky broods (`TriesPerChunk: 0.032`, `groupSize: 1.2 ± 1`, runtime cap `4`) plus companion spawns beneath wild [Pyroclast Wyverns](pyroclast-wyvern.md).

---

## 5. Ecology, Diet & Food Web

- **Wild Diet:** Lithovorous carnivore (`charcoal`, `coal`, `meat`, `redmeat`, `clearquartz`), crunching charcoal lumps and hunting lizards/rodents along scree slopes.
- **Symbiotic Flora:** Shares volcanic basalt scree with [Cinderwort](../flora/cinderwort.md).
- **Ecological Role:** Scavenging basalt ridge omnivore that matures into an apex volcanic sky predator.

---

## 6. Taming & Resonance Bonding

- **Preparation:** Pack `2–3` lumps of charcoal, coal, raw meat, or clear quartz plus a crafted **Copper Resonance Prism** (`aetherkin:resonanceprism-copper`).
- **Approach & Trust Protocol:**
  1. Approach steadily with charcoal or raw meat in hand.
  2. Hand-feed (`+22` Trust per feeding) until Trust reaches `40/100`.
  3. Attune with your **Copper Resonance Prism** to seal the bond (`generation = 2`).
- **Bond Confirmation:** Bright amber sparkles flash with a happy trill; `Sneak + Right-Click` toggles Follow/Stay or collects daily shed basalt scales.

---

## 7. Breeding, Rearing & Ascension

- **Stage I → Stage II Ascension:** Offer a crafted **Tideglass Sky-Harness** (`aetherkin:skyharness`, consumed on use) to a bonded Cinder Whelp to trigger live Ascension into a fully bonded, rideable [Pyroclast Wyvern](pyroclast-wyvern.md) (`100` Trust, `generation >= 2`)!
- **Pre-Ascension Growth:** Regular feedings grow a Cinder Whelp smoothly up to `1.24×` (`~1.07` blocks).

---

## 8. Partner Utility, Riding & Combat

- **Forge-Side Companion:** Too small to ride, but warms nearby cold camps slightly via its natural ember microclimate and sheds `2` **Pyroclast Basalt-Scales** daily (`pyro_shed`) when fed and groomed.
- **Combat & Materials (Fang & Forge):** `17` HP non-aggressive juvenile (`1` carve pull). Under Fang & Forge, yields *Pyroclast Basalt-Scale* (`1–2`, `100%`) and *Obsidian Flail-Spike* (`1`, `45%`) — both used directly in **Pyroclast Basaltplate** armor and the **Pyroclast Caldera-Maul** (strictly physical hunter gear, zero player magic).

---

## 9. Rare Morphs, Seasonal Variations & Ethical Forage

- **Coat & Glow Morphs *(Planned)*:**
  - *Pumice-Ash Morph*: pale volcanic-grey hide with deep crimson spine vents.
  - *Sulfur-Vent Morph*: jet-black obsidian scales veined with bright yellow-amber fissures.
- **Non-Lethal Forage:** Bonded Cinder Whelps shed `2` heat-tempered **Pyroclast Basalt-Scales** per day (`pyro_shed`).

---

## 10. Field Notes & Cross-References

> *"Leave a cooling charcoal pit uncovered near basalt cliffs and you'll wake to two Cinder Whelps curled inside the warm ash like iron kittens."* — Caldera Prospector's Journal

- **Evolution Line:** **Stage I Cinder Whelp** → [Stage II / Elder Pyroclast Wyvern](pyroclast-wyvern.md)
- **Symbiotic Flora:** [Cinderwort](../flora/cinderwort.md)
- **World Context:** [World Lore — Resonant Microclimates](../WORLD_LORE.md) · [Weather Influence API](../../docs/specs/WEATHER_INFLUENCE_API.md)
