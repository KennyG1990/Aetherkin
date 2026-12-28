---
id: aetherkin:mireling
common_name: Mireling
binomial: Paludibasiliscus lucernis (juvenile)
family: Fen Basiliscidae
stage: Stage I (Amphibious Peat-Bog Hatchling)
affinity: Lumen / Sylvan
habitat_tier: Wetland
tameable: true
rideable: false
status: Live Prototype
---

# Mireling (*Paludibasiliscus lucernis*, juvenile)

> *Perched on sunken mossy logs with wide amber eyes and a softly glowing willow-green throat lantern, this shy bog hatchling beckons travelers safely through twilight peat fens.*

## Infobox

| Field | Value |
|---|---|
| **Mod ID** | `aetherkin:mireling` |
| **Scientific Name** | *Paludibasiliscus lucernis* (Stage I juvenile) |
| **Family & Stage** | Fen Basiliscidae — Stage I Juvenile (Peat-Bog Basilisk Hatchling) |
| **Resonance Affinity** | Lumen / Sylvan |
| **Role** | Luminous Wetland Companion & Direct Ascension Juvenile for the [Bogstalker](bogstalker.md) |
| **Size & Weight Range** | Starts at `~0.71–0.97` blocks (`0.85×–1.15×`, `8.2–19.4 kg`) and matures smoothly up to `~1.04` blocks (`1.24×`, `24.0 kg`) prior to Ascension |
| **Vitality** | `16` HP · Skittish amphibious marshland wildlife |
| **Atlas Core Physics** | Class III `Terrestrial` (`13 kg` dry base mass, `scale^2.85`) — true deck weight aboard Atlas Core watercraft & airships |
| **Microclimate Forcing** | Localized clinging bog-mist **`squall`** (`10.0` block base radius, `-1.0°C` damp chill, `1.0 b/s` mist drift, `0.0 b/s` updraft, `0.15` drizzle, `0.45` marsh fog, `0.0` lightning) via `AetherWeatherManager` |
| **Procedural Rig** | `AetherRigProfile.Mireling()` — terrain-slope alignment, spine turn bending, breathing cycle, 2-link tail spring, reed-antler head sway & gaze tracking (`10` blocks) |
| **Spawn Climate** | `4°C` to `28°C` · Rain `0.50–1.0` (Peat Bogs, Cattail Fens, Rainy Marshes & Mossy Swamps) |
| **Natural Density** | Worldgen `0.032` tries/chunk · `groupSize 1.2 ± 1` · Runtime max `4` (chance `0.003`) · Also spawns as companion to wild [Bogstalkers](bogstalker.md) |
| **Activity Peak** | Nocturnal (brightest lantern glow and liveliest foraging from dusk through misty dawn) |
| **Diet** | Bog mushrooms, raw fish, meat, berries, cattail roots & vegetables (`mushroom`, `fish`, `meat`, `berry`, `cattail`, `vegetable`) |
| **Taming Requirement** | Hand-feed to `40` Trust + **Copper Resonance Prism** (`aetherkin:resonanceprism-copper`) |
| **Ascension Line** | **Mireling** (Stage I) → [Bogstalker](bogstalker.md) (Stage II / Indeterminate Elder) via **Temporal Brass Collar** (`aetherkin:temporalcollar`) |
| **Implementation Status** | **Live Prototype** (spawns naturally & verified in VS `1.22.8` with live bonding, Ascension, 6-mood vocalizations, marsh-mist microclimate & Fang & Forge drops) |

---

## 1. Overview & Field Identification

The **Mireling** is the endearing, moss-dappled Stage I juvenile of the **Fen Basiliscidae** family — easily spotted at dusk by the warm willow-green glow pulsing beneath its chin as it hops across wet peat hummocks and cattail banks.

- **Silhouette & Coloration:** Lush speckled willow-moss scales over dark peat dorsal plates and olive-pale underbelly, wide glowing golden-amber eyes (`"glow": 235`), tiny forked dark-wood **reed-antler buds**, a luminous **willow-green marsh-lantern throat pouch** (`"glow": 220`), glowing pale-green cheek frills and serrated dorsal ridge fins (`"glow": 175–200`), webbed marsh feet, and a dark peat-banded tail tipped with a glowing lantern bud (`"glow": 205`).
- **Vocalizations & Ambient Tells:** Soft, resonant `fen-basiliscidae` juvenile chirps and croaks (`basePitch: 0.72` + `+0.46` juvenile offset, range `24` blocks) that draw deep protective grunts from adult [Bogstalkers](bogstalker.md); surrounded by drifting pale willow-green mist motes.
- **Lookalikes:** Distinguished from the aquatic coastal [Tide Newt](tide-newt.md) by its mossy green camouflage, dark-bark antler buds, and amber eyes, and from the rounded [Pebble Shell](pebble-shell.md) by its sleek basilisk tail and glowing chin sac.

---

## 2. Lore & Ecological Origins

Peat bogs and waterlogged marshes in Vintage Story preserve centuries of decayed wood, cattails, and [Canopy Glowmoss](../flora/canopy-glowmoss.md). **Mirelings** hatch inside hollow peat hummocks lined with bioluminescent moss spores, absorbing symbiotic marsh-bacteria into their translucent throat pouches. At dusk, their soft willow-green glow lures swamp moths and pond minnows within reach while letting scattered broodmates keep track of one another through thick bog-fog.

Peat-cutters tell stories of Mirelings hopping ahead along firm moss tussocks at twilight — creatures so well attuned to solid turf beneath standing marsh water that following a bonded Mireling rarely leads a traveler into deep sinkholes.

