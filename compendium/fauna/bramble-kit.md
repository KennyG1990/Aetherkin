---
id: aetherkin:bramblekit
common_name: Bramble Kit
binomial: Sylvandraco cervinus (juvenile)
family: Sylvan Cervidraconidae
stage: Stage I (Old-Growth Woodland Juvenile)
affinity: Lumen / Sylvan
habitat_tier: Forest
tameable: true
rideable: false
status: Live Prototype
---

# Bramble Kit (*Sylvandraco cervinus*, juvenile)

> *Dappled like sunlit fern-beds, this curious moss-scaled drake fawn peeks between old-growth roots with warm amber resin buds sprouting along its brow.*

## Infobox

| Field | Value |
|---|---|
| **Mod ID** | `aetherkin:bramblekit` |
| **Scientific Name** | *Sylvandraco cervinus* (Stage I juvenile) |
| **Family & Stage** | Sylvan Cervidraconidae — Stage I Juvenile (Old-Growth Woodland Fawn-Drake) |
| **Resonance Affinity** | Lumen / Sylvan |
| **Role** | Agile Forest Companion & Direct Ascension Juvenile for the [Canopy Stag-Drake](canopy-stag-drake.md) |
| **Size & Weight Range** | Starts at `~0.73–0.99` blocks (`0.85×–1.15×`, `8.2–19.4 kg`) and matures smoothly up to `~1.07` blocks (`1.24×`, `24.0 kg`) prior to Ascension |
| **Vitality** | `15` HP · Nimble woodland wildlife |
| **Atlas Core Physics** | Class III `Terrestrial` (`13 kg` dry base mass, `scale^2.85`) — true deck weight aboard Atlas Core watercraft & airships |
| **Procedural Rig** | `AetherRigProfile.BrambleKit()` — terrain-slope alignment, spine turn bending, budding antler head chains, 2-link tail spring & gaze tracking (`10` blocks) |
| **Spawn Climate** | `4°C` to `26°C` · Rain `0.38–1.0` · Forest `≥ 0.30` (Old-Growth Redwoods, Pine & Temperate Woodlands) |
| **Natural Density** | Worldgen `0.032` tries/chunk · `groupSize 1.2 ± 1` · Runtime max `4` (chance `0.003`) · Also spawns as companion to wild [Canopy Stag-Drakes](canopy-stag-drake.md) |
| **Activity Peak** | Diurnal (forages sunlit forest clearings by day, curls beneath mossy fallen logs after dusk) |
| **Diet** | Wild berries, fruit, mushrooms, pine resin & clear quartz (`berry`, `fruit`, `mushroom`, `resin`, `clearquartz`) |
| **Taming Requirement** | Hand-feed to `40` Trust + **Copper Resonance Prism** (`aetherkin:resonanceprism-copper`) |
| **Ascension Line** | **Bramble Kit** (Stage I) → [Canopy Stag-Drake](canopy-stag-drake.md) (Stage II / Indeterminate Elder) via **Tideglass Sky-Harness** (`aetherkin:skyharness`) |
| **Implementation Status** | **Live Prototype** (spawns naturally & verified in VS `1.22.8` with live bonding, Ascension, 6-mood vocalizations & Fang & Forge drops) |

---

## 1. Overview & Field Identification

The **Bramble Kit** is the shy, forest-camouflaged Stage I juvenile of the **Sylvan Cervidraconidae** family — blending effortlessly into fern undergrowth until its warm golden amber antler-buds catch a shaft of morning light.

- **Silhouette & Coloration:** Dappled olive-moss scales patterned with warm redwood-bark dorsal ridges, pale lichen underbelly, glowing golden-amber eyes (`"glow": 235`), paired **budding bark-and-amber antlers** (`AntlerL`/`AntlerR`), and a slender fern-tipped woodland tail.
- **Vocalizations & Ambient Tells:** Soft, musical `sylvan-cervidraconidae` chirps and flute-like fawn calls (`basePitch: 0.92` + `+0.36` juvenile offset, range `30` blocks) that draw resonant antler-bellow replies from nearby adult [Canopy Stag-Drakes](canopy-stag-drake.md); sheds drifting warm pollen motes.
- **Lookalikes:** Brighter golden-olive and drier forest-dwelling than the swamp-fog [Mireling](mireling.md), and lacks the glowing cheek throat-sacs of peat-bog basilisks.

---

## 2. Lore & Ecological Origins

Born in mossy hollows high among redwood and pine roots beside [Canopy Glowmoss](../flora/canopy-glowmoss.md), **Bramble Kits** lick fresh tree resin to harden their sprouting bark-antlers and coat their scales against forest ticks and cold rain. As they grow, loose skin folds along their ribs widen into the translucent leaf-veined gliding membranes they will unfurl as adult [Canopy Stag-Drakes](canopy-stag-drake.md).

---

## 3. Anatomy, Motion & Behavior

