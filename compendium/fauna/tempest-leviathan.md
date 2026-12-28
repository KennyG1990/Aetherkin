---
id: aetherkin:tempestleviathan
common_name: Tempest Leviathan
binomial: Maelstromdraco pelagicus
family: Maelstrom Draconidae
stage: Stage II (Monsoon Sea-Dragon & Indeterminate Elder)
affinity: Tidal / Zephyr
habitat_tier: Sky
tameable: true
rideable: true
status: Live Prototype
---

# Tempest Leviathan (*Maelstromdraco pelagicus*)

> *Broad aqua hydrofoil wings skimming whitecaps beneath brewing squalls, whipping salt spray and monsoon wind-shear across stormy coastlines.*

## Infobox

| Field | Value |
|---|---|
| **Mod ID** | `aetherkin:tempestleviathan` |
| **Scientific Name** | *Maelstromdraco pelagicus* |
| **Family & Stage** | Maelstrom Draconidae — Stage II / Indeterminate Elder (Monsoon Sea-Dragon) |
| **Resonance Affinity** | Tidal / Zephyr |
| **Role** | Rideable Coastal Apex Sky-Mount, Localized Monsoon Squall-Maker & Heavy Trophy Quarry |
| **Size & Weight Range** | Starts at `~4.22–6.16` blocks (`0.96×–1.40×`, `302–790 kg`) and **grows with age up to `~18.5` blocks** (`4.20×`, `13,012 kg`) · **Indeterminate Elder Morphology:** grows branched aqua sea-crown horns, swept glowing jaw barbels, symmetric hydrofoil wing-spurs, tall dorsal sea-sails & triple-vane rudder fluke |
| **Vitality** | `86` HP · Fall Damage Multiplier `0.0` |
| **Atlas Core Flight Physics** | Class I `AerodynamicWing` (`335 kg` dry base mass, `70.0 m²` wing area, AR `7.0`, `C_D0: 0.038`, `C_Lmax: 2.35`, `T/W: 2.30`, cruise `11.4 b/s`) — efficient high-lift maritime wing profile built for long oceanic crossings & storm crosswinds |
| **Microclimate Forcing** | Localized coastal **`squall`** (`32.0` block base radius up to `76` blocks on Elders/provoked, `-4.5°C` sea chill, `11.0 b/s` monsoon wind, `+1.2 b/s` thermal/wave updraft, `0.88` driving rain/spray, `0.65` sea-fog, `0.22` lightning) via `AetherWeatherManager` |
| **Procedural Rig** | `AetherRigProfile.TempestLeviathan()` — 3-joint aerodynamic hydrofoil wing banking (`35°`), `AirbrakeFlare` stall cup, cascading 4-link fluke tail spring, horn & barbel head chains & gaze lock (`20` blocks) |
| **Spawn Climate** | `2°C` to `32°C` · Rain `0.42–1.0` (Stormy Coasts, Sea Cliffs, Ocean Bays & Monsoon Archipelagos) |
| **Natural Density** | Worldgen `0.024` tries/chunk · Solitary (`groupSize 1`, companions: `tidenewt`) · Runtime max `3` (chance `0.0025`) |
| **Activity Peak** | All-Day (patrols stormy coastlines and open bays day and night) |
| **Diet** | Raw fish, sea salt, raw meat, poultry & clear quartz (`fish`, `meat`, `redmeat`, `poultry`, `salt`, `clearquartz`) |
| **Taming Requirement** | Hand-feed to `80` Trust + **Brass Resonance Prism** (strictly unrideable while wild!), or ascend a bonded [Tide Newt](tide-newt.md) with a **Tideglass Sky-Harness** |
| **Ascension Line** | [Tide Newt](tide-newt.md) (Stage I) → **Tempest Leviathan** (Stage II / Indeterminate Elder up to `4.2×`) |
| **Implementation Status** | **Live Prototype** (spawns naturally & verified in VS `1.22.8` with localized monsoon squalls, Atlas flight physics, Elder morphology, pressurized brine-jet retaliation & Fang & Forge pack) |

