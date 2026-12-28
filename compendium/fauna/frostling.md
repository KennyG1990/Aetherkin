---
id: aetherkin:frostling
common_name: Frostling
binomial: Draco glacialis
family: Boreal Draconidae
stage: Stage I (Glacier Drakeling)
affinity: Zephyr / Glacial
habitat_tier: Surface
tameable: true
rideable: false
status: Live Prototype
---

# Frostling (*Draco glacialis*)

> *A plump snow-maned glacier drakeling trotting over wind-scoured moraines, trailing a crisp eddy of sparkling rime frost wherever it plays.*

## Infobox

| Field | Value |
|---|---|
| **Mod ID** | `aetherkin:frostling` |
| **Scientific Name** | *Draco glacialis* |
| **Family & Stage** | Boreal Draconidae — Stage I (Glacier Drakeling) |
| **Resonance Affinity** | Zephyr / Glacial |
| **Role** | Cold-Weather Juvenile Companion & Stage I Frost-Dragon Starter |
| **Size & Weight Range** | Starts at `~0.78–1.06` blocks (`0.85×–1.15×`, `10–24 kg`) and matures up to `~1.14` blocks (`1.24×`, `30 kg`) · Compact Juvenile Stage (`indeterminate: false`) |
| **Vitality** | `18` HP · Fall Damage Multiplier `1.0` |
| **Atlas Core Physics** | `AetherFlightMode.Terrestrial` (`16 kg` dry base mass; true deck weight & gravity) |
| **Microclimate Forcing** | Localized `blizzard` frost flurry (`11.0` block base radius, `-8.5°C` chill, `3.2 b/s` wind, `0.42` precip) via `AetherWeatherManager` |
| **Procedural Rig** | `AetherRigProfile.Frostling()` — terrain-slope pitch alignment, fluttering wing-bud springs, frost antler-bud bob, and 2-link icy tail sway |
| **Spawn Climate** | `-28°C` to `2°C` · Rain `0.12–1.0` (Alpine Tundra, Snowfields & Frozen Highlands) |
| **Natural Density** | Worldgen `0.032` tries/chunk · Group `1.2 ± 1` · Runtime max `4` (chance `0.003`) |
| **Activity Peak** | All-Day (energetic across polar twilight and crisp winter noon) |
| **Diet** | Cold-water fish, raw meat, and alpine berries (`meat`, `poultry`, `redmeat`, `fish`, `berry`) |
| **Taming Requirement** | Approach gently, hand-feed to `40` Trust, then attune with a **Copper or Brass Resonance Prism** |
| **Ascension Line** | **Frostling** (Stage I) → [Boreal Dragon](boreal-dragon.md) (Stage II / Indeterminate Elder — via **Tideglass Sky-Harness**) |
| **Implementation Status** | **Live Prototype** (spawns naturally & verified in VS `1.22.8` with weather flurry, 6-mood vocalizations, `fleeentity` AI & Fang & Forge support) |

---

## 1. Overview & Field Identification

The **Frostling** is an endearing, frost-maned juvenile dragon whose pale glacial-blue scales blend into packed alpine snowdrifts until its icy dorsal ridge catches winter sunlight.

- **Silhouette & Coloration:** Compact ice-blue and silver-scaled drake body collared in a thick, fluffy **snow-white neck mane ruff**, big expressive **glowing sky-blue round eyes** (`"glow": 235`), stubby translucent **pale-cyan antler buds** (`"glow": 215`), small folded crystalline **wing buds** (`"glow": 175`), dark slate fore/hind claws, and a curled frosty-spined tail tipped in bright cyan ice (`"glow": 220`).
- **Vocalizations & Ambient Tells:** Part of the `boreal-draconidae` 6-mood vocalization family (`basePitch: 1.20` juvenile pitch) — lets out bright resonant dragon chirps that prompt nearby adult [Boreal Dragons](boreal-dragon.md) to answer back across snowy valleys, while shedding faint swirling frost crystals (`-8.5°C` local chill flurry).
- **Lookalikes:** Unmistakably four-legged and draconic with a snowy mane ruff compared to the feathered flying [Rime Owlet](rime-owlet.md).

---

## 2. Lore & Ecological Origins

High in Vintage Story's sub-zero alpine basins where winter wind cuts straight off glacial cirques (see [World Lore — Section 8: Resonant Microclimates](../WORLD_LORE.md)), **Boreal Draconidae** hatch with nascent endothermic chill-glands that rapidly condense ambient moisture into delicate frost flurries around their dens.

Although a Frostling's miniature wing buds are far too small for sustained flight, its thick snow-mane collar and high-fat diet allow it to thrive in temperatures down to `-28°C`. Highland herders consider a Frostling curled inside a leeward snowbank a reliable warning that an adult Boreal Dragon is patrolling the peaks overhead.

---

## 3. Anatomy, Motion & Behavior

Built on a 27-cuboid native quadruped drakeling rig driven by `AetherProceduralRig`:

- **Anatomical Adaptations:** Insulating snowy mane ruff (`SnowManeRuff`), articulated juvenile wing buds (`WingL/R_Inner`), frost-quartz antler stubs (`AntlerL`, `AntlerR`), and a 2-segment counter-balancing icy tail (`Tail1`, `Tail2`).
- **Wild Routine & Tactical Evasion AI:** Runs live **`fleeentity`** tactical evasion (`seekingRange: 8`, `movespeed: 0.03`, `maxGeneration: 1`) against sprinting players, wolves, bears, and hyenas, plus `fleeondamage` if struck. When unthreatened, it trots playfully over snowfields (`wander` speed `0.007`) and curls up warmly in `sit` crouches.
- **Readable Body Language (Live Procedural Rig):**
  - **Wing-Bud & Antler Springs:** Wing buds flutter excitedly while sprinting or playing; antler stubs bob gently with breathing and gaze turns.
  - **Slope-Aligned Stride:** Pitches smoothly up and down icy scree slopes (`SampleHalfLength: 0.42`).
