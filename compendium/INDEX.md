# The Aetherkin Natural History & Resonance Compendium

> *A living field encyclopedia of the resonant fauna, luminous flora, and ecological webs of the Vintage Story frontier.*

Unlike isolated monster packs, every creature and plant in **Aetherkin** belongs to a shared geological and seasonal ecosystem shaped by **Latent Temporal Resonance**. Every entry in this Compendium follows a strict standardized schema so players, breeders, herbalists, and modders can look up exact climate ranges, diets, behavioral tells, taming rituals, breeding cycles, Ascension catalysts, and plant synergies without guesswork.

---

## Foundations & Templates

| Document | Purpose |
|---|---|
| [World Lore — The Resonance Awakening](WORLD_LORE.md) | Why Aetherkin fauna and resonant flora exist within Vintage Story's geology, seasons, and temporal mechanics; the Five Resonance Affinities, Resonance Prisms & Ascension Catalysts. |
| [Standard Fauna Entry Template](templates/FAUNA_TEMPLATE.md) | Mandatory Wikipedia-style schema (YAML frontmatter + Infobox + 10 standardized sections) for every creature species and stage. |
| [Standard Flora Entry Template](templates/FLORA_TEMPLATE.md) | Mandatory botanical schema (YAML frontmatter + Infobox + 8 standardized sections) for every resonant plant, moss, reed, and marine flora. |

---

## Fauna Registry (Bestiary — 9 Live Species)

All nine flagship creatures are built with native Vintage Story `1.22` cuboid JSON shapes, painterly `128×128` atlases, emissive `"glow"` bioluminescence, natural worldgen & runtime spawning, and the 5-layer `AetherProceduralRig`:

| Common Name | Mod ID | Binomial | Stage | Affinity | Habitat | Role | Entry |
|---|---|---|---|---|---|---|---|
| **Glimmerkit** | `aetherkin:glimmerkit` | *Vulpes temporalis* (juv.) | Stage I | Temporal / Quartz | Surface | Starter companion | [glimmerkit.md](fauna/glimmerkit.md) |
| **Chronofox** | `aetherkin:chronofox` | *Vulpes temporalis* | Stage II | Temporal / Quartz | Surface | Twilight scout & rift-calm partner | [chronofox.md](fauna/chronofox.md) |
| **Galewing Manta** | `aetherkin:galewingmanta` | *Mobula aetheria* | Stage II | Zephyr / Barometric | Sky | Rideable cargo sky-mount | [galewing-manta.md](fauna/galewing-manta.md) |
| **Aurelung** | `aetherkin:aurelung` | *Draco nimbus* | Stage II | Zephyr / Storm | Sky | Rideable apex Eastern sky-serpent | [aurelung.md](fauna/aurelung.md) |
| **Prism Wyvern** | `aetherkin:prismwyvern` | *Draco crystallinus* | Stage II | Temporal / Quartz | Sky | Rideable crystalline wyvern | [prism-wyvern.md](fauna/prism-wyvern.md) |
| **Lumenmoth** | `aetherkin:lumenmoth` | *Phalaena lucerna* | Stage II | Lumen / Sylvan | Canopy / Sky | Rideable gentle canopy glider | [lumenmoth.md](fauna/lumenmoth.md) |
| **Kiln Drake** | `aetherkin:kilndrake` | *Salamandra fornax* | Stage II | Pyroclastic / Kiln | Surface | Heavy armored forge-drake guard | [kiln-drake.md](fauna/kiln-drake.md) |
| **Tidehound** | `aetherkin:tidehound` | *Canis pelagius* | Stage II | Tidal / Haline | Coastal | Amphibious coastal tracker | [tidehound.md](fauna/tidehound.md) |
| **Mossback** | `aetherkin:mossback` | *Testudo sylvestris* | Stage II | Lumen / Sylvan | Surface | Living-garden pack tortoise | [mossback.md](fauna/mossback.md) |

