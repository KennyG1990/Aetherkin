# The Aetherkin Natural History & Resonance Compendium

> *A living field encyclopedia of the resonant fauna, luminous flora, and ecological webs of the Vintage Story frontier.*

Unlike isolated monster packs, every creature and plant in **Aetherkin** belongs to a shared geological and seasonal ecosystem shaped by **Latent Temporal Resonance**. Every entry in this Compendium follows a strict standardized schema so players, breeders, herbalists, and modders can look up exact climate ranges, diets, behavioral tells, taming rituals, breeding cycles, Ascension catalysts, and plant synergies without guesswork.

---

## Foundations & Templates

| Document | Purpose |
|---|---|
| [World Lore — The Resonance Awakening](WORLD_LORE.md) | Why Aetherkin fauna and resonant flora exist within Vintage Story's geology, seasons, and temporal mechanics; Resonance Prisms & Ascension Catalysts. |
| [Standard Fauna Entry Template](templates/FAUNA_TEMPLATE.md) | Mandatory Wikipedia-style schema (YAML frontmatter + Infobox + 10 standardized sections) for every creature species and stage. |
| [Standard Flora Entry Template](templates/FLORA_TEMPLATE.md) | Mandatory botanical schema (YAML frontmatter + Infobox + 8 standardized sections) for every resonant plant, fungus, and aquatic flora. |

---

## Fauna Registry (Bestiary)

### Live Prototype Species (Implemented & In-World Verified)

| Common Name | Mod ID | Binomial | Stage | Affinity | Habitat | Tame / Ride | Entry |
|---|---|---|---|---|---|---|---|
| **Glimmerkit** | `aetherkin:glimmerkit` | *Vulpes temporalis* (juv.) | Stage I (Juvenile) | Temporal / Quartz | Temperate meadows & woods | Tameable companion | [glimmerkit.md](fauna/glimmerkit.md) |
| **Chronofox** | `aetherkin:chronofox` | *Vulpes temporalis* | Stage II (Adult) | Temporal / Quartz | Temperate woodlands & clearings | Tameable partner | [chronofox.md](fauna/chronofox.md) |
| **Galewing Manta** | `aetherkin:galewingmanta` | *Mobula aetheria* | Stage II (Adult) | Zephyr / Barometric | Open valleys, cliffs & coasts (Air) | Tameable sky-mount | [galewing-manta.md](fauna/galewing-manta.md) |

### Planned Roster (Catalogued for Upcoming Compendium Volumes)

| Family | Planned Line (Stage I → II → III) | Affinity | Ecological Niche | Status |
|---|---|---|---|---|
| **Aurelung** | Cloudling → Aurelung Sky-Serpent | Zephyr / Storm | Alpine cloud-glider & two-seat wind-drake | Concept complete |
| **Prism Wyvern** | Quartz Hatchling → Prism Wyvern | Temporal / Quartz | Crystalline cavern wyvern & mineral resonator | Concept complete |
| **Kiln Drake** | Cinder Newt → Kiln Drake | Pyroclastic / Kiln | Basalt-vent forge dragon & bloomery helper | Concept complete |
| **Lumenmoth** | Silkgrub → Giant Lumenmoth | Lumen / Sylvan | Nocturnal canopy glider & lantern pollinator | Concept complete |
| **Tidehound** | Kelp Pup → Reef Tidehound | Tidal / Haline | Amphibious coastal tracker & diving mount | Concept complete |
| **Mossback** | Pebble Shell → Ancient Mossback | Lumen / Sylvan | Mobile herb-garden tortoise & slow pack beast | Concept complete |

---

## Flora Registry (Herbarium)

| Common Name | Mod ID | Binomial | Affinity | Primary Biome | Key Fauna Synergies | Entry |
|---|---|---|---|---|---|---|
| **Aetherbloom** | `aetherkin:aetherbloom` | *Crystallanthus vesperis* | Temporal / Quartz | Quartz-rich temperate clearings | Glimmerkit & Chronofox lure, Prism oil, Stage II Ascension nectar | [aetherbloom.md](flora/aetherbloom.md) |
| **Tideglass Kelp** | `aetherkin:tideglasskelp` | *Laminaria vitrea* | Zephyr / Tidal | Cold-to-temperate coastal shelves | Galewing Manta aerial forage, lure bundle, brass-lantern fuel | [tideglass-kelp.md](flora/tideglass-kelp.md) |

---

## Ecological Web at a Glance

- **Temperate Quartz Clearings:** Quartz veins feed [Aetherbloom](flora/aetherbloom.md) → Aetherbloom twilight nectar attracts wild [Glimmerkits](fauna/glimmerkit.md) and [Chronofoxes](fauna/chronofox.md) → distilled Aetherbloom oil tunes the Temporal Resonance Prism used to bond and ascend a Glimmerkit into a Chronofox.
- **Windy Valleys & Coastal Shelves:** Coastal currents nourish [Tideglass Kelp](flora/tideglass-kelp.md) → buoyant luminous fronds draw soaring [Galewing Mantas](fauna/galewing-manta.md) down from high thermals → pressed kelp oil fuels the manta's hanging brass sky-lantern and waterproofs sky-raft leather.

---

## Authoring Rules (For Growing the Compendium)

1. **One file per entry:** Every species gets its own small Markdown file under `fauna/` or `flora/` — never merge entries into a monolithic wiki file.
2. **Strict schema fidelity:** Copy `templates/FAUNA_TEMPLATE.md` or `templates/FLORA_TEMPLATE.md` verbatim, keep the YAML frontmatter intact (for future automated Vintage Story Handbook export), and never skip the **Taming**, **Breeding / Cultivation**, or **Ecological Synergies** sections.
3. **Sync numbers to code:** Whenever an entity's climate window, health, hitbox, or rig behavior changes in `assets/aetherkin/entities/*.json` or `src/`, update the matching Compendium Infobox in the same change.