---

## 1. Overview & Field Identification

The **Tempest Leviathan** is a sleek, commanding coastal sea-dragon built equally for wave-skimming high-speed glides and towering maritime storm climbs — announced along rainy shores by sudden salt-laden gusts, rolling sea-fog, and glowing aqua-cyan wing-sails cutting through the squall.

- **Silhouette & Coloration:** Deep ocean-teal and abyssal navy dorsal scales over silver-white hydrodynamic belly scutes, sweeping three-joint **bioluminescent aqua hydrofoil wing membranes** (`"glow": 185–225`) reinforced by armored dark leading spars and glowing elbow spurs, swept translucent aqua sea-horns (`"glow": 210`), glowing cheek gill-frills (`"glow": 200`), twin glowing jaw barbels (`"glow": 195`), slit-pupil aqua eyes (`"glow": 240`), four tucked webbed limbs, a fitted leather maritime saddle, and a long 4-segment rudder tail ending in a wide luminous paddle fluke (`"glow": 230`).
- **Vocalizations & Ambient Tells:** Resonant, echoing `maelstrom-draconidae` 6-mood voice (`basePitch: 0.80`, range `36` blocks) spanning foghorn-like coastal contact calls, storm-cracking angry bellows, mating duets, and warm happy chimes; constantly trails shimmering sea-spray particles inside its localized monsoon squall.
- **Lookalikes:** Much larger, longer-tailed, and distinctly four-legged and fin-crested compared to the broad, wing-gliding [Galewing Manta](galewing-manta.md), and cool aqua-teal with marine flukes rather than frost antlers ([Boreal Dragon](boreal-dragon.md)) or terracotta desert sails ([Sirocco Drake](sirocco-drake.md)).

---

## 2. Lore & Ecological Origins

Along Vintage Story's storm-lashed sea cliffs and cold-meets-warm ocean currents, **Maelstrom Draconidae** bridge sea and sky through specialized **Pressurized Brine-Glands** (`aetherkin:tempest-brinegland`) and wide, high-camber hydrofoil wings (see [World Lore — Resonant Microclimates](../WORLD_LORE.md)). By atomizing drawn seawater through dorsal gill vents during powerful downstrokes, a flying Tempest Leviathan seeds a trailing **coastal monsoon squall** — cooling its flight muscles, raising humidity into dense sea-fog, and generating a `+1.2 b/s` convective updraft that carries its `335+ kg` frame effortlessly across open ocean gaps.

Harbor smiths prize shed and carved **Tempest Sea-Scales** for forging **Monsoon Tideplate** armor — overlapping hydrophobic dragon-scales that shed driving rain and sea-chill while keeping maritime hunters agile on wet decks.

---

## 3. Anatomy, Motion & Behavior

Built on a 56-cuboid native sea-dragon rig powered by `AetherProceduralRig`, `EntityBehaviorAetherFlight`, and `AetherElderMorphology`:

- **Atlas Core Maritime Aerodynamics:** Flies as a true Class I `AerodynamicWing` (`70.0 m²` wing area, AR `7.0`, `C_D0: 0.038`, `C_Lmax: 2.35`, cruise `11.4 b/s`), obeying real gravity, altitude air-density lapse, rider + armor payload mass, coastal cliff ridge updrafts, and Fang & Forge wing-shred gravity drops.
- **Localized Monsoon Squall Forcing (`AetherWeatherManager`):** Generates a live server-authoritative `squall` microclimate (`32.0` block base radius scaling up to `76` blocks on Elders/provoked, `-4.5°C` sea chill, `11.0 b/s` monsoon wind, `+1.2 b/s` updraft, `0.88` precipitation, `0.65` fog density, `0.22` lightning chance). Unshielded travelers chill in the gale, while **Monsoon Tideplate** / Boreal / Glacier cold-weather armor mitigates exposure up to `85%`.
- **Natural Wild Elemental Retaliation (`AetherElementalAttacks`):** Strictly wild marine creature biology (zero player magic!) — when struck while wild, it orbits tightly as an apex flyer and unleashes a high-velocity **pressurized brine-jet spray** (`8.0` `PiercingAttack` damage, `12.5` block range, `0.38` knockback). Bonded Leviathans never retaliate against their bonded partner.
- **Procedural Elder Morphology (`AetherElderMorphology`):**
  - *Tier 1 (`≥ 1.35×`):* Branched aqua sea-crown horns and elongated glowing jaw barbels.
  - *Tier 2 (`≥ 2.05×`):* Symmetric hydrofoil mid-wing fin spurs and towering dorsal sea-sails (placed cleanly clear of the riding saddle).
  - *Tier 3 (`≥ 3.20×`, up to `4.20×`):* Ancient Maelstrom Sovereign with an elevated dorsal tail-sail and a wide triple-vane rudder fluke!

---

## 4. Habitat & Natural Spawning

Synced directly to `assets/aetherkin/entities/tempestleviathan.json`:

- **Terrain & Cover:** Open sky over stormy coastlines, ocean bays, estuaries, and sea cliffs (`tryOnlySurface: true`, `habitat: "Air"`, `insideBlockCodes`: `game:air`, `game:water-*`, `game:tallgrass-*`, `game:flower-*`).
- **Climate Window:** Cool-to-warm humid maritime zones (`2°C` to `32°C`, rainfall `0.42–1.0`).
- **Social Structure:** Solitary coastal apex dragons (`TriesPerChunk: 0.024`, `groupSize: 1`, runtime cap `3`) often accompanied below by a Stage I [Tide Newt](tide-newt.md).

---

## 5. Ecology, Diet & Food Web

- **Wild Diet:** Marine apex carnivore & mineral feeder (`fish`, `meat`, `redmeat`, `poultry`, `salt`, `clearquartz`), diving on coastal fish shoals and swallowing halite salt crystals to replenish its pressurized brine-glands.
- **Symbiotic Flora:** Hunts along offshore [Tideglass Kelp](../flora/tideglass-kelp.md) shelves where juvenile broods shelter.
- **Ecological Role:** Climate-shaping oceanic apex dragon linking marine fisheries to coastal storm fronts.

---

## 6. Taming & Resonance Bonding

Wild Tempest Leviathans spawn strictly **untamed** (`rideable` runs strictly after `aetherecology`, zero wild `tamed` flag):

- **Preparation:** Pack `4` portions of raw fish, sea salt, meat, or clear quartz and a crafted **Brass Resonance Prism** (`aetherkin:resonanceprism-brass`).
- **Approach & Trust Protocol:**
  1. Approach calmly during coastal patrol glides without drawing weapons — wounding a wild Leviathan triggers pressurized brine-jet retaliation and intensifies its monsoon squall!
  2. Hand-feed fish, salt, or meat (`+22` Trust per feeding) until Trust reaches `80/100`.
  3. Attune with your **Brass Resonance Prism** to complete the bond (`tamed = true`, `generation = 2`).
- **Bond Confirmation:** Luminous aqua sparkles burst with a deep resonant sea-dragon trill; right-click to mount or `Sneak + Right-Click` to collect daily shed sea-scales / toggle Follow.

---

## 7. Breeding, Rearing & Ascension

- **Direct Ascension Path:** Bonding a shoreline [Tide Newt](tide-newt.md) (`40` Trust) and equipping it with a crafted **Tideglass Sky-Harness** (`aetherkin:skyharness`) is the most reliable way to raise a bonded Tempest Leviathan mount.
- **Indeterminate Elder Growth:** Continues growing with age (`+0.30/year`) and feeding (`+0.028/feeding`) up to a titanic **`4.20×` scale (`~18.5` blocks)** — qualifying for **Silver Crown** (`≥ 2.05×`) and **Gold Crown** (`≥ 3.20×`) coastal hunts!

