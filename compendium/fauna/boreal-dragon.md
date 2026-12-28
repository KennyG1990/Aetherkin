---
id: aetherkin:borealdragon
common_name: Boreal Dragon
binomial: Draco glacialis
family: Boreal Draconidae
stage: Stage II (True Frost Dragon & Indeterminate Elder)
affinity: Zephyr / Glacial
habitat_tier: Sky
tameable: true
rideable: true
status: Live Prototype
---

# Boreal Dragon (*Draco glacialis*)

> *Sweeping glacial wings carving roaring whiteouts across frozen peaks, crowned in translucent frost-antlers that turn clear mountain skies into living blizzards.*

## Infobox

| Field | Value |
|---|---|
| **Mod ID** | `aetherkin:borealdragon` |
| **Scientific Name** | *Draco glacialis* |
| **Family & Stage** | Boreal Draconidae — Stage II / Indeterminate Elder (True 4-Legged Frost Dragon) |
| **Resonance Affinity** | Zephyr / Glacial |
| **Role** | Rideable Alpine Apex Sky-Mount, Localized Blizzard-Maker & Heavy Trophy Quarry |
| **Size & Weight Range** | Starts at `~4.03–5.88` blocks (`0.96×–1.40×`, `279–731 kg`) and **grows with age up to `~16.8` blocks** (`4.00×`, `10,630 kg`) · **Indeterminate Elder Morphology:** grows branching frost-crystal crown tines, glacial wing-spurs, serrated icy tail spikes & triple frost-plume tail fan |
| **Vitality** | `82` HP · Fall Damage Multiplier `0.0` |
| **Atlas Core Flight Physics** | Class I `AerodynamicWing` (`310 kg` dry base mass, `68.0 m²` wing area, AR `6.6`, `C_D0: 0.040`, `C_Lmax: 2.30`, `T/W: 2.35`, cruise `11.0 b/s`) — gains extra wing lift in the dense supercooled air of its own blizzard! |
| **Microclimate Forcing** | Localized **`blizzard`** (`30.0` block base radius up to `76` blocks on Elders/provoked, `-24.0°C` chill, `11.5 b/s` squall wind, `-1.1 b/s` downdraft, `0.92` snowfall, `0.80` fog) via `AetherWeatherManager` |
| **Procedural Rig** | `AetherRigProfile.BorealDragon()` — 3-joint aerodynamic wing banking (`32°`), `AirbrakeFlare` stall cup, cascading 4-link tail spring, frost-antler head sway & gaze lock (`20` blocks) |
| **Spawn Climate** | `-32°C` to `0°C` · Rain `0.12–1.0` (Sub-Zero Alpine Peaks, Glaciers & High Tundra) |
| **Natural Density** | Worldgen `0.024` tries/chunk · Solitary (`groupSize 1`, companions: `frostling`) · Runtime max `3` (chance `0.0025`) |
| **Activity Peak** | All-Day (soars arctic ridges and glacial summits through day and polar night) |
| **Diet** | Raw venison, poultry, cold-water fish, and clear quartz (`meat`, `poultry`, `redmeat`, `fish`, `clearquartz`) |
| **Taming Requirement** | Hand-feed to `80` Trust + **Brass Resonance Prism** (strictly unrideable while wild!), or ascend a bonded [Frostling](frostling.md) with a **Tideglass Sky-Harness** |
| **Ascension Line** | [Frostling](frostling.md) (Stage I) → **Boreal Dragon** (Stage II / Indeterminate Elder up to `4.0×`) |
| **Implementation Status** | **Live Prototype** (spawns naturally & verified in VS `1.22.8` with localized blizzards, Atlas flight physics, Elder morphology, cryogenic breath retaliation & Fang & Forge pack) |

---

## 1. Overview & Field Identification

The **Boreal Dragon** is a commanding four-legged true glacial dragon — unmistakably heralded before it even breaks through the clouds by a sudden drop in temperature, swirling snow flurries, and deep resonant roars echoing down alpine valleys.

- **Silhouette & Coloration:** Broad silver-ice and glacial slate-blue dragon scales over ivory-white armored belly scutes, sweeping three-joint **pale-blue and snow-white frosted wing membranes** (`"glow": 150–220`) armed with crystalline wrist thumb-claws, branching **translucent pale-cyan frost-crown antlers** (`"glow": 220–235`), luminous slit-pupil ice-blue eyes (`"glow": 240`), four muscular dragon legs with icy elbow spurs and dark obsidian claws, a fur-trimmed brown leather travel saddle, and a sweeping 4-segment serrated ice-spined tail.
- **Vocalizations & Ambient Tells:** Deep `boreal-draconidae` 6-mood voice (`basePitch: 0.76`, range `36` blocks) spanning booming alpine contact calls, storm-thunderous angry roars, courtship duets, and warm prism-tuned happy trills; surrounded constantly by drifting snow crystals and a live localized blizzard squall.
- **Lookalikes:** Much broader-chested, heavier-limbed, and frost-antlered than the amethyst [Prism Wyvern](prism-wyvern.md) or avian [Glacier Strigid](glacier-strigid.md), and true four-legged winged dragons unlike serpentine [Aurelungs](aurelung.md).

