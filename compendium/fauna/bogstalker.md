---
id: aetherkin:bogstalker
common_name: Bogstalker
binomial: Paludibasiliscus lucernis
family: Fen Basiliscidae
stage: Stage II (Heavy Fen Basilisk & Indeterminate Elder)
affinity: Lumen / Sylvan
habitat_tier: Wetland
tameable: true
rideable: true
status: Live Prototype
---

# Bogstalker (*Paludibasiliscus lucernis*)

> *An ancient mossy-bark colossus rising silently out of dense bog-fog, its branching reed antlers dripping peat water above luminous willow-green marsh-lantern throat sacs.*

## Infobox

| Field | Value |
|---|---|
| **Mod ID** | `aetherkin:bogstalker` |
| **Scientific Name** | *Paludibasiliscus lucernis* |
| **Family & Stage** | Fen Basiliscidae — Stage II / Indeterminate Elder (Heavy Amphibious Fen Basilisk) |
| **Resonance Affinity** | Lumen / Sylvan |
| **Role** | Rideable Heavy Amphibious Marsh Mount, Localized Bog-Mist Maker & Armored Retaliatory Guardian |
| **Size & Weight Range** | Starts at `~2.73–3.92` blocks (`0.94×–1.35×`, `386–1,082 kg`) and **grows with age up to `~8.1` blocks** (`2.80×`, `8,653 kg`) · **Indeterminate Elder Morphology:** grows branched elder reed-antlers, double-tiered glowing marsh-lantern throat sacs, mossy shoulder frills, armored dorsal tail ridges & twin tail-tip lanterns |
| **Vitality** | `76` HP · Fall Damage Multiplier `0.5` |
| **Atlas Core Physics** | Class III `Terrestrial` (`460 kg` dry base mass, `scale^2.85`) — heavy amphibious ground & barge-deck ballast |
| **Microclimate Forcing** | Localized dense bog-mist **`squall`** (`24.0` block base radius up to `76` blocks on Elders/provoked, `-2.5°C` damp marsh chill, `2.2 b/s` drift wind, `+0.1 b/s` updraft, `0.32` clammy drizzle, `0.86` thick marsh fog, `0.0` lightning) via `AetherWeatherManager` |
| **Procedural Rig** | `AetherRigProfile.Bogstalker()` — terrain-slope alignment (`SampleHalfLength: 0.92`), heavy spine turn bending, breathing cycle, 3-link armored tail spring, branching reed-antler head chains & gaze tracking (`14` blocks) |
| **Spawn Climate** | `4°C` to `30°C` · Rain `0.52–1.0` (Peat Bogs, Cattail Marshes, Rainy Wetlands & Old-Growth Fens) |
| **Natural Density** | Worldgen `0.028` tries/chunk · Solitary (`groupSize 1`, companions: `mireling`) · Runtime max `3` (chance `0.0028`) |
| **Activity Peak** | Nocturnal (prowls misty peat hollows and flooded reed beds strongest at dusk and night) |
| **Diet** | Bog mushrooms, raw fish, meat, cattail roots, peat & vegetables (`mushroom`, `meat`, `redmeat`, `fish`, `cattail`, `peat`, `vegetable`) |
| **Taming Requirement** | Hand-feed to `80` Trust + **Brass Resonance Prism** (strictly unrideable while wild!), or ascend a bonded [Mireling](mireling.md) with a **Temporal Brass Collar** |
| **Ascension Line** | [Mireling](mireling.md) (Stage I) → **Bogstalker** (Stage II / Indeterminate Elder up to `2.8×`) |
| **Implementation Status** | **Live Prototype** (spawns naturally & verified in VS `1.22.8` with dense bog-mist forcing, Elder morphology, caustic mire-spit retaliation, rideable amphibious gaits & Fang & Forge pack) |

---

## 1. Overview & Field Identification

At rest among flooded roots, a wild **Bogstalker** can be mistaken for a moss-draped fallen oak — until a bank of thick marsh fog curls around its flanks, golden slit eyes blink open, and its glowing willow-green throat lanterns ignite beneath dark branching reed-antlers.

- **Silhouette & Coloration:** Broad vertical-striated peat-bark armor plates encrusted with speckled living willow-moss over shoulders, dorsal ridges, leg greaves, and tail scutes; gnarled dark-wood branching **reed antlers**; glowing golden reptilian eyes (`"glow": 235`); prominent **bioluminescent willow-green marsh-lantern throat sacs** (`"glow": 230–240`) suspended cleanly below the neck; sturdy leather swamp saddle with brass buckles; wide webbed claws; and a heavy 3-segment moss-crested tail ending in a luminous marsh-lantern tail bud (`"glow": 215`).
- **Vocalizations & Ambient Tells:** Deep, hollow `fen-basiliscidae` 6-mood voice (`basePitch: 0.72`, range `24` blocks) resonating like bull-elk bellows and damp cavern growls across foggy wetlands; drifts luminous willow-green marsh spores into the thick fogbank surrounding it.
- **Lookalikes:** Much longer-tailed, antlered, and visibly bioluminescent at the throat compared to the domed [Mossback](mossback.md) tortoise, and mossy peat-bark rather than crystalline slate ([Quartzback Pangolin](quartzback.md)) or molten basalt ([Kiln Drake](kiln-drake.md)).

