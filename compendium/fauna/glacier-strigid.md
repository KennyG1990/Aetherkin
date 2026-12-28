---
id: aetherkin:glacierstrigid
common_name: Glacier Strigid
binomial: Bubo crystallinus
family: Glacial Strigidae
stage: Stage II (Horned Frost-Owl Griffin)
affinity: Zephyr / Glacial-Quartz
habitat_tier: Sky
tameable: true
rideable: true
status: Live Prototype
---

# Glacier Strigid (*Bubo crystallinus*)

> *Sweeping frost-quartz pinions slicing cleanly through mountain gales, crowned in crystalline antlers and silent as falling snow.*

## Infobox

| Field | Value |
|---|---|
| **Mod ID** | `aetherkin:glacierstrigid` |
| **Scientific Name** | *Bubo crystallinus* |
| **Family & Stage** | Glacial Strigidae — Stage II (Horned Frost-Owl Griffin) |
| **Resonance Affinity** | Zephyr / Glacial-Quartz |
| **Role** | Rideable Alpine Sky-Mount, Cold-Weather Scout & Trophy Sky-Hunter |
| **Size & Weight Range** | Starts at `~2.73–3.83` blocks (`0.94×–1.32×`, `162–448 kg`) and **grows with age up to `~6.38` blocks** (`2.20×`, `2,075 kg`) · **Indeterminate Elder Growth** (`indeterminate: true`) |
| **Vitality** | `58` HP · Fall Damage Multiplier `0.0` |
| **Procedural Rig** | `AetherRigProfile.GlacierStrigid()` — 3-joint aerodynamic wing banking & `AirbrakeFlare` stall cup, owl gaze-lock head swivel, antler-tuft springs, and 2-link fanned tail stabilizer |
| **Spawn Climate** | `-38°C` to `8°C` · Rain `0.15–1.0` (Alpine Tundra, Glaciers & High Boreal Peaks) |
| **Natural Density** | Worldgen `0.032` tries/chunk · Solitary (`groupSize 1`, companions: `rimeowlet`) · Runtime max `4` (chance `0.003`) |
| **Activity Peak** | Crepuscular (hunts at alpine dawn and dusk; soars high ridge thermals by day) |
| **Diet** | Wild poultry, venison/red meat, cold-water fish, and alpine berries (`meat`, `poultry`, `redmeat`, `fish`, `berry`) |
| **Taming Requirement** | Hand-feed to `80` Trust + **Brass Resonance Prism** (wild Strigids are strictly unrideable until bonded!), or ascend a bonded [Rime Owlet](rime-owlet.md) |
| **Ascension Line** | [Rime Owlet](rime-owlet.md) (Stage I) → **Glacier Strigid** (Stage II / Indeterminate Elder) |
| **Implementation Status** | **Live Prototype** (spawns naturally & verified in VS `1.22.8` with full `AetherProceduralRig`, bonding-gated flight & Fang & Forge pack) |

---

## 1. Overview & Field Identification

The **Glacier Strigid** is a commanding, broad-winged horned frost-owl griffin built to rule sub-zero mountain ranges and boreal valleys.

- **Silhouette & Coloration:** Broad snow-white feathered torso and fluffy chest ruff, barred glacial-slate wing coverts, sweeping translucent **frost-quartz primary wing blades** (`"glow": 185–225`), twin branched **crystalline ice-antlers** curving back from its owl brow (`"glow": 205–225`), hooked obsidian raptor beak and heavy fore-talons, snowy lynx-like padded hind haunches, glowing ice-blue round owl eyes (`"glow": 235`), and a triple-bladed frosted tail fan.
- **Vocalizations & Ambient Tells:** Flies on whisper-quiet feathered downstrokes while trailing delicate frost-crystal motes across twilight ridges, and communicates across all 6 `glacial-strigidae` social moods — deep resonant alpine owl hoots (`random`), warm soft chittering hoots (`happy`), piercing raptor-owl shrieks with icy feather-clacks (`angry`), plaintive descending winter calls (`sad`), twin-note twilight courtship duets (`mating`), and `contact` call-and-response exchanges with nearby [Rime Owlets](rime-owlet.md).
- **Lookalikes:** Unmistakably avian and fur-plumaged compared to scaled [Prism Wyverns](prism-wyvern.md) or serpentine [Aurelungs](aurelung.md); its branched white-blue antlers and wide owl facial disc stand out instantly against dark spruce canopies and snowfields.

---

## 2. Lore & Ecological Origins

