---
id: aetherkin:tidenewt
common_name: Tide Newt
binomial: Maelstromdraco littoralis (juvenile)
family: Maelstrom Draconidae
stage: Stage I (Amphibious Coastal Juvenile)
affinity: Tidal / Zephyr
habitat_tier: Coastal
tameable: true
rideable: false
status: Live Prototype
---

# Tide Newt (*Maelstromdraco littoralis*, juvenile)

> *Flashing coral-pink external gill fronds through salt-spray tidepools, this agile sea-teal drakeling skims wet coastal rocks on the scent of storm fish and kelp.*

## Infobox

| Field | Value |
|---|---|
| **Mod ID** | `aetherkin:tidenewt` |
| **Scientific Name** | *Maelstromdraco littoralis* (Stage I juvenile) |
| **Family & Stage** | Maelstrom Draconidae — Stage I Juvenile (Amphibious Coastal Drakeling) |
| **Resonance Affinity** | Tidal / Zephyr |
| **Role** | Amphibious Coastal Companion & Direct Ascension Juvenile for the [Tempest Leviathan](tempest-leviathan.md) |
| **Size & Weight Range** | Starts at `~0.73–0.99` blocks (`0.85×–1.15×`, `9.4–22.3 kg`) and matures smoothly up to `~1.07` blocks (`1.24×`, `27.7 kg`) prior to Ascension |
| **Vitality** | `16` HP · Skittish amphibious coastal wildlife |
| **Atlas Core Physics** | Class III `Terrestrial` (`15 kg` dry base mass, `scale^2.85`) — true deck weight aboard Atlas Core watercraft & airships |
| **Microclimate Forcing** | Localized damp sea-spray **`squall`** (`10.0` block base radius, `-1.5°C` chill, `2.6 b/s` sea breeze, `+0.2 b/s` updraft, `0.35` spray, `0.24` mist, `0.0` lightning) via `AetherWeatherManager` |
| **Procedural Rig** | `AetherRigProfile.TideNewt()` — terrain-slope alignment, spine turn bending, breathing cycle, 2-link tail spring & gaze tracking (`10` blocks) |
| **Spawn Climate** | `2°C` to `30°C` · Rain `0.35–1.0` (Stormy Coasts, Sea Cliffs, Kelp Shores & Estuaries) |
| **Natural Density** | Worldgen `0.032` tries/chunk · `groupSize 1.2 ± 1` · Runtime max `4` (chance `0.003`) · Also spawns as companion to wild [Tempest Leviathans](tempest-leviathan.md) |
| **Activity Peak** | All-Day (active along surf zones and tidepools through rain and sunshine) |
| **Diet** | Raw fish, kelp/seaweed, coastal meat & berries (`fish`, `meat`, `redmeat`, `seaweed`, `kelp`, `berry`) |
| **Taming Requirement** | Hand-feed to `40` Trust + **Copper Resonance Prism** (`aetherkin:resonanceprism-copper`) |
| **Ascension Line** | **Tide Newt** (Stage I) → [Tempest Leviathan](tempest-leviathan.md) (Stage II / Indeterminate Elder) via **Tideglass Sky-Harness** (`aetherkin:skyharness`) |
| **Implementation Status** | **Live Prototype** (spawns naturally & verified in VS `1.22.8` with live bonding, Ascension, 6-mood vocalizations, coastal spray microclimate & Fang & Forge drops) |

---

## 1. Overview & Field Identification

The **Tide Newt** is the nimble, curious Stage I juvenile of the oceanic **Maelstrom Draconidae** lineage — instantly recognizable along rainy coastlines and tidepools by its glowing sea-aqua dorsal crest and bright coral-pink gill fans.

- **Silhouette & Coloration:** Sleek deep sea-teal scales patterned with lighter foam-speckled markings along the flanks and silver-white belly, wide luminous cyan eyes (`"glow": 235`), paired **glowing coral-pink external gill fronds** (`"glow": 215`) fanning behind the cheeks, translucent pale-aqua dorsal fins (`"glow": 190–210`), dark webbed coastal feet, and a paddle-tipped aqua tail (`"glow": 220`).
- **Vocalizations & Ambient Tells:** Bright, higher-pitched `maelstrom-draconidae` juvenile calls (`basePitch: 0.80` + `+0.42` juvenile offset, audible up to `36` blocks) that elicit deep answering calls from nearby adult [Tempest Leviathans](tempest-leviathan.md); trailed by faint glowing sea-spray droplets.
- **Lookalikes:** Distinct from the canine [Kelp Pup](kelp-pup.md) by its lizard-like webbed stance, glowing aqua dorsal fin-crest, and coral cheek gills, and from the mossy swamp [Mireling](mireling.md) by its cool ocean-teal palette and absence of reed antlers.

---

## 2. Lore & Ecological Origins

Before developing the sweeping hydrofoil wing membranes of an adult [Tempest Leviathan](tempest-leviathan.md), young **Tide Newts** spend their first seasons darting between basalt sea stacks, salt marshes, and offshore [Tideglass Kelp](../flora/tideglass-kelp.md) beds. Their feathery coral gill fronds absorb dissolved sea salts and ionized ocean spray directly from the surf, building the internal brine-pressure sacs they will later rely on as oceanic apex flyers.

Coastal sailors welcome the sight of Tide Newts sunning on wet breakwater stones — their faint sea-mist eddy signals sheltered fishing shoals, though wise captains also scan the storm clouds overhead for a watchful parent Leviathan.

---

## 3. Anatomy, Motion & Behavior