---

## 8. Partner Utility, Riding & Combat

- **Exploration & Mobility (Bonded Ocean Sky-Mount):**
  - High-endurance maritime sky-mount (`cruiseSpeed: 0.36`, `ascendSpeed: 0.18`, `descendSpeed: 0.16`, zero fall damage) with swift over-water glide stability and strong `swimforth` speed (`0.056`) if skimming waves.
  - Controls: **WASD** steers, **Space** climbs, **Ctrl** descends, **Shift** dismounts cleanly.
- **Physical Forged Hunter Gear (Fang & Forge + Standalone — Zero Player Magic):**
  - **Monsoon Tideplate Armor** (`aetherkin:armor-{head,body,legs}-tempest`): Protection **Tier 4** (`0.90` relative protection, `1.65` flat DR, `1460` durability) storm-sealed sea-scale plate with **`+3.0°C` warmth per piece** (`+9.0°C` full set) and `+1%` walk speed per piece. With Fang & Forge: 2pc *Storm-Scale Stride* (`+14%` ranged/spear power, `+8%` walk speed), 3pc *Monsoon Squall Guard* (`+20%` ranged/spear, `+16%` melee + active physical storm-sealed sea-scale insulation via `aetherkin:tempest_3pc`).
  - **Tempest Halberd-Spear** (`aetherkin:spear-tempest`): Long-reach Tier 5 coral-barbed maritime spear (`4.25` block reach, `5.7` melee / `8.6` thrown base damage, `860` durability; Rank I–IV upgradable up to `8.7` dmg / Tier 6; `+27%` damage vs animals, drifters, bowtorns & shivers).
  - **Tidestorm Trophy Jewel** (`aetherkin:jewel-tidestorm`): Major socketable weapon jewel (`+22%` damage vs animals, bowtorns, drifters & locusts) crafted from Tempest Fin-Crest, Pressurized Brine-Gland, and Clear Quartz!
- **Combat Profile & Hunting Weaknesses (Fang & Forge):** `86` HP aerial boss-tier quarry (`3` carve pulls). Breakable zones: `head` (guaranteed Crown-stamped *Tempest Fin-Crest*), `wings` (grounds flyer + extra sea-scales & brine-glands), `tail` (sea-scales & coral-barbs), `limbs` (*Tempest Coral-Barbs*). Weak to `pierce` and `frost` weapons.

---

## 9. Rare Morphs, Seasonal Variations & Ethical Forage

- **Coat & Glow Morphs *(Planned)*:**
  - *Abyssal Trench Morph*: midnight-indigo armored scales with bright electric-cyan hydrofoil membranes.
  - *Coral-Atoll Morph*: jade-turquoise scales edged in vivid rose-coral fin trims.
- **Non-Lethal Forage & Trophy Carves:** Bonded Tempest Leviathans shed `2` **Tempest Sea-Scales** daily (`brine_shed`) when fed and groomed. Under Fang & Forge, all 4 materials (*Tempest Sea-Scale*, *Tempest Fin-Crest*, *Pressurized Brine-Gland*, *Tempest Coral-Barb*) craft directly into Monsoon Tideplate armor, the Tempest Halberd-Spear, and Tidestorm Trophy Jewels with zero dead-end items.

---

## 10. Field Notes & Cross-References

> *"When the harbor mist turns sea-green and rain begins driving sideways off a clear horizon, reef your mainsail — an Elder Tempest Leviathan is riding the squall front."* — Coastal Airship Pilot's Almanac

- **Evolution Line:** [Stage I Tide Newt](tide-newt.md) → **Stage II / Elder Tempest Leviathan**
- **Symbiotic Flora:** [Tideglass Kelp](../flora/tideglass-kelp.md)
- **World Context:** [World Lore — Resonant Microclimates](../WORLD_LORE.md) · [Weather Influence API](../../docs/specs/WEATHER_INFLUENCE_API.md)