---

## 2. Lore & Ecological Origins

Deep inside Vintage Story's oldest waterlogged peat basins, **Fen Basiliscidae** evolved dense, tannin-hardened **Bark-Plates** (`aetherkin:bog-barkplate`) colonized by damp moss and luminous marsh micro-flora. By warming humid bog-water across their vascular **Marsh-Lantern Throat Sacs** (`aetherkin:bog-lanternsac`), mature Bogstalkers exhale an unbroken blanket of cool, clammy **bog-mist** (`0.86` fog density — see [World Lore — Resonant Microclimates](../WORLD_LORE.md)) that masks their silhouette from rival predators and keeps their amphibious hide moist across warm summers.

Wetland hunters who brave the fog to harvest a crowned Bogstalker prize its tannin-cured plates for forging **Bogveil Scale** armor — thick, wax-sealed marsh armor that turns aside drifter claws and damp bog-chill alike.

---

## 3. Anatomy, Motion & Behavior

Built on a 46-cuboid heavy amphibious basilisk rig with 7 animations (`idle`, `walk`, `run`, `sit`, `attack`, `hurt`, `die`), `AetherProceduralRig`, and `AetherElderMorphology`:

- **Heavy Amphibious Locomotion (`gait` + `rideable`):** Traverses deep peat bogs, muddy shores, and water crossings effortlessly (`stepHeight: 1.35`, land `sprint: 0.056`, strong amphibious `swimforth: 0.032`) without frantic `getoutofwater` loops.
- **Dense Bog-Mist Forcing (`AetherWeatherManager`):** Generates a live server-authoritative wetland `squall` fogbank (`24.0` block base radius scaling up to `76` blocks on Elders/provoked, `-2.5°C` damp chill, `2.2 b/s` breeze, `0.32` drizzle, and `0.86` thick fog density).
- **Retaliatory Territorial Defense (`taskai` + `AetherElementalAttacks`):** Peaceful unless provoked (`aggressiveondamage`), at which point wild Bogstalkers charge aggressively (`meleeattack`: `10` damage, Tier `2`, heavy tail-and-jaw `attack` lunge) AND project a **caustic marsh-bile splash** (`6.5` `Poison` damage, `9.5` block range, `0.22` knockback — strictly wild basilisk biology, zero player magic!). Bonded Bogstalkers never retaliate against their bonded partner.
- **Procedural Elder Morphology (`AetherElderMorphology`):**
  - *Tier 1 (`≥ 1.30×`):* Branched elder reed-antlers and double-tiered glowing marsh-lantern throat sacs.
  - *Tier 2 (`≥ 1.70×`):* Paired mossy shoulder frills and shoulder/rump crests (strictly clear of the riding saddle!) plus armored dorsal tail ridges.
  - *Tier 3 (`≥ 2.25×`, up to `2.80×`):* Ancient Fen Patriarch with twin glowing rump lantern buds and double glowing tail-tip lanterns!

---

## 4. Habitat & Natural Spawning

Synced directly to `assets/aetherkin/entities/bogstalker.json`:

- **Terrain & Cover:** Rainy peat bogs, cattail swamps, marshland pools, and wet forest basins (`tryOnlySurface: true`, `insideBlockCodes`: `game:air`, `game:water-*`, `game:tallgrass-*`, `game:flower-*`, `game:tallplant-coopersreed-*`).
- **Climate Window:** Temperate-to-warm high-rainfall marshes (`4°C` to `30°C`, rainfall `0.52–1.0`).
- **Social Structure:** Solitary territorial fen guardians (`TriesPerChunk: 0.028`, `groupSize: 1`, runtime cap `3`) frequently watched over alongside a Stage I [Mireling](mireling.md).

---

## 5. Ecology, Diet & Food Web

- **Wild Diet:** Heavy wetland omnivore (`mushroom`, `meat`, `redmeat`, `fish`, `cattail`, `peat`, `vegetable`), consuming bog mushrooms, cattail rhizomes, swamp fish, and carrion.
- **Symbiotic Flora:** Carries living mats of [Canopy Glowmoss](../flora/canopy-glowmoss.md) across its bark-plated shoulders and dorsal ridge.
- **Ecological Role:** Heavy wetland keystone herbivore-predator that creates damp micro-fog pockets sheltering amphibians and marsh flora.

---

## 6. Taming & Resonance Bonding

Wild Bogstalkers spawn strictly **untamed** (`rideable` runs strictly after `aetherecology`, zero wild `tamed` flag):