Built on a 24-cuboid amphibious drakeling model with 6 animations (`idle`, `walk`, `run`, `sit`, `hurt`, `die`) and `AetherRigProfile.TideNewt()`:

- **Skittish Coastal Reflex (`fleeentity`):** Wild juveniles (`maxGeneration: 1`) dart briskly away (`movespeed: 0.032`) from players, wolves, bears, and hyenas, slipping easily between shoreline water and wet stone (no panicked `getoutofwater` loop). Once bonded (`generation >= 2`), they grow bold and stay calmly beside their partner.
- **Sea-Spray Microclimate (`AetherWeatherManager`):** Generates a gentle `10.0`-block localized coastal mist eddy (`-1.5°C`, `2.6 b/s` breeze, `+0.2 b/s` updraft, `0.35` spray, `0.24` mist).
- **Procedural Body Language:** Tracks approaching travelers within `10` blocks with head-turn gaze lock, curves smoothly along uneven beach rock, and waves its 2-link paddle tail while trotting or curling into a seated rest.

---

## 4. Habitat & Natural Spawning

Synced directly to `assets/aetherkin/entities/tidenewt.json`:

- **Terrain & Cover:** Rainy coastlines, tidepools, rocky beaches, and sea-cliff meadows (`tryOnlySurface: true`, `insideBlockCodes`: `game:air`, `game:water-*`, `game:tallgrass-*`, `game:flower-*`).
- **Climate Window:** Cool-to-warm humid maritime climates (`2°C` to `30°C`, rainfall `0.35–1.0`).
- **Social Structure:** Small coastal broods (`TriesPerChunk: 0.032`, `groupSize: 1.2 ± 1`, runtime cap `4`) and companion spawns alongside wild [Tempest Leviathans](tempest-leviathan.md).

---

## 5. Ecology, Diet & Food Web

- **Wild Diet:** Opportunistic coastal omnivore (`fish`, `meat`, `redmeat`, `seaweed`, `kelp`, `berry`), foraging washed-up fish, shore crabs, and buoyant [Tideglass Kelp](../flora/tideglass-kelp.md) fronds.
- **Symbiotic Flora:** Thrives beside [Tideglass Kelp](../flora/tideglass-kelp.md) shelves whose salt-rich fronds supply minerals for its coral gill-barbs.
- **Ecological Role:** Indicator species of healthy coastal ecosystems and prey for land carnivores until it ascends into an aerial apex predator.

---

## 6. Taming & Resonance Bonding

- **Preparation:** Bring `2–3` portions of raw fish, kelp, or raw meat plus a crafted **Copper Resonance Prism** (`aetherkin:resonanceprism-copper`).
- **Approach & Trust Protocol:**
  1. Walk calmly along the shoreline with raw fish or kelp in hand — avoid sprinting directly into wild broods.
  2. Hand-feed (`+22` Trust per feeding) until Trust reaches `40/100`.
  3. Attune with your **Copper Resonance Prism** to establish the bond (`generation = 2`).
- **Bond Confirmation:** Aqua-cyan sparkles flash with a cheerful juvenile trill; `Sneak + Right-Click` toggles Follow/Stay or collects daily shed sea-scales.

---

## 7. Breeding, Rearing & Ascension

- **Stage I → Stage II Ascension:** Once bonded to a Tide Newt, apply a crafted **Tideglass Sky-Harness** (`aetherkin:skyharness`, consumed on use) to trigger live Ascension into a fully loyal, rideable [Tempest Leviathan](tempest-leviathan.md) (`100` Trust, `generation >= 2`)!
- **Pre-Ascension Growth:** Feeding steadily grows a Tide Newt up to `1.24×` (`~1.07` blocks), strengthening its bond before Ascension.

---

## 8. Partner Utility, Riding & Combat

- **Coastal Companion:** Too small to ride, but an agile coastal scout that happily traverses shallow water and rocky beaches alongside a bonded traveler, sharing `2` **Tempest Sea-Scales** daily (`brine_shed`) when well-fed.
- **Combat & Materials (Fang & Forge):** `16` HP non-aggressive juvenile (`1` carve pull). Under Fang & Forge, yields *Tempest Sea-Scale* (`1–2`, `100%`) and *Tempest Coral-Barb* (`1`, `45%`) — both used directly in **Monsoon Tideplate** armor and the **Tempest Halberd-Spear** (strictly physical hunter gear, zero player magic).

---

## 9. Rare Morphs, Seasonal Variations & Ethical Forage

- **Coat & Glow Morphs *(Planned)*:**
  - *Reef-Tide Morph*: vivid crimson-coral gill fronds over pale turquoise surf scales.
  - *Storm-Slate Morph*: deep midnight-teal back with bright electric-aqua tail fin.
- **Non-Lethal Forage:** Well-fed bonded Tide Newts shed `2` iridescent **Tempest Sea-Scales** per day (`brine_shed`) without ever needing to hunt them.

---

## 10. Field Notes & Cross-References

> *"Offer a Tide Newt fresh salt-herring at low tide and it will paddle straight onto your boot, gills flaring pink like sea-anemones — the gentlest way in the world to raise a monsoon dragon."* — Harbor Naturalist's Log

- **Evolution Line:** **Stage I Tide Newt** → [Stage II / Elder Tempest Leviathan](tempest-leviathan.md)
- **Symbiotic Flora:** [Tideglass Kelp](../flora/tideglass-kelp.md)
- **World Context:** [World Lore — Resonant Microclimates](../WORLD_LORE.md) · [Weather Influence API](../../docs/specs/WEATHER_INFLUENCE_API.md)
