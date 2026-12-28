---
id: aetherkin:sovereignwyrm
common_name: Sovereign Wyrm
binomial: Draco nimbus sovereign
family: Zephyr Lungidae
stage: Stage III (Ancient Mountain-Coiler Colossus)
affinity: Zephyr / Storm
habitat_tier: Sky / Alpine Summits
tameable: true
rideable: true
status: Live Prototype
---

# Sovereign Wyrm (*Draco nimbus sovereign*)

> *When a sky-serpent lives long enough to forget the size of valleys, it chooses a mountain peak for its throne and coils around the summit like a living crown of jade and lightning.*

## Infobox

| Field | Value |
|---|---|
| **Mod ID** | `aetherkin:sovereignwyrm` |
| **Scientific Name** | *Draco nimbus sovereign* |
| **Family & Stage** | Zephyr Lungidae — Stage III (Ancient Mountain-Coiler Colossus) |
| **Resonance Affinity** | Zephyr / Storm |
| **Role** | Colossal Indeterminate-Growth Sky Dragon, Mountain-Coiler & Sovereign Mount |
| **Size & Weight Range** | Starts at `~16.5–30.0` blocks (`2.20×–4.00×`, `6,800–25,350 kg`) and **grows with age up to `~66.3` blocks** (`6.50×`, `73,700 kg`) · **Indeterminate Elder Morphology:** grows `10 → 16` articulated spine segments, `4 → 12` legs & twin royal antler crowns |
| **Vitality** | `180` HP · Fall Damage Multiplier `0.0` (immune to fall damage) |
| **Procedural Rig** | `AetherRigProfile.SovereignWyrm()` — 11-link cascading serpentine spring spine (`Seg1..Seg10` + `TailPlume`), dual golden whisker springs, inward sky-banking up to `32°`, extended `FrustumSphereRadius` so 49-block elders never clip out of view |
| **Spawn Climate** | `-30°C` to `34°C` · Rain `0.05–1.0` |
| **Natural Density** | Worldgen `0.018` tries/chunk · Solitary (`groupSize 1`) with `aetherkin:cloudling` companions · Runtime max `2` (chance `0.0014`) |
| **Activity Peak** | All-Day & Storm Twilight (coils around the tallest summit within a 64-block survey radius) |
| **Diet** | Clear Quartz, Honey & Mountain Fish (`clearquartz`, `quartz`, `honey`, `meat`, `fish`, `fruit`) |
| **Taming Requirement** | Hand-feed favorite diet to `Trust 100/100`, then attune with a **Brass Resonance Prism** (`aetherkin:resonanceprism-brass`) |
| **Ascension Line** | [Cloudling](cloudling.md) (Stage I) → [Aurelung](aurelung.md) (Stage II) → **Sovereign Wyrm** (Stage III Ancient Lineage) |
| **Implementation Status** | **Live Prototype** (spawns naturally at colossal dynamic scales, coils around mountain summits, rideable, live feeding/bonding/quartz-shed perks & Society Sim integration verified in VS `1.22.7`) |

---

## 1. Overview & Field Identification

The **Sovereign Wyrm** is the largest living creature in **Aetherkin** — an ancient, 70-cuboid, 12-segment Eastern storm-serpent that dwarfs ordinary [Aurelungs](aurelung.md) and wraps across entire alpine horizons.

- **Silhouette & Coloration:** Deep **royal jade and ancient teal scales** over a pale gold belly, crowned with sweeping **multi-tined golden antlers**, twin **golden whiskers** and beard, blazing **amber-gold dragon eyes** (`"glow": 235`), **golden cloud-ribbons** streaming from its shoulders and flanks, and a continuous serrated **bioluminescent storm-cyan dorsal crest** (`"glow": 195–245`) running all ten articulated segments to its luminous forked tail plume.
- **Scale & Presence:** Even young Sovereign Wyrms spawn around `2.2×–2.6×` (`16–20` blocks long), Great Elder Wyrms spawn above `3.2×` (`24–30` blocks), and ancient mountain-coilers nourished across years can grow up to **`6.5×` (~49 blocks long)** — long enough to encircle a granite mountain pinnacle.
- **Ambient Tells & Social Calls:** Leaves wide ribbons of **luminous storm-cyan cloud wisps** drifting down mountain cliffs (`EntitySovereignWyrm`), scaled dynamically to the individual dragon's size. Voices belong to the `zephyr-lungidae` acoustic family across all 6 social moods (`angry` storm-snarls, `sad` hollow wind-moans, `happy` resonant throat-chimes, `mating` alpine resonance duets, `random` deep baritone calls, and `contact` answer-back exchanges with distant [Cloudlings](cloudling.md) and [Aurelungs](aurelung.md)), pitching progressively deeper as an Elder grows to colossal length.