---

## 3. Anatomy, Motion & Behavior

Built on a 24-cuboid amphibious basilisk hatchling model with 6 animations (`idle`, `walk`, `run`, `sit`, `hurt`, `die`) and `AetherRigProfile.Mireling()`:

- **Skittish Wetland Reflex (`fleeentity`):** Wild hatchlings (`maxGeneration: 1`) dart briskly through cattails and shallow bog pools (`movespeed: 0.031`) when startled by players or predators, completely comfortable crossing shallow water without panicked `getoutofwater` loops. Once bonded (`generation >= 2`), they remain calmly beside their caretaker.
- **Clinging Marsh-Mist Pocket (`AetherWeatherManager`):** Generates a localized `10.0`-block marsh-fog pocket (`-1.0°C`, `1.0 b/s` drift, `0.15` drizzle, `0.45` fog density).
- **Procedural Body Language:** Tracks approaching travelers within `10` blocks with eager head tilts, sways its reed-antler buds and 2-link lantern tail organically while scurrying over uneven hummocks, and tucks down into a cosy seated perch when resting.

---

## 4. Habitat & Natural Spawning

Synced directly to `assets/aetherkin/entities/mireling.json`:

- **Terrain & Cover:** Waterlogged peat bogs, cattail fens, and rainy mossy swamps (`tryOnlySurface: true`, `insideBlockCodes`: `game:air`, `game:water-*`, `game:tallgrass-*`, `game:flower-*`, `game:tallplant-coopersreed-*`).
- **Climate Window:** Temperate-to-warm high-rainfall wetlands (`4°C` to `28°C`, rainfall `0.50–1.0`).
- **Social Structure:** Small bog clutches (`TriesPerChunk: 0.032`, `groupSize: 1.2 ± 1`, runtime cap `4`) and companion spawns beside wild [Bogstalkers](bogstalker.md).

---

## 5. Ecology, Diet & Food Web

- **Wild Diet:** Wetland omnivore (`mushroom`, `fish`, `meat`, `berry`, `cattail`, `vegetable`), grazing on bog mushrooms, cattail roots, pond minnows, and marsh berries.
- **Symbiotic Flora:** Closely linked to [Canopy Glowmoss](../flora/canopy-glowmoss.md), whose bioluminescent spores nourish its glowing throat-lantern pouch.
- **Ecological Role:** Marshland insect-and-fish forager and juvenile stage of the heavy Fen Basilisk line.

---

## 6. Taming & Resonance Bonding

- **Preparation:** Bring `2–3` bog mushrooms, raw fish, or cattail roots plus a crafted **Copper Resonance Prism** (`aetherkin:resonanceprism-copper`).
- **Approach & Trust Protocol:**
  1. Approach slowly across peat hummocks at dusk or in light rain with mushrooms or fish in hand.
  2. Hand-feed (`+22` Trust per feeding) until Trust reaches `40/100`.
  3. Attune with your **Copper Resonance Prism** to seal the bond (`generation = 2`).
- **Bond Confirmation:** Warm willow-green sparkles flare with a happy bog-croak; `Sneak + Right-Click` toggles Follow/Stay or harvests daily glowing marsh-lantern sacs.

---

## 7. Breeding, Rearing & Ascension

- **Stage I → Stage II Ascension:** Once bonded to a Mireling, apply a crafted **Temporal Brass Collar** (`aetherkin:temporalcollar`, consumed on use) to trigger live Ascension into a loyal, rideable heavy [Bogstalker](bogstalker.md) mount (`100` Trust, `generation >= 2`)!
- **Pre-Ascension Growth:** Feeding smoothly grows a Mireling up to `1.24×` (`~1.04` blocks) before Ascension.

---

## 8. Partner Utility, Riding & Combat

- **Wetland Lantern Companion:** Not rideable as a hatchling, but provides a friendly twilight companion in dark swamps and shares `2` **Marsh-Lantern Sacs** daily (`mire_shed`) when fed.
- **Combat & Materials (Fang & Forge):** `16` HP non-aggressive juvenile (`1` carve pull). Under Fang & Forge, yields *Bogstalker Bark-Plate* (`1–2`, `100%`) and *Marsh-Lantern Sac* (`1`, `50%`) — both used directly in **Bogveil Scale** armor, the **Mire Cleaver-Falx**, and **Bog-Lantern Trophy Jewels** (strictly physical hunter gear, zero player magic).

---

## 9. Rare Morphs, Seasonal Variations & Ethical Forage

- **Coat & Glow Morphs *(Planned)*:**
  - *Peat-Amber Morph*: rich chestnut-peat bark scales with warm golden-amber lantern throat glow.
  - *Fern-Dew Morph*: bright emerald moss ridges with pale chartreuse dusk bioluminescence.
- **Non-Lethal Forage:** Well-fed bonded Mirelings share `2` luminous **Marsh-Lantern Sacs** per day (`mire_shed`) ethically without hunting.

---

## 10. Field Notes & Cross-References

> *"Never swat at a lantern bobbing ankle-high through the reeds — offer it a bolete cap, and you'll have a loyal Fen Basilisk in the making."* — Peat-Cutter's Folklore

- **Evolution Line:** **Stage I Mireling** → [Stage II / Elder Bogstalker](bogstalker.md)
- **Symbiotic Flora:** [Canopy Glowmoss](../flora/canopy-glowmoss.md)
- **World Context:** [World Lore — Resonant Microclimates](../WORLD_LORE.md) · [Weather Influence API](../../docs/specs/WEATHER_INFLUENCE_API.md)
