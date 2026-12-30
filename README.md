<div align="center">

# AETHERKIN

### Original fantasy companions, Resonance Prism bonding, and rideable sky-mounts.<br>Grounded in Vintage Story's geology, seasons, twilight skies — and optionally plugged into **Kin & Craft**.

![Aetherkin Hero Banner](docs/media/aetherkin-banner.jpg)

**[Download 0.10.0-rc.1](https://github.com/KennyG1990/Aetherkin/releases/tag/v0.10.0-rc.1)** · **[Page on the mod site](https://mods.vintagestory.at/aetherkin)** · **[Install](#download-and-first-steps)** · **[Bestiary & Flora Wiki](https://github.com/KennyG1990/Aetherkin/wiki)** · **[World Lore](https://github.com/KennyG1990/Aetherkin/wiki/World-Lore)** · **[Kin & Craft Bridge](https://github.com/KennyG1990/Aetherkin/wiki/Society-Integration)** · **[33 Creatures](#live-creatures-33-species--16-families--ancient-mountain-coiler)** · **[Build from source](#build--play)**

</div>

---

Every creature and plant in **Aetherkin** belongs to a shared ecological web shaped by **Latent Temporal Resonance** — never random spawns, never modern Pokéballs, and never stiff floating statues.

<p align="center">
  <img src="docs/media/aetherkin-emblem.png" alt="Aetherkin Mod Emblem" width="260" />
</p>

## Download and first steps

**Newest version: [0.10.0-rc.1](https://github.com/KennyG1990/Aetherkin/releases/tag/v0.10.0-rc.1)**, a candidate for trying out. Its page lists what is new, what is mended and what is still broken.

**What it needs**
- Vintage Story **1.22.8**, on the server and on the computer of every player. Nothing older has been tested.
- No other mod. **Kin & Craft** is optional: with it the creatures live in the same society as the villagers.

**Install**
1. Make a copy of your world if you already have one.
2. Download [`aetherkin_0.10.0-rc.1.zip`](https://github.com/KennyG1990/Aetherkin/releases/download/v0.10.0-rc.1/aetherkin_0.10.0-rc.1.zip). Do not unpack it.
3. Start the game, choose **Mod Manager**, then **Open Mods Folder**, and put the file in there. Take out an older Aetherkin.
4. Start the game again. Aetherkin is in the list of the Mod Manager now. On a server the same file goes into its `Mods` folder as well.

**Your first creature**
1. Open the handbook with `H` and look up a creature near you. Its page says where it lives, what it eats and when it is awake.
2. Hold its food and come close, sneaking if it is shy. Right-click to feed it. With each meal it trusts you more.
3. Make a **Copper Resonance Prism** from 2 copper ingots, clear quartz, beeswax and a hammer. Large grown creatures need the brass one.
4. When it trusts you enough, right-click it with the prism. It is yours, and you keep the prism.

A world made with 0.9.0-rc.1 opens as it is.

## Live Creatures (33 Species · 16 Families + Ancient Mountain-Coiler)

All thirty-three creatures (16 Stage I juveniles, 16 Stage II adults, plus the colossal Stage III **Sovereign Wyrm**, including 11 rideable flying mounts + 3 armored heavy land mounts) use native Vintage Story `1.22` cuboid JSON shapes, painterly `128×128` pixel atlases, native per-face `"glow"` bioluminescence, **localized creature weather-forcing (blizzards, sandstorms, coastal monsoon squalls, dense peat bog-mists, thunderstorms, volcanic heatwaves)**, **dynamic per-entity size variance & indeterminate elder growth**, **live species diets, hand-feeding, Resonance Prism bonding, Stage I → II Ascension, tactical combat & natural creature elemental retaliation, and daily ethical perks**, **natural worldgen + runtime + family companion spawning** (zero spawn commands), and tailored 5-layer `AetherProceduralRig` profiles:

| Family | Stage I (Juvenile) | Stage II (Adult) | Stage III / Colossus | Affinity | Role |
|---|---|---|---|---|---|
| **Zephyr Lungidae** | [Cloudling](https://github.com/KennyG1990/Aetherkin/wiki/Cloudling) | [Aurelung](https://github.com/KennyG1990/Aetherkin/wiki/Aurelung) *(indeterminate → 3.8×)* | **[Sovereign Wyrm](https://github.com/KennyG1990/Aetherkin/wiki/Sovereign-Wyrm)** *(2.2×–6.5× · up to ~49 blocks!)* | Zephyr / Storm | **Mountain-Coiler Sky Colossus & Rideable Dragon** |
| **Temporal Vulpinidae** | [Glimmerkit](https://github.com/KennyG1990/Aetherkin/wiki/Glimmerkit) | [Chronofox](https://github.com/KennyG1990/Aetherkin/wiki/Chronofox) | — | Temporal / Quartz | Twilight scout & rift-calm partner |
| **Quartz Draconidae** | [Quartz Hatchling](https://github.com/KennyG1990/Aetherkin/wiki/Quartz-Hatchling) | [Prism Wyvern](https://github.com/KennyG1990/Aetherkin/wiki/Prism-Wyvern) *(indeterminate → 2.8×)* | — | Temporal / Quartz | **Rideable crystalline wyvern** |
| **Zephyr Mobulidae** | [Drift Ray](https://github.com/KennyG1990/Aetherkin/wiki/Drift-Ray) | [Galewing Manta](https://github.com/KennyG1990/Aetherkin/wiki/Galewing-Manta) | — | Zephyr / Coastal | **Rideable cargo sky-manta** |
| **Sylvan Saturniidae** | [Silkgrub](https://github.com/KennyG1990/Aetherkin/wiki/Silkgrub) | [Lumenmoth](https://github.com/KennyG1990/Aetherkin/wiki/Lumenmoth) | — | Lumen / Sylvan | **Rideable canopy glider** |
| **Pyroclastic Draconidae** | [Cinder Newt](https://github.com/KennyG1990/Aetherkin/wiki/Cinder-Newt) | [Kiln Drake](https://github.com/KennyG1990/Aetherkin/wiki/Kiln-Drake) *(indeterminate → 2.4×)* | — | Pyroclastic / Kiln | **Rideable armored forge-drake** |
| **Haline Canidae** | [Kelp Pup](https://github.com/KennyG1990/Aetherkin/wiki/Kelp-Pup) | [Tidehound](https://github.com/KennyG1990/Aetherkin/wiki/Tidehound) | — | Tidal / Haline | Amphibious coastal tracker |
| **Sylvan Testudinidae** | [Pebble Shell](https://github.com/KennyG1990/Aetherkin/wiki/Pebble-Shell) | [Mossback](https://github.com/KennyG1990/Aetherkin/wiki/Mossback) *(indeterminate → 1.95×)* | — | Lumen / Sylvan | Living-garden pack tortoise |
| **Glacial Strigidae** | [Rime Owlet](https://github.com/KennyG1990/Aetherkin/wiki/Rime-Owlet) | [Glacier Strigid](https://github.com/KennyG1990/Aetherkin/wiki/Glacier-Strigid) *(indeterminate → 2.20×)* | — | Zephyr / Glacial | **Rideable alpine frost-owl griffin** |
| **Cavern Manidae** | [Geode Kit](https://github.com/KennyG1990/Aetherkin/wiki/Geode-Kit) | [Quartzback](https://github.com/KennyG1990/Aetherkin/wiki/Quartzback) *(indeterminate → 2.30×)* | — | Temporal / Karst | **Rideable subterranean armored pangolin** |
| **Boreal Draconidae** | [Frostling](https://github.com/KennyG1990/Aetherkin/wiki/Frostling) | [Boreal Dragon](https://github.com/KennyG1990/Aetherkin/wiki/Boreal-Dragon) *(indeterminate → 4.00×)* | — | Zephyr / Glacial | **Rideable frost dragon & alpine blizzard-maker** |
| **Sirocco Draconidae** | [Dune Skink](https://github.com/KennyG1990/Aetherkin/wiki/Dune-Skink) | [Sirocco Drake](https://github.com/KennyG1990/Aetherkin/wiki/Sirocco-Drake) *(indeterminate → 3.20×)* | — | Pyroclastic / Zephyr | **Rideable sun-sail desert dragon & sandstorm-maker** |
| **Maelstrom Draconidae** | [Tide Newt](https://github.com/KennyG1990/Aetherkin/wiki/Tide-Newt) | [Tempest Leviathan](https://github.com/KennyG1990/Aetherkin/wiki/Tempest-Leviathan) *(indeterminate → 4.20×)* | — | Tidal / Zephyr | **Rideable monsoon sea-dragon & coastal squall-maker** |
| **Fen Basiliscidae** | [Mireling](https://github.com/KennyG1990/Aetherkin/wiki/Mireling) | [Bogstalker](https://github.com/KennyG1990/Aetherkin/wiki/Bogstalker) *(indeterminate → 2.80×)* | — | Lumen / Sylvan | **Rideable amphibious fen basilisk & bog-mist maker** |
| **Caldera Draconidae** | [Cinder Whelp](https://github.com/KennyG1990/Aetherkin/wiki/Cinder-Whelp) | [Pyroclast Wyvern](https://github.com/KennyG1990/Aetherkin/wiki/Pyroclast-Wyvern) *(indeterminate → 4.00×)* | — | Pyroclastic / Kiln | **Rideable volcanic wyvern & caldera heatwave-maker** |
| **Sylvan Cervidraconidae** | [Bramble Kit](https://github.com/KennyG1990/Aetherkin/wiki/Bramble-Kit) | [Canopy Stag-Drake](https://github.com/KennyG1990/Aetherkin/wiki/Canopy-Stag-Drake) *(indeterminate → 3.20×)* | — | Lumen / Sylvan | **Rideable old-growth antlered canopy glider-mount** |

### Live In-Game & Studio Showcases

| Sovereign Wyrm Coiling Above Mountain Peak (VS 1.22 Natural Spawn) | Procedurally Grown 14-Segment 8-Legged Great Elder (3.91× Live!) |
|---|---|
| ![Sovereign Wyrm in-game](docs/media/ingame-sovereignwyrm.png) | ![Great Elder Sovereign Wyrm 8 legs](docs/media/ingame-elder-sovereignwyrm.png) |
| Stage II Adults & Sky Mounts (Twilight Glow) | Stage I Juveniles (Twilight Glow) |
| ![Stage II Twilight Bioluminescence](docs/media/render-wave2-twilight.png) | ![Stage I Juveniles Twilight](docs/media/render-juveniles-twilight.png) |
| Wave 3 Alpine Tundra — Glacier Strigid & Rime Owlet | Wave 3 Limestone Caverns — Quartzback & Geode Kit |
| ![Wave 3 Tundra Concept](docs/media/concept-wave3-tundra.jpg) | ![Wave 3 Cavern Concept](docs/media/concept-wave3-cavern.jpg) |
| Glacier Strigid (3D Studio Render) | Quartzback (3D Studio Render) |
| ![Glacier Strigid Render](docs/media/render-glacierstrigid.png) | ![Quartzback Render](docs/media/render-quartzback.png) |
| Wave 4 Alpine Blizzard — Boreal Dragon & Frostling | Wave 4 Arid Sandstorm — Sirocco Drake & Dune Skink |
| ![Wave 4 Boreal Frost Dragon Concept](docs/media/concept-wave4-frost.jpg) | ![Wave 4 Sirocco Desert Dragon Concept](docs/media/concept-wave4-desert.jpg) |
| Boreal Dragon (3D Studio Render) | Sirocco Drake (3D Studio Render) |
| ![Boreal Dragon Render](docs/media/render-borealdragon.png) | ![Sirocco Drake Render](docs/media/render-siroccodrake.png) |
| Frostling & Dune Skink (Wave 4 Twilight Glow) | Wave 3 Alpine & Cavern (Twilight Glow) |
| ![Wave 4 Twilight Glow](docs/media/render-wave4-twilight.png) | ![Wave 3 Twilight Glow](docs/media/render-wave3-twilight.png) |
| Wave 5 Coastal Monsoon — Tempest Leviathan & Tide Newt | Wave 5 Misty Peat Bog — Bogstalker & Mireling |
| ![Wave 5 Coastal Ocean Concept](docs/media/concept-wave5-ocean.jpg) | ![Wave 5 Peat Bog Concept](docs/media/concept-wave5-bog.jpg) |
| Tempest Leviathan (3D Studio Render) | Bogstalker (3D Studio Render) |
| ![Tempest Leviathan Render](docs/media/render-tempestleviathan.png) | ![Bogstalker Render](docs/media/render-bogstalker.png) |
| Tide Newt & Mireling (Wave 5 Twilight Glow) | Tide Newt (3D Studio Render) |
| ![Wave 5 Twilight Glow](docs/media/render-wave5-twilight.png) | ![Tide Newt Render](docs/media/render-tidenewt.png) |
| Wave 6 Volcanic Caldera — Pyroclast Wyvern & Cinder Whelp | Wave 6 Old-Growth Redwood — Canopy Stag-Drake & Bramble Kit |
| ![Wave 6 Pyroclast Wyvern Concept](docs/media/concept-wave6-pyroclast.jpg) | ![Wave 6 Canopy Stag-Drake Concept](docs/media/concept-wave6-canopy.jpg) |
| Pyroclast Wyvern (3D Studio Render) | Canopy Stag-Drake (3D Studio Render) |
| ![Pyroclast Wyvern Render](docs/media/render-pyroclastwyvern.png) | ![Canopy Stag-Drake Render](docs/media/render-canopystag.png) |
| Wave 6 Twilight Glow (Pyroclast Wyvern, Canopy Stag-Drake & Juveniles) | |
| ![Wave 6 Twilight Glow](docs/media/render-wave6-twilight.png) | |

| Aurelung (Natural Sky Spawn) | Prism Wyvern (Soaring in Rain) | Lumenmoth (Canopy Glider) |
|---|---|---|
| ![Aurelung in-game](docs/media/ingame-aurelung.png) | ![Prism Wyvern in-game](docs/media/ingame-prismwyvern.png) | ![Lumenmoth in-game](docs/media/ingame-lumenmoth.png) |
| Chronofox (Natural Meadow) | Tidehound (Woodland Clearing) | Mossback (Forest Pond) |
| ![Chronofox in-game](docs/media/ingame-chronofox.png) | ![Tidehound in-game](docs/media/ingame-tidehound.png) | ![Mossback in-game](docs/media/ingame-mossback.png) |

---

## Dynamic Growth, Live Diets & Interactive Gameplay

- **Localized Creature Weather-Forcing & Zero-DLL Weather Bus (`src/AetherWeather.cs`):** Elemental & apex Aetherkin physically reshape local microclimates — **Boreal Dragons** drive freezing `-24.0°C` alpine **blizzards**, **Pyroclast Wyverns** radiate searing `+22.0°C` volcanic **heatwaves** (`+1.8 b/s` updraft, `0.62` ash haze), **Sirocco Drakes** spin dry `+17.5°C` badlands **sandstorms** with `+1.3 b/s` thermal updrafts, **Tempest Leviathans** sweep `-4.5°C` coastal **monsoon squalls** (`11.0 b/s` wind, `+1.2 b/s` updraft, `0.88` rain, `0.22` lightning), **Bogstalkers** blanket wetlands in dense `0.86`-fog **peat bog-mists** (`-2.5°C`), **Sovereign Wyrms** amplify **thunderstorms**, and **Kiln Drakes** radiate dry `+19.0°C` **heatwaves**. Weather zones feed directly into `AetherAtmosphere.SampleAt` (densifying cold air for stronger lift & adding real swirling crosswinds), safely affect unshielded player body temperature (mitigated by Boreal/Glacier/Pyroclast/Canopy/Tempest/Bogveil/Sirocco/Ursine hunter armor), and publish zero-DLL snapshots on `ObjectCache["aetherkin.weather.influences"]`, `aetherkin.weather.sample`, and per-entity `aetherWeather*` attributes. See [`docs/specs/WEATHER_INFLUENCE_API.md`](docs/specs/WEATHER_INFLUENCE_API.md).
- **Atlas Core Physics-Respecting Flight (`src/AetherAtmosphere.cs` + `src/AetherAtlasBridge.cs`):** Every flying creature earns its lift under real gravity ($g = 9.81\text{ m/s}^2$), altitude-thinning air (`25 m/block` lapse), wind & true airspeed (`StiffWind = 15.0 b/s`), real rider & armor payload mass, and **Atlas Core's** top-of-world warm thermal inversion ceiling (`y > MapSizeY - 56`) — with zero player magic and an optional zero-DLL bridge to `atlasphysics` for moving airship decks and real biological hull mass:
  - **Class I — Aerodynamic Winged Flyers** (*Pyroclast Wyvern, Canopy Stag-Drake, Tempest Leviathan, Boreal Dragon, Sirocco Drake, Prism Wyvern, Glacier Strigid, Galewing Manta, Lumenmoth*): wing area, aspect-ratio glide vs. stall speed, powered flapping stamina, orographic mountain ridge updrafts, storm crosswind buffeting, and **Fang & Forge** wing-shred gravity drops. In the wild they travel at 4 to 7 blocks a second, above the speed at which their wings begin to carry them: they glide, beat their wings to climb, bank from place to place within 56 blocks of where they live, and hover only when they stop. In a storm stronger than their fastest flight they come down, fold their wings and wait. Over open water they find no place to land and are carried off.
  - **Class II — Wingless Sky Dragons** (*Cloudling → Aurelung → Sovereign Wyrm*): **Archimedes-Assisted Serpentine Aero-Swimming** via hollow quartz-lattice bones, segmented internal **Zephyr Swim-Bladders** (symbiotic $\text{H}_2$ offsetting `82%–92%` of dry weight), *Chrysopelea* flattened lifting-body ribs & **Storm-Crest Fin** S-wave thrust, cold alpine air advantage, venting dives, and bladder-vent grounding.
  - **Known gap:** the wing areas and gas volumes in the calculation are larger than those of the models. The models or the weights have to change to match.
- **6-Mood Social Vocalizations & Kin Call-and-Response (`src/AetherVocalizer.cs`):** All 16 creature families express distinct species-authentic voices across **6 moods** (`angry`, `sad`, `happy`, `mating` courtship duets, `random` ambient chatter, and kin `contact` calls), with nearby same-family creatures answering back organically within `28` blocks and dynamic pitch scaling from bright juvenile chirps to deep colossal Elder rumbles.
- **Dynamic Sizes & Procedural Elder Morphology (`src/AetherGrowth.cs` + `src/AetherElderMorphology.cs`):** Every creature rolls a distinct genetic size and grows over time and feedings. Great Draconids (`Sovereign Wyrm`, `Pyroclast Wyvern`, `Canopy Stag-Drake`, `Tempest Leviathan`, `Boreal Dragon`, `Sirocco Drake`, `Aurelung`, `Prism Wyvern`, `Kiln Drake`), `Bogstalker`, and `Mossback` exhibit **Indeterminate Resonant Growth** AND **live procedural 3D morphology mutations** via VS `1.22` per-entity `OnTesselation` (zero Harmony) — growing extra articulated spine segments (`10 → 16`), sprouting extra leg pairs (`4 → 6 → 8 → 12` legs on ancient Sovereign Wyrms, `6` pillar legs on Elder Kiln Drakes & Mossbacks), branching frost-crystal, obsidian anvil-horn, royal amber antler, sea-crown, reed-antler & dragon antler crowns, hydrofoil & volcanic wing-spurs, triple-flail molten mace tails & triple-vane rudder flukes, double marsh-lantern throat sacs, solar dorsal sail-crests, saddle-clear magma chimneys, and living shell groves. See [`docs/specs/ELDER_MORPHOLOGY.md`](docs/specs/ELDER_MORPHOLOGY.md).
- **Diet-Aware Hand-Feeding, Bonding & Live Ascension (`src/AetherEcology.cs`):**
  - Hover over any Aetherkin to inspect its **Size Tier & block length**, **Diet & Satiety**, **Trust / Bond owner**, and live **Activity**.
  - Right-click with a species' favorite foods to feed, build Trust, and fuel growth. A wild flyer within 24 blocks comes down to whoever holds out its food and hovers within reach; a bonded one comes only to its owner.
  - Attune with a **Copper or Brass Resonance Prism** once trusted (`Sneak + Right-Click` toggles Follow/Stay); use a species' crafted Ascension catalyst (**Temporal Brass Collar** or **Tideglass Sky-Harness**, consumed on Ascension) on a bonded Stage I juvenile to trigger live **Stage I → Stage II Ascension**.
  - About once a day a fed creature of yours has a gift for you: right-click it with an empty hand, or sneak and right-click if you can ride it. A Chronofox calms your temporal stability. Others give a scale, a tuft or a few coals of their own.
- **Live Symbiotic Flora in Worldgen (`worldgen/blockpatches/aetherflora.json`):** All **5 luminous symbiotic plants** (*Aetherbloom*, submerged *Tideglass Kelp* using `JSONAndWater`, *Canopy Glowmoss*, *Cinderwort*, *Cloudspire Reed*) spawn naturally in matching climates, grow from seed to seed, harvest into botanical items, grant a **`+32` Symbiotic Flora Resonance Trust bonus** when hand-fed, and craft Resonance Prisms, Sky-Harnesses, and Resonant Nesting Beds.
- **Player Breeding, Persistent Clutch Eggs & Coat Morph Genetics (`src/AetherBreeding.cs`):** Feeding well-fed bonded same-species adults within `14` blocks triggers courtship (`mating` duet vocalizations) and lays a persistent **`aetherkin:aetheregg-{affinity}`** Clutch Egg across all 16 families (incubating at `2×` speed atop a crafted **`aetherkin:nestbed`**, surviving world save/reload and block pickup, and hatching into a bonded `Gen+1` Stage I juvenile with heritable rare **Coat Morphs** — *Melanistic Obsidian*, *Gilded Sovereign*, *Frostfire Iridescent*, *Verdant Canopy*, *Celestial Quartz* — preserved through Stage II Ascension!).
- **Plants that live:** each of the five grows from a sprout to a ripe plant, is male or female, blooms, sets seed and rests in winter. Wind, rain, water and creatures such as the Lumenmoth carry the pollen, or you do it by hand. Kelp grows up to ten blocks high, reed up to five, and an old Aetherbloom opens a blossom three blocks wide. Sow them on soil that suits them, cut them and they grow again, or dig them out and set them elsewhere.
- **In-game handbook:** press **`H`** and search for "Aetherkin". 42 pages on every creature and plant, on taming, riding and breeding, linked with each other. The numbers come straight from the game files (`tools/creature_facts.py`).

---

## Fang & Forge Monster Hunter Plug-In Integration

**Aetherkin** pairs natively with **[Fang & Forge](https://github.com/KennyG1990/FangAndForge)** (`fangforge`) with **zero compile-time DLL dependency** in either direction:

- **Automatic Pack Discovery (`assets/aetherkin/config/fangforge/packs/*.json`):** Registers all **33 Aetherkin species** into Fang & Forge's `IHarvestableDrops` Crown-size carving engine (including **103 distinct creature materials**, 6-pull Elder Dragon carving for Ancient Mountain-Coiler Sovereign Wyrms scaled directly by `aetherScale`, Wave 3's **Glacier Down Mantle**, **Quartzback Bastion**, **Glacier Strigid Lance-Spear**, and **Quartzback Cleaver-Falx**, Wave 4's **Boreal Frostguard**, **Sirocco Sunscale**, **Boreal Frost-Falx**, **Sirocco Sand-Lance**, and **Glacier-Fang** & **Sirocco-Sun Trophy Jewels**, Wave 5's **Monsoon Tideplate**, **Bogveil Scale**, **Tempest Halberd-Spear**, **Mire Cleaver-Falx**, and **Tidestorm** & **Bog-Lantern Trophy Jewels**, plus Wave 6's **Pyroclast Basaltplate**, **Sylvan Canopy-Guard**, **Pyroclast Caldera-Maul**, **Canopy Antler-Lance**, and **Caldera-Break** & **Sylvan-Heart Trophy Jewels**).
- **Standalone-Safe Conditional Patches (`assets/aetherkin/patches/fangforge-compat.json`):** Activates knife carving, Rank I–IV weapon upgrades, and Lv 1–5 Armor Sphere upgrades automatically when `fangforge` is installed (`0` warnings when running Aetherkin alone!).
- **Phase 1 Creature Gear & Zero-DLL Bridge (`src/AetherFangForgeBridge.cs`):** Ships **Sovereign Stormguard** armor (with live 2pc/3pc bonuses), **Chrono-Edge Falx** (restores temporal stability on kill), **Sovereign Storm-Glaive**, and species-authentic daily ethical sheds for bonded companions.
- **Full Hunting & Craft Specification:** Browse [`docs/specs/hunting-craft/INDEX.md`](docs/specs/hunting-craft/INDEX.md) for creature materials, armor sets, physical weapon upgrade lines, Trophy Jewels, resonant architectural suites, creature elemental attacks, and explosive hunter ordnance (strictly zero player magic).

---

## Kin & Craft + Society Sim Plug-In Integration

**Aetherkin** runs 100% standalone, and **automatically plugs into [Kin & Craft](https://github.com/KennyG1990/kin-and-craft) + Society Sim** whenever both mods are enabled (zero hard DLL dependency):

- **Linked Mods Registration (`config/villagerlink.json`):** Appears natively on Kin & Craft's Linked Mods UI and obeys its admin on/off switch (`villagers.off`).
- **New Villager Profession — Prism Wright (`config/villagertrades/prismwright.json`):** Society Sim villagers adopt the **Prism Wright** trade (`skill: glass`), crafting real **Copper & Brass Resonance Prisms**, **Temporal Brass Collars**, and **Tideglass Sky-Harnesses** in village workshops, stocking town chests, and remembering their craft in Society Sim conversations.
- **Two-Way Society Sim Ecological Behavior Bus (`src/AetherSocietyBridge.cs`):** Publishes live creature actor state (`aetherkin.society.actors` — scale, diet, satiety, energy, activity) and regional Prism Wright demand (`aetherkin.society.demand`), receives external directives (`aetherkin:society-directive` / `aetherkin.society.directives`), and steers village-coupled ecological behaviors (`coil_peak` around distant mountain summits for Sovereign Wyrms, dusk `visit_village_hearth` for friendly companions, outer-glade `forage` for hungry herbivores, and roof-clearing `patrol_perimeter` for sky-mounts).

Read the full integration specification on the **[Society Integration Wiki Page](https://github.com/KennyG1990/Aetherkin/wiki/Society-Integration)**.

---

## Procedural Animation (`src/AetherProceduralRig.cs`)

A reusable rig, without Harmony, that adds motion on top of each creature's clips every rendered frame, for all 33 species:

1. **Smooth clips:** the shape files hold a few drawn poses. The mod puts curves through them when a shape loads, so a leg or wing slows down before it turns round.
2. **No jumps between clips:** every fade starts gently, a new gait takes over the stride of the one before it, and a creature that grows a new shape goes on moving as it was.
3. **Pace from the body:** steps per second follow from leg length and speed, as measured on real animals. Short legs run quickly and long legs swing slowly.
4. **Movement from physics:** creatures brace when they stop, push off when they start, lean into turns, look ahead, flare to brake in the air and beat their wings harder when the air asks for more.
5. **Trailing parts:** tails, whiskers, antennae, ears and lanterns follow on springs.
6. **Slopes and stairs:** the body follows the line through the steps, so it climbs evenly, and each foot looks for a step it can reach.

**Feet that stand (`src/AetherGait.cs`):** a foot stays where it was put down until its turn comes, then lifts, swings and lands where the body will be. Hip, knee and ankle are worked out from that in every frame. How long a foot stands, and when a walk becomes a trot and a gallop, follows from speed, gravity and the length of the leg. A sitting creature rests on its belly or rump, and tails bend up before they go into the ground.

Before a step a foot goes up first and forward then, and it comes down behind an edge. A creature that turns on the spot steps round with two feet at a time. Still open: on a full stair a foot can dip into the edge of a step for a moment, and small creatures that run over steps move their legs too hurriedly.

`tools/motion` plays the clips of every species on the game's own animator, without starting the game. It starts, stops, hits, grows and kills each creature, on even and uneven frames, and fails when a bone jumps or when a wing, leg, neck or tail comes off the body. It also walks each land creature over stairs, a hill, half blocks and along an edge, and turns it on the spot. It lets each wild flyer fly for ten minutes over hills in calm air, wind and storm, and lets it come to somebody who holds out its food (`Motion.dll . flight` runs only this part). It checks that every bite and every breath is announced and lands when it is seen, and that a blow pushes the body away from where it came from (`Motion.dll . fight`). It drops creatures off a ledge, lays dead ones on slopes and lets somebody ride one (`Motion.dll . places`), and it lets each land creature swim (`Motion.dll . water`). It measures how far feet slide, how often they are in the ground, how fast a leg turns, how much the body tips and jolts, and how dead bodies lie on the ground:

```powershell
dotnet build tools/motion -c Release
dotnet tools/motion/bin/Release/net10.0/Motion.dll .
```

**Plants in water (`src/AetherFlow.cs`):** the kelp has its own movement on the graphics card. The root holds, the swell runs up the stem, and a bed moves like one field. `tools/shader` has the graphics driver translate the game's shaders with these lines in them, without starting the game.

---

## Bestiary & Flora Encyclopedia (GitHub Wiki)

Browse the encyclopedia on the **[Aetherkin GitHub Wiki](https://github.com/KennyG1990/Aetherkin/wiki)** (mirrored from [`compendium/`](compendium/INDEX.md)):

- **[Home](https://github.com/KennyG1990/Aetherkin/wiki/Home)** · **[Living with creatures](https://github.com/KennyG1990/Aetherkin/wiki/Living-With-Creatures)** · **[The world of the Aetherkin](https://github.com/KennyG1990/Aetherkin/wiki/World-Lore)** · **[Creatures and Kin & Craft](https://github.com/KennyG1990/Aetherkin/wiki/Society-Integration)**
- **33 creatures**
- **5 plants** ([Aetherbloom](https://github.com/KennyG1990/Aetherkin/wiki/Aetherbloom), [Tideglass Kelp](https://github.com/KennyG1990/Aetherkin/wiki/Tideglass-Kelp), [Canopy Glowmoss](https://github.com/KennyG1990/Aetherkin/wiki/Canopy-Glowmoss), [Cinderwort](https://github.com/KennyG1990/Aetherkin/wiki/Cinderwort), [Cloudspire Reed](https://github.com/KennyG1990/Aetherkin/wiki/Cloudspire-Reed))

---

## Build & Play

Only for work on the mod itself. To play, take the [download](#download-and-first-steps).

```powershell
# Build dist/aetherkin_<version>.zip. Copy that file into the Mods folder of the game yourself
python tools/package.py

# Regenerate cuboid shapes, painterly atlases & item icons (Waves 1–5)
python tools/build_creatures.py
python tools/creatures_wave3.py
python tools/creatures_wave4.py
python tools/creatures_wave5.py

# Sync compendium/ -> cloned Aetherkin.wiki repository
python tools/sync_wiki.py path/to/Aetherkin.wiki
```

The source folder itself runs in VS Live only. The plain game compiles source mods without the .NET parts Aetherkin needs, so it takes the archive.

### Flying & Rideable Mount Controls (Sovereign Wyrm · Pyroclast Wyvern · Canopy Stag-Drake · Tempest Leviathan · Boreal Dragon · Sirocco Drake · Aurelung · Prism Wyvern · Galewing Manta · Lumenmoth · Glacier Strigid · Quartzback · Bogstalker)
- **Bond First:** Feed favorite foods to build Trust, then attune a Resonance Prism to bond before riding.
- **Mount / Dismount:** Right-click your bonded mount to ride · `Shift` to dismount cleanly · `Sneak + Right-Click` while on foot for daily ethical shed / Follow toggle.
- **Steer:** `W / A / S / D` (`Sprint` for `1.45×` boost)
- **Altitude (Sky-Mounts):** `Space` to ascend · `Ctrl` to descend

---

## Direction & Tracking

- [North Star](docs/NORTH-STAR.md) — Product vision, design pillars, non-goals, and roadmap milestones.
- Work tracking lives on the repository's linked GitHub Project board (`.github/agent-board.json`).