---

## 2. Lore & Ecological Origins

Across Vintage Story's highest snowfields and frozen granite massifs, **Boreal Draconidae** evolved colossal internal **Cryogenic Frost-Glands** capable of drawing heat out of humid mountain air (see [World Lore — Resonant Microclimates](../WORLD_LORE.md)). Physically, this endothermic chill serves a dual evolutionary purpose: it shields the dragon's own flight muscles from overheating during high-power climbs, AND it sharply increases local air density (`ρ` via the ideal-gas law in `AetherAtmosphere`), giving a massive `310+ kg` winged dragon vastly stronger lift over high-altitude peaks!

Northern hunting guilds never venture after a Boreal Dragon without thick thermal protection: unshielded travelers caught inside its blizzard zone lose body warmth rapidly, while hunters clad in forged **Boreal Frostguard** dragon-scale armor turn the dragon's own insulating hide against the sub-zero gale.

---

## 3. Anatomy, Motion & Behavior

Built on a 64-cuboid native 4-legged winged dragon rig powered by `AetherProceduralRig`, `EntityBehaviorAetherFlight`, and `AetherElderMorphology`:

- **Atlas Core Wing Aerodynamics:** Flies as a true Class I `AerodynamicWing` (`68.0 m²` wing area, AR `6.6`, cruise `11.0 b/s`), obeying real gravity, altitude air-density lapse, rider + armor payload mass, mountain ridge updrafts, and Fang & Forge wing-shred gravity drops.
- **Localized Blizzard Weather-Forcing (`AetherWeatherManager`):** Generates a live server-authoritative `blizzard` microclimate (`30` block base radius scaling with `scale^0.52` and agitation up to `76` blocks, `-24°C` temperature drop, swirling `11.5 b/s` crosswinds, snowfall particles, and safe `EntityBehaviorBodyTemperature` chill on unshielded players — mitigated up to `85%` by Boreal/Glacier/Ursine cold-weather armor!).
- **Natural Wild Elemental Retaliation (`AetherElementalAttacks`):** Strictly wild creature biology (zero player magic!) — when struck while wild, it turns and unleashes a sweeping **cryogenic frost-breath burst** (`8.5` `Frost` damage, `12.5` block range, `0.26` knockback) while escalating its blizzard squall. Bonded dragons never retaliate against their bonded partner.
- **Procedural Elder Morphology (`AetherElderMorphology`):**
  - *Tier 1 (`≥ 1.35×`):* Branched translucent frost-crown antler tines.
  - *Tier 2 (`≥ 2.00×`):* Glacial mid-wing ice-spurs and paired icy tail spikes.
  - *Tier 3 (`≥ 3.10×`, up to `4.00×`):* Ancient Blizzard Sovereign with towering dorsal glacier ridge plates and a triple frost-plume tail fan!

---

## 4. Habitat & Natural Spawning

Synced directly to `assets/aetherkin/entities/borealdragon.json`:

- **Terrain & Cover:** High-altitude open sky over frozen tundra, glaciers, and snowy mountain peaks (`tryOnlySurface: true`, `habitat: "Air"`, `insideBlockCodes`: `game:air`, `game:snowlayer-*`, `game:tallgrass-*`, `game:flower-*`).
- **Climate Window:** Strictly sub-zero alpine climates (`-32°C` to `0°C`, rainfall `0.12–1.0`).
- **Social Structure:** Solitary alpine apex sovereigns (`TriesPerChunk: 0.024`, `groupSize: 1`, runtime cap `3`) often shadowed below by a Stage I [Frostling](frostling.md) companion.

---

## 5. Ecology, Diet & Food Web

- **Wild Diet:** Apex sub-zero carnivore & mineral feeder (`meat`, `poultry`, `redmeat`, `fish`, `clearquartz`), hunting mountain goats, elk, northern bears, and swallowing clear quartz gravel to reinforce its frost-antlers.
- **Symbiotic Flora:** Patrols above high-elevation [Cloudspire Reed](../flora/cloudspire-reed.md) passes where wind updrafts meet cold glacier air.
- **Ecological Role:** Climate-shaping glacial apex predator that anchors frozen highlands and forces hunters to prepare proper winter gear.

---

## 6. Taming & Resonance Bonding

Wild Boreal Dragons spawn strictly **untamed** (`rideable` runs after `aetherecology` with no wild `tamed` flag):