- **Temperament:** Cautious and skittish in the wild (`generation < 2`), turning deeply loyal and affectionate once bonded (`generation = 2` turns off fleeing from its partner).

---

## 4. Habitat & Natural Spawning

Synced directly to `assets/aetherkin/entities/frostling.json`:

- **Terrain & Cover:** Surface cold-biome spawner (`tryOnlySurface: true`, `insideBlockCodes`: `game:air`, `game:snowlayer-*`, `game:tallgrass-*`, `game:flower-*`).
- **Climate Window:** Deep alpine frost and snowy highlands (`-28°C` to `2°C`, rainfall `0.12–1.0`).
- **Social Structure:** Frequently hatches alongside a patrolling adult [Boreal Dragon](boreal-dragon.md) (`companions` pairing) or roams in sibling pairs (`TriesPerChunk: 0.032`, `groupSize: 1.2 ± 1`, runtime cap `4`).

---

## 5. Ecology, Diet & Food Web

- **Wild Diet:** Cold-weather carnivore & alpine forager consuming raw venison, poultry, cold-water fish, and frost-sweetened berries (`dietKeywords: ["meat", "poultry", "redmeat", "fish", "berry"]`).
- **Symbiotic Flora:** Shelters in snow-dusted [Cloudspire Reed](../flora/cloudspire-reed.md) hollows where alpine wind eddies trap dry nesting stalks.
- **Ecological Role:** Juvenile glacial predator whose miniature chill flurries keep alpine snow-packs firm around mountain nesting ledges.

---

## 6. Taming & Resonance Bonding

- **Preparation:** Pack `2–3` cuts of raw meat, cold-water fish, or tundra berries plus a crafted **Copper or Brass Resonance Prism** (a physical quartz-cored acoustic tuning instrument — zero player magic).
- **Approach & Trust Protocol:**
  1. Wild Frostlings startle easily (`fleeentity`, range `8` blocks) — approach calmly with weapons sheathed or intercept while it rests.
  2. Hand-feed fish, meat, or alpine berries (`+22` Trust per feeding; `2` feedings reach the `40` Trust threshold).
  3. Interact with your **Resonance Prism** to form the bond (`generation = 2`, disabling skittish fleeing).
- **What Breaks Trust:** Sprinting blindly into its den, striking it (triggers `fleeondamage`), or provoking its parent Boreal Dragon.
- **Bond Confirmation:** Bright frost-cyan sparkles swirl with a happy juvenile dragon chirp; sneak + right-click toggles Follow/Stay.

---

## 7. Breeding, Rearing & Ascension

- **Courtship & Pairing:** Bonded adult [Boreal Dragons](boreal-dragon.md) court with resonant alpine duets (`mating` vocalization mood) and raise frost-hardy clutches in sheltered glacier scrapes.
- **Juvenile Rearing:** Regular feeding fuels dynamic growth up to `1.24×` scale (`~1.14` blocks) and keeps satiety high.
- **Ascension Protocol (Live In-Game):**
  - Interact with a **bonded Frostling** while holding a crafted leather-and-brass **Tideglass Sky-Harness** (`aetherkin:skyharness`).
  - The catalyst is consumed cleanly as your Frostling ascends directly into a full-grown, rideable bonded [Boreal Dragon](boreal-dragon.md)!

---

## 8. Partner Utility, Riding & Combat

- **Exploration & Mobility:** Too compact to ride (`rideable: false`), but a bonded Frostling faithfully trots beside northern expeditions as a bright snow-lit companion.
- **Homestead & Crafting Utility:** Once bonded and fed (`satiety ≥ 40%`), empty-hand interaction once per day ethically collects `2` shed **Boreal Frost-Scales** (`perkKind: "frost_shed"`, `aetherkin:boreal-frostscale`).
- **Combat Profile:** Fragile juvenile (`18` HP) built for evasion (`fleeentity`) and Ascension rather than frontline combat.

---

## 9. Rare Morphs, Seasonal Variations & Ethical Forage

- **Coat & Glow Morphs *(Planned)*:**
  - *Glacier-Glass Morph* (below `-22°C` peaks): pale translucent cerulean scales with bright white-cyan mane fluff.
  - *Permafrost Slate Morph*: darker blue-gray scales framing a thick cream neck ruff.
- **Non-Lethal Forage & Fang & Forge Drops:** Daily grooming yields shed Boreal Frost-Scales without harm. Under Fang & Forge, wild Frostlings yield only common frost-scales (`aetherkin:boreal-frostscale`) and small claws (`aetherkin:boreal-frostclaw`) — never rare cryo-glands or trophy glacier horns.

---

## 10. Field Notes & Cross-References

> *"Thought the snowdrift by my sluice box was shifting in the wind until two sky-blue eyes blinked open and sniffed the smoked trout in my pocket. Raised him through the thaw, strapped on a Tideglass Sky-Harness in autumn, and never hiked a mountain pass on foot again."* — Highland Explorer T. Nyström

- **Evolution Line:** **Stage I Frostling** → [Stage II Boreal Dragon](boreal-dragon.md)
- **Symbiotic Flora:** [Cloudspire Reed](../flora/cloudspire-reed.md)
- **World Context:** [World Lore — Resonant Microclimates](../WORLD_LORE.md)