---

## 2. Lore, Atmospheric Flight Physics & Ecological Origins

For centuries, frontier naturalists debated both how a multi-ton wingless dragon stays aloft without magic and whether Sovereign Wyrms were a separate species from [Aurelungs](aurelung.md). Compendium anatomy and atmospheric measurements settled both questions:

- **How a Wingless Sovereign Wyrm Flies (`BarometricSerpentine`):** Sovereign Wyrms obey real gravity ($g = 9.81\text{ m/s}^2$) and **Atlas Core** atmospheric physics via **Archimedes-Assisted Serpentine Aero-Swimming** (see [World Lore — Atmospheric Flight Physics](../WORLD_LORE.md#5-atmospheric-flight-physics--why-wingless-dragons-can-fly)):
  1. **Pneumatic Hollow Quartz-Lattice Skeleton & Segmented Zephyr Swim-Bladders (`aetherkin:lung-airbladder`):** By digesting clear quartz, the wyrm mineralizes an ultra-lightweight open-lattice silica bone structure. Every spine segment houses valved dorsal **Zephyr Swim-Bladders** where symbiotic hydrogenogenic gut flora generate biological hydrogen ($\text{H}_2$), offsetting roughly **`90%`** of sea-level dry weight (`1,680 kg` at `2.2×` → `8,739 kg` at `4.2×` → `26,614 kg` at `6.5×`) via Archimedes buoyancy — keeping the dragon near-neutral (`~10%` net apparent weight) rather than weightless.
  2. ***Chrysopelea* Rib-Flare & Storm-Crest Fin (`aetherkin:lung-stormfin`) Aero-Swimming:** Flattening its flexible ribs into a concave lifting-body airfoil and driving lateral S-waves down its spine sweeps its serrated dorsal **Storm-Crest Fins** against the air, generating real forward thrust (`~12.0 b/s` wave cruise) and dynamic climb lift even while carrying an armored rider.
  3. **Cold-Air Density, Warm Sky Ceiling & Venting Dives:** Dense sub-zero alpine air ($\rho \propto 1/T$) maximizes both static buoyancy and fin thrust — explaining why Sovereign Wyrms rule snowy summits and avoid hot deserts. At the top of the world (`y > MapSizeY - 56`), the warm thermal inversion ceiling kills Archimedes lift cleanly so elders share the exact same sky ceiling as **Atlas Core** airships. Compressing its bladder valves lets a wyrm vent brief vapor puffs and drop into blistering gravity-powered dives; venting trace $\text{H}_2$ across piezoelectric quartz-lined whiskers (`aetherkin:lung-whisker`) ignites its natural storm-arc breath.
- **Indeterminate Resonant Growth & Mountain-Coiling:** Unlike warm-blooded animals whose skeletons fuse at maturity, a dragon's quartz-mineralized vertebrae continue accreting barometric crystal throughout its life. Growing **extra articulated spine segments (`10 → 16` segments)** adds new compartmentalized lifting-gas swim-bladders in proportion to body mass, preventing the square-cube law from grounding ancient colossi. Once a wyrm exceeds ~20 blocks in length, open valley thermals grow too shallow to turn comfortably — so it ascends to the highest spire in the range and enters the **Mountain-Coil**: orbiting the peak's dense cold updrafts and sheltering flocks of young [Cloudlings](cloudling.md) in its wake.

---

## 3. Anatomy, Motion & Behavior

Engineered specifically to look fluid and alive even at colossal scale:

- **11-to-17-Link Procedural Elder Spine & Multi-Legged Morphology (`src/AetherElderMorphology.cs` + `AetherProceduralRig`):** As a Sovereign Wyrm grows across Elder tiers (`Tier 0 → Tier 3`), Vintage Story's per-entity `OnTesselation` procedurally elongates its articulated skeleton (`10 → 12 → 14 → 16` segments via `ElderSeg1..6`), sprouts additional balanced pairs of clawed dragon legs (`4 → 6 → 8 → 12` legs so a 45-block body never looks like a stretched 2-leg noodle!), and branches out multi-tined Royal Elder Antler Crowns while `AetherProceduralRig` automatically binds every newly grown segment into its cascading serpentine spring wave.
- **Dynamic Per-Entity Scaling (`EntityBehaviorAetherGrowth`):** Scales GPU rendering (`Properties.Client.Size`), `SelectionBox`, and `FrustumSphereRadius` (`scale × 9.0` blocks) dynamically per individual, while softly capping the physics `CollisionBox` so a 40-block wyrm glides around rocky peaks without snagging on single cliff voxels.
- **Mountain-Coiler Flight AI (`EntityBehaviorAetherFlight`):** Automatically surveys a `64`-block radius to locate the tallest summit (`GetOrFindMountainPeakAnchor()`) and steers a wide helical orbit (`radius = 16–32` blocks) wrapping smoothly around the peak's flanks.
- **Physics-Driven Flight Effort & Bladder-Vent Grounding:** Heavy rider armor, steep climbs, and headwinds visibly increase S-wave spine frequency and dorsal fin flare as apparent weight climbs; sleek pressure-venting dives fold the crest fins tight and trail pale vapor puffs. In **Fang & Forge** hunts, breaking the wyrm's `core` or `carapace` — or detonating a **Concussive Flash-Charge** nearby — shocks its dorsal swim-bladders open (`buoyancyFraction` plunging from `~0.89` to `0.35`), sending the colossus plunging toward terrain under real gravity until its chambers re-pressurize.
- **Society Sim Settlement Etiquette:** When **Kin & Craft** is active, `AetherSocietyBridge` tracks every Sovereign Wyrm as a live Society Sim actor and steers wild colossi onto distant mountain summits (`coil_peak`) or safely high above town roofs (`avoid_village`), generating villager sightings and Prism Wright demand for Brass Prisms and Sky-Harnesses.

---

## 4. Habitat & Natural Spawning

Synced directly to `assets/aetherkin/entities/sovereignwyrm.json`:

- **Terrain & Cover:** `habitat: "Air"`, spawning above mountain peaks, alpine snowfields, highlands, and temperate skies (`insideBlockCodes`: `game:air`, `game:tallgrass-*`, `game:snowlayer-*`, `game:flower-*`).
- **Climate Window:** `-30°C` to `34°C`, rainfall `0.05–1.0`.
- **Social Structure:** Rare solitary summit guardians (`TriesPerChunk: 0.018`, runtime cap `2`), frequently accompanied by juvenile [Cloudlings](cloudling.md) (`companions: ["aetherkin:cloudling"]`).

---

## 5. Ecology, Diet & Food Web

- **Live Wild & Hand-Fed Diet (`EntityBehaviorAetherEcology`):** Craves **Clear Quartz, Honey, Mountain Fish, Wild Meat, and Alpine Fruit** (`clearquartz`, `quartz`, `honey`, `meat`, `fish`, `fruit`).
- **Physiological Needs:** Tracks live `Satiety`, `Energy`, `Trust`, and `Activity` visible on the creature's hover tooltip alongside its current size tier (`Elder`, `Great Elder Wyrm`, `Ancient Mountain-Coiler`) and estimated block length.
- **Symbiotic Flora:** Shares alpine peaks with [Cloudspire Reed](../flora/cloudspire-reed.md) and disperses storm moisture across surrounding valleys.

---

## 6. Taming & Resonance Bonding

All interactions work live in-game via `EntityBehaviorAetherEcology`:

1. **Approach & Hover-Inspect:** Look at a Sovereign Wyrm to inspect its dynamic Size Tier, block length, current Diet, Satiety, Trust, and Society Sim Activity.
2. **Diet-Aware Hand-Feeding:** Right-click while holding **Clear Quartz, Honey, Fish, Meat, or Berries** to feed it. Each feeding restores Satiety (`+38%`), raises Trust (`+22`), and triggers organic **Indeterminate Growth** (`NotifyFed`).
3. **Resonance Prism Bonding:** Once Trust reaches `100/100`, right-click with a **Brass Resonance Prism** (`aetherkin:resonanceprism-brass`) to lock in a lifelong Resonance Bond (`generation = 2`, safe around Kin & Craft villages).
4. **Follow / Stay Command:** Sneak + Right-Click with an empty hand to toggle whether a bonded Sovereign Wyrm follows you across regions or stays coiled around a chosen peak.

---

## 7. Breeding, Rearing & Growth Milestones

- **Indeterminate Resonant Growth Curve:** Follows an asymptotic logarithmic growth curve (`EntityBehaviorAetherGrowth`) across in-game years and feedings:
  - `1.8× – 2.79×` (~13.5–21 blocks): **Elder**
  - `2.8× – 4.19×` (~21–31.5 blocks): **Great Elder Wyrm**
  - `4.2× – 6.50×` (~31.5–48.8 blocks): **Ancient Mountain-Coiler**
- **Lineage Connection:** Young [Cloudlings](cloudling.md) ascend into [Aurelungs](aurelung.md) with a **Tideglass Sky-Harness** (consumed on Ascension once bonded); Aurelungs themselves also carry Indeterminate Resonant Growth (up to `3.8×`, awakening their own Mountain-Coil instinct past `2.2×`), while wild Sovereign Wyrms represent centuries-old ancients already dominating the high peaks.

---

## 8. Partner Utility, Riding & Combat

- **Colossal Sky-Mount Controls (`EntityBehaviorAetherFlight`):**
  - **Mount:** Right-click a bonded Sovereign Wyrm to board (`Rider` AP; `Space` ascends, `Ctrl` descends, `Shift` dismounts cleanly).
  - **Flight:** Fastest sky-mount in Aetherkin (`cruiseSpeed: 0.42`, sprint `1.45×` = `0.61`, `ascendSpeed: 0.22`, `descendSpeed: 0.20`, zero fall damage).
- **Non-Lethal Daily Gift (`quartz_shed`):** Right-click a fed, bonded Sovereign Wyrm with an empty hand once per in-game day to receive a **Shed Clear Quartz** crystal without ever harming the dragon.
- **Combat Profile:** `180` HP titan; serene and non-aggressive toward travelers and settlements unless provoked.

---

## 9. Rare Morphs, Seasonal Variations & Ethical Forage

- **Scale Variance:** Every wild Sovereign Wyrm rolls a unique power-law genetic size at birth, making truly massive `3.5×+` elders rare landmarks on the horizon.
- **Ethical Sheds:** Daily non-lethal Clear Quartz crystal sheds (`quartz_shed`) feed directly into Resonance Prism crafting and **Kin & Craft** Prism Wright village workshops.

---

## 10. Field Notes & Cross-References

> *"At first we thought the storm-cloud was snagged on Mount Halite's crest. Then the cloud blinked two amber eyes the size of millstones, uncoiled forty paces of glowing jade scales, and spiraled lazily into the dawn."* — Survey Ledger of the High Passes

- **Evolution Line:** [Cloudling](cloudling.md) (Stage I) → [Aurelung](aurelung.md) (Stage II) → **Sovereign Wyrm** (Stage III Ancient Colossus)
- **Symbiotic Flora:** [Cloudspire Reed](../flora/cloudspire-reed.md)
- **Related Lore:** [World Lore — Indeterminate Resonant Growth](../WORLD_LORE.md) · [Kin & Craft + Society Sim Integration](../SOCIETY_INTEGRATION.md)