Glacier Strigids evolved across Vintage Story's oldest glacial belts where fierce katabatic winds meet exposed crystalline quartz veins (see [World Lore — Atmospheric Flight Physics](../WORLD_LORE.md#5-atmospheric-flight-physics--why-wingless-dragons-can-fly)). Over generations, their wing primaries and cranial ear-tufts mineralized into razor-light translucent ice-quartz plates forming high-aspect aerodynamic soaring wings (`AerodynamicWing`: $S = 46.0\text{ m}^2$, $AR = 7.6$, `155 kg` base dry mass, low stall speed `v_stall ≈ 4.83 b/s` wild / `5.89 b/s` mounted; cruise `9.8 b/s`). Low induced drag lets a Strigid lock its wings into an outstretched dihedral and ride alpine **orographic ridge updrafts** almost effortlessly — and because cold tundra air is significantly denser than warm lowlands ($\rho \propto 1/T$), Glacier Strigids achieve their highest takeoff lift and heaviest rider-armor payload margin right across sub-zero mountain ranges. Like all true aerodynamic flyers, they share **Atlas Core's** warm top-of-world inversion ceiling (`y > MapSizeY - 56`), experience real true-airspeed wind effects (headwinds grant instant ridge liftoff), dip out of stalls if pushed nose-high while exhausted, and physically lose lift to glide or crash under gravity if their `wings` zone is shredded in a **Fang & Forge** hunt (`S_eff → 0.45 S`). Meanwhile, specialized thoracic **Crystalline Chill-Glands** regulate sub-zero condensation along their feathers — enabling natural freezing downdrafts when defending alpine nests against wolves and bears.

Highland mountaineers revere both bonded Strigid mounts and the physical craft forged from shed or hunted alpine parts: thick down-lined **Glacier Down Mantle** winter coats and long-reach **Glacier Strigid Lance-Spears** balanced for bitter mountain hunts.

---

## 3. Anatomy, Motion & Behavior

Built on a 55-cuboid native griffin rig powered by `AetherProceduralRig` and `EntityBehaviorAetherFlight`:

- **Anatomical Adaptations:** Three-joint articulated feathered wings (`WingL/R_Inner` → `Mid` → `Tip`), sturdy stitched travel saddle mounting point (`Rider` AP), hooked raptor fore-talons for grasping craggy cliffs, broad snow-shoe lynx hind paws, and an armored crystalline brow-crest (`EarL`, `EarR` antlers).
- **Wild Routine:** Patrols `~5.2` blocks above snow-covered ridges and alpine passes (`wildGlideSpeed: 0.052`), often accompanied by a [Rime Owlet](rime-owlet.md) fledgling. Indeterminate Elders reaching `2.2×` scale effortlessly command high summit thermals.
- **Readable Body Language (Live Procedural Rig):**
  - **Banking & Airbrake Wing Flare:** Rolls cleanly up to `34°` into alpine turns and cups all three wing joints forward during `AirbrakeFlare` decelerations.
  - **Predator Gaze Tracking:** Locks its horned owl head on passing travelers or predators up to `16` blocks away with crisp neck stabilization.
- **Temperament:** Proud and watchful in the wild — never permits strangers to climb onto its back until trust is painstakingly earned.

---

## 4. Habitat & Natural Spawning

Synced directly to `assets/aetherkin/entities/glacierstrigid.json`:

- **Terrain & Cover:** Open sky above snowy highlands, tundra plateaus, and cold alpine clearings (`tryOnlySurface: true`, `habitat: "Air"`, `insideBlockCodes`: `game:air`, `game:snowlayer-*`, `game:tallgrass-*`, `game:flower-*`).
- **Climate Window:** Strictly cold climates (`-38°C` to `8°C`, rainfall `0.15–1.0`), anchoring the arctic/alpine tier of Aetherkin's ecosystem.
- **Social Structure:** Solitary apex sky-hunters (`TriesPerChunk: 0.032`, `groupSize: 1`, runtime cap `4`) frequently paired with a Stage I [Rime Owlet](rime-owlet.md) companion.

---

## 5. Ecology, Diet & Food Web

- **Wild Diet:** Cold-weather carnivore & alpine omnivore (`meat`, `poultry`, `redmeat`, `fish`, `berry`), swooping on tundra hares, mountain grouse, cold-stream fish, and frost-ripened berries.
- **Symbiotic Flora:** Nests near wind-hardy [Cloudspire Reed](../flora/cloudspire-reed.md) ridges where updrafts stay consistent year-round.
- **Ecological Role:** Alpine apex sky-predator keeping highland wolf packs and surface drifters away from summit passes.

---

## 6. Taming & Resonance Bonding

Wild Glacier Strigids spawn **untamed** (`rideable` sits strictly behind `aetherecology` with no wild `tamed` flag), so mounting requires genuine bonding:

- **Preparation:** Bring `4` cuts of poultry, venison, or cold-water fish and a crafted **Brass Resonance Prism** (`aetherkin:resonanceprism-brass`) — Copper Prisms cannot hold a full adult Strigid's resonance.
- **Approach & Trust Protocol:**
  1. Locate a wild Glacier Strigid gliding low over tundra flats at dawn or twilight.
  2. Hand-feed meat or fish repeatedly (`+22` Trust per feeding) until Trust reaches `80/100`.
  3. Present your **Brass Resonance Prism** to seal the bond (`tamed = true`, `generation = 2`).
