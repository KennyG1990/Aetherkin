---
id: aetherkin:duneskink
common_name: Dune Skink
binomial: Draco siroccus
family: Sirocco Draconidae
stage: Stage I (Desert Heat-Fin Drakeling)
affinity: Pyroclastic / Zephyr
habitat_tier: Surface
tameable: true
rideable: false
status: Live Prototype
---

# Dune Skink (*Draco siroccus*)

> *A sunlit ribbon of ochre scale and fanned copper heat-fins darting across red sandstone ledges in a warm swirl of desert dust.*

## Infobox

| Field | Value |
|---|---|
| **Mod ID** | `aetherkin:duneskink` |
| **Scientific Name** | *Draco siroccus* |
| **Family & Stage** | Sirocco Draconidae — Stage I (Desert Heat-Fin Drakeling) |
| **Resonance Affinity** | Pyroclastic / Zephyr (Arid Thermal) |
| **Role** | Arid Badlands Forager & Stage I Desert-Dragon Starter |
| **Size & Weight Range** | Starts at `~0.75–1.01` blocks (`0.85×–1.15×`, `9–21 kg`) and matures up to `~1.09` blocks (`1.24×`, `26 kg`) · Compact Juvenile Stage (`indeterminate: false`) |
| **Vitality** | `16` HP · Fall Damage Multiplier `1.0` |
| **Atlas Core Physics** | `AetherFlightMode.Terrestrial` (`14 kg` dry base mass; true deck weight & gravity) |
| **Microclimate Forcing** | Warm localized `sandstorm` dust eddy (`10.0` block base radius, `+6.5°C` warmth, `2.8 b/s` wind, `+0.4 b/s` updraft) via `AetherWeatherManager` |
| **Procedural Rig** | `AetherRigProfile.DuneSkink()` — terrain-slope pitch alignment, alert desert gaze tracking, and nimble 2-link ochre tail whip |
| **Spawn Climate** | `14°C` to `46°C` · Rain `0.0–0.40` (Arid Badlands, Desert Mesas & Red Sandstone Flats) |
| **Natural Density** | Worldgen `0.034` tries/chunk · Group `1.2 ± 1` · Runtime max `4` (chance `0.0032`) |
| **Activity Peak** | Diurnal (basks boldly atop sun-baked mesas and hunts through hot afternoons) |
| **Diet** | Desert game meat, cactus fruit, and honey (`meat`, `poultry`, `redmeat`, `fruit`, `cactus`, `honey`) |
| **Taming Requirement** | Approach calmly, hand-feed to `40` Trust, then attune with a **Copper or Brass Resonance Prism** |
| **Ascension Line** | **Dune Skink** (Stage I) → [Sirocco Drake](sirocco-drake.md) (Stage II / Indeterminate Elder — via **Tideglass Sky-Harness**) |
| **Implementation Status** | **Live Prototype** (spawns naturally & verified in VS `1.22.8` with desert dust eddy, 6-mood vocalizations, `fleeentity` AI & Fang & Forge support) |

---

## 1. Overview & Field Identification

The **Dune Skink** is an agile, sun-loving juvenile desert drakeling instantly recognizable by the glowing copper-amber radiator fins fanned proudly down its spine.

- **Silhouette & Coloration:** Golden-ochre and terracotta speckled desert scales over a warm pale-sand belly, tall translucent **fanned copper-and-amber dorsal heat-fins** (`"glow": 195–210`), dark bronze brow horn-nubs, glowing golden-amber slit dragon eyes (`"glow": 235`), flared copper jaw-frills (`"glow": 165`), four splayed clawed desert legs, and a long slender tail tipped with glowing amber (`"glow": 205`).
- **Vocalizations & Ambient Tells:** Shares the `sirocco-draconidae` 6-mood vocalization family (`basePitch: 1.34` juvenile pitch) with quick dry trills that summon contact calls from soaring adult [Sirocco Drakes](sirocco-drake.md) overhead; trails tiny warm golden dust motes in dry air.
- **Lookalikes:** Distinctly taller-finned and golden-ochre compared to the volcanic charcoal [Cinder Newt](cinder-newt.md), and found in dry desert mesas rather than damp basalt screes.

---

## 2. Lore & Ecological Origins

Across Vintage Story's sun-scorched red sandstone badlands and dry cactus plains (see [World Lore — Resonant Microclimates](../WORLD_LORE.md)), young **Sirocco Draconidae** hatch without flight membranes and rely instead on broad, vascularized **copper dorsal heat-fins** to absorb midday solar radiation and dump waste heat into rising desert air — creating miniature swirling dust devils (`+6.5°C` local warmth) wherever a clutch gathers.

Caravan scouts crossing arid basins watch closely for Dune Skinks basking on high rocks: they almost always nest within sight of desert fruit stands and thermal updraft canyons favored by adult Sirocco Drakes.

---

## 3. Anatomy, Motion & Behavior

Built on a 25-cuboid native agile desert-lizard rig driven by `AetherProceduralRig`:

- **Anatomical Adaptations:** Three stepped solar radiator fins (`HeatFin1..3`), splayed rock-gripping desert claws (`LegFL/FR/BL/BR`), bronze brow horn-stubs (`HornL`, `HornR`), and a long counter-balancing whip tail (`Tail1`, `Tail2`).
- **Wild Routine & Tactical Evasion AI:** Runs live **`fleeentity`** tactical evasion (`seekingRange: 9`, `movespeed: 0.032`, `maxGeneration: 1`) against sprinting players, hyenas, wolves, and bears, plus `fleeondamage` if struck. Unprovoked skinks dart briskly between cactus clumps (`wander` speed `0.008`) and sunbathe flat against warm stone (`sit`).
- **Readable Body Language (Live Procedural Rig):**
  - **Whip-Tail Balance:** Long plated tail whips fluidly through sharp turns and sprints.
  - **Sun-Basking Gaze:** Swivels its horned head curiously toward travelers carrying fruit or honey within `10` blocks.