---

## Flora Registry (Herbarium — All 5 Resonance Affinities)

| Common Name | Mod ID | Binomial | Affinity | Primary Biome | Key Fauna Synergies | Entry |
|---|---|---|---|---|---|---|
| **Aetherbloom** | `aetherkin:aetherbloom` | *Crystallanthus vesperis* | Temporal / Quartz | Quartz-rich temperate clearings | Glimmerkit, Chronofox, Prism Wyvern | [aetherbloom.md](flora/aetherbloom.md) |
| **Tideglass Kelp** | `aetherkin:tideglasskelp` | *Laminaria vitrea* | Zephyr / Tidal | Cold-to-temperate coastal shelves | Galewing Manta, Tidehound, Aurelung | [tideglass-kelp.md](flora/tideglass-kelp.md) |
| **Canopy Glowmoss** | `aetherkin:canopyglowmoss` | *Bryum lucens* | Lumen / Sylvan | Old-growth damp woodlands & peat | Lumenmoth, Mossback | [canopy-glowmoss.md](flora/canopy-glowmoss.md) |
| **Cinderwort** | `aetherkin:cinderwort` | *Ignisflora basaltica* | Pyroclastic / Kiln | Basalt scree, warm ridges & hearths | Kiln Drake | [cinderwort.md](flora/cinderwort.md) |
| **Cloudspire Reed** | `aetherkin:cloudspirereed` | *Ventusgramen altum* | Zephyr / Storm | Windy alpine passes & highland crests | Aurelung, Galewing Manta, Prism Wyvern | [cloudspire-reed.md](flora/cloudspire-reed.md) |

---

## The Five Ecological Webs at a Glance

- **Temporal / Quartz Meadows & Ridges:** Clear quartz feeds [Aetherbloom](flora/aetherbloom.md) → twilight nectar sustains [Glimmerkits](fauna/glimmerkit.md), [Chronofoxes](fauna/chronofox.md), and soaring [Prism Wyverns](fauna/prism-wyvern.md).
- **Zephyr / Storm Highlands & Coasts:** Singing [Cloudspire Reeds](flora/cloudspire-reed.md) summon high-altitude [Aurelungs](fauna/aurelung.md), while buoyant coastal [Tideglass Kelp](flora/tideglass-kelp.md) draws gliding [Galewing Mantas](fauna/galewing-manta.md) down from ridge thermals.
- **Lumen / Sylvan Old-Growth Canopies:** Shaded [Canopy Glowmoss](flora/canopy-glowmoss.md) nourishes hovering [Lumenmoths](fauna/lumenmoth.md) overhead and grows directly atop the living carapaces of wandering [Mossbacks](fauna/mossback.md).
- **Pyroclastic / Kiln Basalt Ridges:** Heat-loving [Cinderwort](flora/cinderwort.md) stokes the molten chest furnaces of armored [Kiln Drakes](fauna/kiln-drake.md) and flourishes beside player bloomeries.
- **Tidal / Haline Shorelines & Bays:** Saltwater beds of [Tideglass Kelp](flora/tideglass-kelp.md) feed fast amphibious [Tidehounds](fauna/tidehound.md) and waterproof their coastal courier harnesses.

---

## Authoring Rules (For Growing the Compendium)

1. **One file per entry:** Every species gets its own small Markdown file under `fauna/` or `flora/` — never merge entries into a monolithic wiki file.
2. **Strict schema fidelity:** Copy `templates/FAUNA_TEMPLATE.md` or `templates/FLORA_TEMPLATE.md` verbatim, keep the YAML frontmatter intact (for future automated Vintage Story Handbook export), and never skip the **Taming**, **Breeding / Cultivation**, or **Ecological Synergies** sections.
3. **Sync numbers to code:** Whenever an entity's climate window, health, hitbox, or rig behavior changes in `assets/aetherkin/entities/*.json` or `src/`, update the matching Compendium Infobox in the same change.