- **Preparation:** Pack `4` bog mushrooms, raw fish, meat, or cattail roots plus a crafted **Brass Resonance Prism** (`aetherkin:resonanceprism-brass`).
- **Approach & Trust Protocol:**
  1. Approach calmly with sheathed weapons — striking a wild Bogstalker provokes heavy melee lunges and caustic marsh-bile retaliation!
  2. Hand-feed mushrooms, fish, or cattail roots (`+22` Trust per feeding) until Trust reaches `80/100`.
  3. Attune with your **Brass Resonance Prism** to seal the bond (`tamed = true`, `generation = 2`).
- **Bond Confirmation:** Willow-green lantern motes flare with a deep contented Fen Basilisk rumble; right-click to mount or `Sneak + Right-Click` to collect daily Marsh-Lantern Sacs / toggle Follow.

---

## 7. Breeding, Rearing & Ascension

- **Direct Ascension Path:** Bonding a wild [Mireling](mireling.md) (`40` Trust) and outfitting it with a crafted **Temporal Brass Collar** (`aetherkin:temporalcollar`) safely raises a loyal Bogstalker mount.
- **Indeterminate Elder Growth:** Continues growing with age (`+0.25/year`) and feeding (`+0.024/feeding`) up to **`2.80×` scale (`~8.1` blocks, `8,653 kg`)** — qualifying for **Silver Crown** (`≥ 1.70×`) and **Gold Crown** (`≥ 2.25×`) marshland hunts!

---

## 8. Partner Utility, Riding & Combat

- **Exploration & Mobility (Bonded Heavy Amphibious Mount):**
  - Sure-footed overland and swamp-crossing heavy mount (`walk: 0.024`, `sprint: 0.056`, strong amphibious `swimforth: 0.032`, `stepHeight: 1.35`, `0.5×` fall damage).
  - Controls: **WASD** steers, **Sprint** charges through wetlands, **Shift** dismounts cleanly.
- **Physical Forged Hunter Gear (Fang & Forge + Standalone — Zero Player Magic):**
  - **Bogveil Scale Armor** (`aetherkin:armor-{head,body,legs}-bogveil`): Heavy Protection **Tier 4** (`0.92` relative protection, `1.75` flat DR, `1520` durability) tannin-hardened bark-scale plate with **`+2.0°C` warmth per piece** (`+6.0°C` full set). With Fang & Forge: 2pc *Mire Bastion* (`+16%` melee power, `+6%` walk speed), 3pc *Fen-Walker Plate* (`+22%` melee, `+12%` ranged + active physical wax-sealed bog warmth via `aetherkin:bogveil_3pc`).
  - **Mire Cleaver-Falx** (`aetherkin:falx-mire`): Heavy Tier 5 serrated mire-fang falx (`3.05` reach, `5.8` base attack, `840` durability; Rank I–IV upgradable up to `8.8` dmg / Tier 6; `+28%` damage vs drifters, shivers, wolves & bears).
  - **Bog-Lantern Trophy Jewel** (`aetherkin:jewel-boglantern`): Major socketable weapon jewel (`+22%` damage vs drifters, shivers, bears & wolves) crafted from Fen Reed-Antler, Marsh-Lantern Sac, and Clear Quartz!
- **Combat Profile & Hunting Weaknesses (Fang & Forge):** `76` HP heavy armored wetland quarry (`3` carve pulls). Breakable zones: `head` (guaranteed Crown-stamped *Fen Reed-Antler* + *Bogstalker Mire-Fangs*), `back` (*Bogstalker Bark-Plates*), `tail` (*Marsh-Lantern Sacs*), `limbs` (*Bogstalker Mire-Fangs*). Weak to `fire` and `slash` weapons.

---

## 9. Rare Morphs, Seasonal Variations & Ethical Forage

- **Coat & Glow Morphs *(Planned)*:**
  - *Black-Peat Patriarch Morph*: charred bog-oak bark armor with intense chartreuse throat lanterns.
  - *Willow-Crown Morph*: dense trailing moss curtains along the reed antlers and pale amber eyes.
- **Non-Lethal Forage & Trophy Carves:** Bonded Bogstalkers share `2` **Marsh-Lantern Sacs** daily (`mire_shed`) when fed and groomed. Under Fang & Forge, all 4 materials (*Bogstalker Bark-Plate*, *Fen Reed-Antler*, *Marsh-Lantern Sac*, *Bogstalker Mire-Fang*) craft directly into Bogveil Scale armor, the Mire Cleaver-Falx, and Bog-Lantern Trophy Jewels with zero wasted items.

---

## 10. Field Notes & Cross-References

> *"If the peat-log across the creek suddenly grows antlers and lights up green underneath, step back slowly — unless you brought mushrooms, in which case you've just found the finest swamp steed in the lowlands."* — Marsh Warden's Field Guide

- **Evolution Line:** [Stage I Mireling](mireling.md) → **Stage II / Elder Bogstalker**
- **Symbiotic Flora:** [Canopy Glowmoss](../flora/canopy-glowmoss.md)
- **World Context:** [World Lore — Resonant Microclimates](../WORLD_LORE.md) · [Weather Influence API](../../docs/specs/WEATHER_INFLUENCE_API.md)