- **Temperament:** Nimble and skittish while wild (`generation < 2`), becoming an energetic, fearless desert trail companion once bonded (`generation = 2`).

---

## 4. Habitat & Natural Spawning

Synced directly to `assets/aetherkin/entities/duneskink.json`:

- **Terrain & Cover:** Arid open surface terrain (`tryOnlySurface: true`, `insideBlockCodes`: `game:air`, `game:tallgrass-*`, `game:flower-*`, `game:cactus-*`).
- **Climate Window:** Warm to scorching dry deserts & badlands (`14°C` to `46°C`, low rainfall `0.0–0.40`).
- **Social Structure:** Often spawns beneath patrolling adult [Sirocco Drakes](sirocco-drake.md) (`companions` pairing) or in sunlit juvenile pairs (`TriesPerChunk: 0.034`, `groupSize: 1.2 ± 1`, runtime cap `4`).

---

## 5. Ecology, Diet & Food Web

- **Wild Diet:** Opportunistic desert omnivore feeding on raw game scraps, poultry, saguaro/cactus fruit, and wild honey (`dietKeywords: ["meat", "poultry", "redmeat", "fruit", "cactus", "honey"]`).
- **Symbiotic Flora:** Thrives in arid badlands bordering warm [Cinderwort](../flora/cinderwort.md) ridges and dry canyon scrub.
- **Ecological Role:** Fast desert predator/forager dispersing desert fruit seeds while serving as guarded hatchlings of apex Sirocco Drakes.

---

## 6. Taming & Resonance Bonding

- **Preparation:** Carry `2–3` pieces of cactus fruit, honey, or desert meat plus a crafted **Copper or Brass Resonance Prism** (physical acoustic quartz instrument — zero player magic).
- **Approach & Trust Protocol:**
  1. Approach slowly during sunlit hours — wild Dune Skinks bolt swiftly (`fleeentity`, range `9`) if rushed.
  2. Hand-feed fruit, honey, or meat (`+22` Trust per feeding; `2` feedings reach the `40` Trust bond threshold).
  3. Attune with your **Resonance Prism** (`generation = 2`, immediately ending wild fleeing).
- **What Breaks Trust:** Chasing it across dunes, striking it (`fleeondamage`), or attacking an adult Sirocco Drake overhead.
- **Bond Confirmation:** Warm golden sparkles shimmer along its copper heat-fins with a cheerful chirp; sneak + right-click toggles Follow/Stay.

---

## 7. Breeding, Rearing & Ascension

- **Courtship & Pairing:** Bonded adult [Sirocco Drakes](sirocco-drake.md) nest in sun-heated canyon hollows lined with fine sand, hatching nimble Dune Skinks.
- **Juvenile Rearing:** Feeding desert game and fruit steadily grows the skink to `1.24×` maturity (`~1.09` blocks).
- **Ascension Protocol (Live In-Game):**
  - Interact with a **bonded Dune Skink** while holding a crafted **Tideglass Sky-Harness** (`aetherkin:skyharness`).
  - The skink's dorsal heat-fins unfurl into sweeping amber sun-sail wings as it ascends directly into a full-grown, rideable bonded [Sirocco Drake](sirocco-drake.md)!

---

## 8. Partner Utility, Riding & Combat

- **Exploration & Mobility:** Too small to ride (`rideable: false`), but its glowing golden dorsal fins remain easy to spot across twilight canyons and dry gulches while following you.
- **Homestead & Crafting Utility:** Once bonded and fed (`satiety ≥ 40%`), empty-hand interaction once per day ethically harvests `2` shed **Sirocco Sun-Scales** (`perkKind: "sun_shed"`, `aetherkin:sirocco-sunscale`).
- **Combat Profile:** Light agile juvenile (`16` HP) that evades danger (`fleeentity`) rather than fighting.

---

## 9. Rare Morphs, Seasonal Variations & Ethical Forage

- **Coat & Glow Morphs *(Planned)*:**
  - *Red-Mesa Copper Morph* (red sandstone canyons): deep burnished copper scales with bright tangerine radiator fins.
  - *Alkali Gold Morph* (pale salt flats): bleached straw-gold hide with pale lemon-amber fins.
- **Non-Lethal Forage & Fang & Forge Drops:** Daily grooming yields shed Sirocco Sun-Scales safely. Under Fang & Forge, wild juveniles yield only common sun-scales (`aetherkin:sirocco-sunscale`) and small fangs (`aetherkin:sirocco-sandfang`) — never rare sail-membranes or trophy amber-hearts.

---

## 10. Field Notes & Cross-References

> *"If you see three orange fins slicing through the heat haze on a canyon rim, toss a piece of prickly pear on the rock and stand still. Give a Dune Skink five minutes of patience and it'll eat right out of your leather glove."* — Badlands Caravan Guide R. Salazar

- **Evolution Line:** **Stage I Dune Skink** → [Stage II Sirocco Drake](sirocco-drake.md)
- **Symbiotic Flora:** [Cinderwort](../flora/cinderwort.md)
- **World Context:** [World Lore — Resonant Microclimates](../WORLD_LORE.md)