- **What Breaks Trust:** Firing arrows or throwing spears at the Strigid or harming its accompanying Rime Owlet.
- **Bond Confirmation:** Bright frost-cyan sparkles burst around the griffin with a clear harmonic chime; you may now mount its saddle or sneak + right-click to toggle Follow/Stay.

---

## 7. Breeding, Rearing & Ascension

- **Courtship & Pairing:** Two bonded Glacier Strigids fed ample poultry and fish on a high-altitude nest raise hardy [Rime Owlets](rime-owlet.md).
- **Direct Ascension Alternative:** Raising and bonding a wild [Rime Owlet](rime-owlet.md) (`40` Trust) and equipping it with a crafted leather **Sky-Harness** (`aetherkin:skyharness`) is often faster and safer than hand-feeding a soaring wild adult.
- **Indeterminate Elder Growth:** Bonded and wild Glacier Strigids continue growing steadily with age and feeding (`+0.22/year`, `+0.022/feeding`) up to `2.20×` scale (`~6.38` blocks), turning ancient alpine specimens into prized **Silver Crown** (`≥ 1.55×`) and **Gold Crown** (`≥ 1.95×`) sky-monarchs.

---

## 8. Partner Utility, Riding & Combat

- **Exploration & Mobility (Bonded Sky-Mount):**
  - Fast, responsive alpine flyer (`cruiseSpeed: 0.33`, `ascendSpeed: 0.17`, `descendSpeed: 0.15`, zero fall damage).
  - Standard flight controls: **WASD** steers along rider view, **Space** climbs, **Ctrl** descends (**Shift** dismounts cleanly), **Sprint** surges forward across mountain passes.
- **Physical Forged Gear (Fang & Forge + Standalone — Zero Player Magic):**
  - **Glacier Down Mantle Armor** (`aetherkin:armor-{head,body,legs}-strigid`): Tier 3 agile mountain fur/down armor delivering **`+3.5°C` warmth per piece** (`+10.5°C` full set!). With Fang & Forge: 2pc *Alpine Stride* (`+7%` walk speed, `+12%` ranged damage), 3pc *Glacial Down Insulation* (`+15%` ranged / `+12%` melee damage + physical blizzard body-temperature insulation).
  - **Glacier Strigid Lance-Spear** (`aetherkin:spear-strigid`): `4.1`-block reach physical piercing polearm forged from antler-crest, talons, and hardened wood (Rank I–IV upgradable in Fang & Forge, `+25%` damage vs wolves, bears, hyenas & drifters).
  - **Glacier Strigid Crest-Lantern** (`aetherkin:wave3trophy-strigidlantern`): carved timber-and-frost-crystal trophy lantern block emitting crisp pale-blue light (`lightHsv: [34, 4, 15]`).
- **Combat Profile & Hunting Weaknesses (Fang & Forge):** `58` HP agile aerial quarry. Breakable zones: `head` (guaranteed *Strigid Antler-Crest Crown*), `wings` (grounds flyer via Wing-Shred + bonus down-plumes & chill-glands), `tail`, `limbs` (*Rime-Hooked Talons*). Weak to `pierce` and `fire`.

---

## 9. Rare Morphs, Seasonal Variations & Ethical Forage

- **Coat & Glow Morphs *(Planned)*:**
  - *Aurora-Tipped Morph* (far northern peaks): pale mint-cyan wing blades shifting faintly violet at the antler tips.
  - *Charcoal-Barred Boreal Morph*: dark slate-gray mantle feathers contrasting sharply against glowing ice-blue eyes.
- **Non-Lethal Forage & Trophy Carves:** Bonded Strigids share daily molted materials (`wind_gift`) via empty-hand interaction when fed. When hunted under Fang & Forge, all 4 materials — *Glacial Down-Plume* (`strigid-plume`), *Rime-Hooked Talon* (`strigid-talon`), *Crystalline Chill-Gland* (`strigid-frostgland`), and Crown-stamped *Strigid Antler-Crest Crown* (`strigid-crestcrown`) — feed directly into crafting the armor, spear, and lantern with zero wasted drops.

---

## 10. Field Notes & Cross-References

> *"A bear-hide coat keeps the frost off your chest, but a full Glacier Down Mantle lets you walk straight through a January whiteout without feeling your fingers stiffen — and if you're lucky enough to ride a bonded Strigid above the peaks, the whole winter range opens below you."* — Northern Hunter Guild Ledger

- **Evolution Line:** [Stage I Rime Owlet](rime-owlet.md) → **Stage II Glacier Strigid**
- **Symbiotic Flora:** [Cloudspire Reed](../flora/cloudspire-reed.md)
- **World Context:** [World Lore — The Resonance Awakening](../WORLD_LORE.md)