- **Preparation:** Wear insulated winter gear to resist its `-24°C` blizzard chill, carry `4` cuts of raw venison, fish, or clear quartz, and bring a crafted **Brass Resonance Prism** (`aetherkin:resonanceprism-brass`).
- **Approach & Trust Protocol:**
  1. Never fire at a wild Boreal Dragon you intend to bond — striking it triggers cryogenic frost-breath retaliation and intensifies its blizzard!
  2. Hand-feed meat, fish, or clear quartz (`+22` Trust per feeding) until Trust reaches `80/100`.
  3. Attune with your **Brass Resonance Prism** to seal the bond (`tamed = true`, `generation = 2`).
- **Bond Confirmation:** Cyan frost sparkles erupt with a deep contented dragon trill; right-click to mount or sneak + right-click to harvest daily shed scales / toggle Follow.

---

## 7. Breeding, Rearing & Ascension

- **Direct Ascension Path:** Bonding a wild [Frostling](frostling.md) (`40` Trust) and outfitting it with a crafted **Tideglass Sky-Harness** (`aetherkin:skyharness`) is the safest way to raise a loyal Boreal Dragon mount.
- **Indeterminate Elder Growth:** Continues growing with age (`+0.30/year`) and feeding (`+0.028/feeding`) up to a titanic **`4.00×` scale (`~16.8` blocks)** — qualifying for **Silver Crown** (`≥ 2.00×`) and **Gold Crown** (`≥ 3.10×`) alpine hunts!

---

## 8. Partner Utility, Riding & Combat

- **Exploration & Mobility (Bonded Sky-Mount):**
  - Heavy all-weather alpine sky-mount (`cruiseSpeed: 0.35`, `ascendSpeed: 0.18`, `descendSpeed: 0.15`, zero fall damage).
  - Controls: **WASD** steers, **Space** climbs, **Ctrl** descends, **Shift** dismounts cleanly.
- **Physical Forged Hunter Gear (Fang & Forge + Standalone — Zero Player Magic):**
  - **Boreal Frostguard Armor** (`aetherkin:armor-{head,body,legs}-boreal`): Heavy Protection **Tier 4** (`0.91` relative protection, `1.7` flat DR, `1480` durability) dragon-scale winter plate with **`+4.0°C` warmth per piece** (`+12.0°C` full set!). With Fang & Forge: 2pc *Glacier Bulwark* (`+14%` melee power, `+6%` walk speed), 3pc *Boreal Blizzard Guard* (`+20%` melee, `+14%` ranged + active physical blizzard body-temperature insulation via `aetherkin:boreal_3pc`).
  - **Boreal Frost-Falx** (`aetherkin:falx-boreal`): Heavy Tier 5 serrated frost-scale falx (`5.7` base attack, `820` durability; Rank I–IV upgradable up to `8.7` dmg / Tier 6; `+28%` damage vs drifters, shivers, bowtorns & bears).
  - **Glacier-Fang Trophy Jewel** (`aetherkin:jewel-glacierfang`): Major socketable weapon jewel (`+22%` damage vs drifters, shivers, wolves & bears) crafted from Boreal Glacier Crown-Horn, Cryogenic Frost-Gland, and Clear Quartz!
- **Combat Profile & Hunting Weaknesses (Fang & Forge):** `82` HP heavy aerial boss-tier quarry (`3` carve pulls). Breakable zones: `head` (guaranteed Crown-stamped *Boreal Glacier Crown-Horn*), `wings` (grounds flyer + extra frost-scales & cryo-glands), `tail`, `limbs` (*Boreal Glacial Claws*). Weak to `fire` and `blunt` weapons.

---

## 9. Rare Morphs, Seasonal Variations & Ethical Forage

- **Coat & Glow Morphs *(Planned)*:**
  - *Whiteout Sovereign Morph*: blinding alabaster-white scales with pale sapphire frost-antlers.
  - *Deep-Glacier Cobalt Morph*: rich arctic blue scales veiled in white rime along the wing edges.
- **Non-Lethal Forage & Trophy Carves:** Bonded Boreal Dragons shed `2` **Boreal Frost-Scales** daily (`frost_shed`) when fed and groomed. Under Fang & Forge, all 4 materials (*Boreal Frost-Scale*, *Boreal Glacier Crown-Horn*, *Cryogenic Frost-Gland*, *Boreal Glacial Claw*) craft directly into Boreal Frostguard armor, the Boreal Frost-Falx, and Glacier-Fang Trophy Jewels with zero wasted items.

---

## 10. Field Notes & Cross-References

> *"When the barometer drops ten points at noon and the snow starts flying sideways uphill, don't check the calendar — look up. If there's a Boreal Dragon circling the glacier above your camp, put on your Frostguard coat and light a double fire."* — High-Pass Hunter Chronicle

- **Evolution Line:** [Stage I Frostling](frostling.md) → **Stage II / Elder Boreal Dragon**
- **Symbiotic Flora:** [Cloudspire Reed](../flora/cloudspire-reed.md)
- **World Context:** [World Lore — Resonant Microclimates](../WORLD_LORE.md) · [Weather Influence API](../../docs/specs/WEATHER_INFLUENCE_API.md)