Built on a 24-cuboid antlered juvenile drake rig with 6 animations (`idle`, `walk`, `run`, `sit`, `hurt`, `die`) and `AetherRigProfile.BrambleKit()`:

- **Fleet Forest Dodger (`fleeentity`):** Wild Bramble Kits (`maxGeneration: 1`) bound quickly through ferns when approached by wolves, bears, or sprinting hunters (`movespeed: 0.032`). Once bonded (`generation >= 2`), they trot faithfully beside their partner.
- **Procedural Body Language:** Tracks nearby travelers within `10` blocks, flexes its budding amber antler chains on turns, and aligns smoothly to steep forest hillsides.

---

## 4. Habitat & Natural Spawning

Synced directly to `assets/aetherkin/entities/bramblekit.json`:

- **Terrain & Cover:** Old-growth temperate woods, redwood groves, and mossy fern clearings (`tryOnlySurface: true`, `minForest: 0.30`, `insideBlockCodes`: `game:air`, `game:tallgrass-*`, `game:flower-*`, `game:fern-*`).
- **Climate Window:** Temperate damp forests (`4°C` to `26°C`, rainfall `0.38–1.0`).
- **Social Structure:** Small woodland broods (`TriesPerChunk: 0.032`, `groupSize: 1.2 ± 1`, runtime cap `4`) and companion spawns under wild [Canopy Stag-Drakes](canopy-stag-drake.md).

---

## 5. Ecology, Diet & Food Web

- **Wild Diet:** Forest browser (`berry`, `fruit`, `mushroom`, `resin`, `clearquartz`), nibbling wild berries, forest mushrooms, and fresh pine resin droplets.
- **Symbiotic Flora:** Grazes alongside [Canopy Glowmoss](../flora/canopy-glowmoss.md) patches in old-growth timber.
- **Ecological Role:** Seed-dispersing woodland browser that ascends into a graceful canopy sky-guardian.

---

## 6. Taming & Resonance Bonding

- **Preparation:** Pack `2–3` wild berries, mushrooms, or lumps of pine resin plus a crafted **Copper Resonance Prism** (`aetherkin:resonanceprism-copper`).
- **Approach & Trust Protocol:**
  1. Walk quietly through forest clearings with berries or resin in hand.
  2. Hand-feed (`+22` Trust per feeding) until Trust reaches `40/100`.
  3. Attune with your **Copper Resonance Prism** to complete the bond (`generation = 2`).
- **Bond Confirmation:** Warm golden-emerald sparkles flash with a gentle woodland trill; `Sneak + Right-Click` toggles Follow/Stay or gathers daily shed bark-scales.

---

## 7. Breeding, Rearing & Ascension

- **Stage I → Stage II Ascension:** Present a crafted **Tideglass Sky-Harness** (`aetherkin:skyharness`, consumed on use) to a bonded Bramble Kit to trigger live Ascension into a fully loyal, rideable [Canopy Stag-Drake](canopy-stag-drake.md) (`100` Trust, `generation >= 2`)!
- **Pre-Ascension Growth:** Feeding matures a Bramble Kit smoothly up to `1.24×` (`~1.07` blocks).

---

## 8. Partner Utility, Riding & Combat

- **Woodland Companion:** Compact trail partner that weaves through dense timber alongside a ranger and sheds `2` **Redwood Bark-Scales** daily (`canopy_shed`) when fed and groomed.
- **Combat & Materials (Fang & Forge):** `15` HP peaceful woodland juvenile (`1` carve pull). Under Fang & Forge, yields *Redwood Bark-Scale* (`1–2`, `100%`) and *Canopy Thorn-Claw* (`1`, `45%`) — both used directly in **Sylvan Canopy-Guard** armor and the **Canopy Antler-Lance** (strictly physical hunter gear, zero player magic).

---

## 9. Rare Morphs, Seasonal Variations & Ethical Forage

- **Coat & Glow Morphs *(Planned)*:**
  - *Autumn-Maple Morph*: russet-copper scales with bright amber-gold resin spots.
  - *Silver-Birch Morph*: pale lichen-white flanks with emerald leaf-stripes.
- **Non-Lethal Forage:** Bonded Bramble Kits shed `2` resin-sealed **Redwood Bark-Scales** per day (`canopy_shed`).

---

## 10. Field Notes & Cross-References

> *"A Bramble Kit will follow the smell of fresh pine resin for half a mile — keep a lump in your pocket and you'll have a future canopy glider eating out of your palm before noon."* — Redwood Forester's Almanac

- **Evolution Line:** **Stage I Bramble Kit** → [Stage II / Elder Canopy Stag-Drake](canopy-stag-drake.md)
- **Symbiotic Flora:** [Canopy Glowmoss](../flora/canopy-glowmoss.md)
- **World Context:** [World Lore — The Resonance Awakening](../WORLD_LORE.md)
