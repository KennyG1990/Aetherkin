# The Aetherkin Natural History & Resonance Compendium

> *A living field encyclopedia of the resonant fauna, luminous flora, ecological webs, and village craft of the Vintage Story frontier.*

Unlike isolated monster packs, every creature and plant in **Aetherkin** belongs to a shared geological, botanical, and village ecosystem shaped by **Latent Temporal Resonance**. Every entry follows a strict standardized schema so players, breeders, herbalists, and modders can look up exact climate ranges, diets, behavioral tells, taming rituals, breeding cycles, Ascension catalysts, and **Kin & Craft + Society Sim** synergies without guesswork.

---

## Foundations, Lore & Integration

| Document | Purpose |
|---|---|
| [World Lore — The Resonance Awakening](WORLD_LORE.md) | Why Aetherkin fauna and resonant flora exist within Vintage Story's geology, seasons, and temporal mechanics; the Five Resonance Affinities, Resonance Prisms & Ascension Catalysts. |
| [Kin & Craft + Society Sim Integration](SOCIETY_INTEGRATION.md) | Optional zero-dependency plug-in architecture: `villagerlink.json`, the **Prism Wright** villager profession (`prismwright`), craftable Resonance gear, and live village sighting events. |
| [Standard Fauna Entry Template](templates/FAUNA_TEMPLATE.md) | Mandatory Wikipedia-style schema (YAML frontmatter + Infobox + 10 standardized sections) for every creature species and stage. |
| [Standard Flora Entry Template](templates/FLORA_TEMPLATE.md) | Mandatory botanical schema (YAML frontmatter + Infobox + 8 standardized sections) for every resonant plant, moss, reed, and marine flora. |

---

## Fauna Registry (Bestiary — 33 Live Species · 16 Families + Ancient Mountain-Coiler)

All thirty-three creatures are built with native Vintage Story `1.22` cuboid JSON shapes, painterly `128×128` atlases, emissive `"glow"` bioluminescence, **Atlas Core-parity flight physics & localized microclimate weather-forcing**, **6-mood social vocalizations**, **dynamic per-entity size scaling** (including indeterminate ancient dragons & elders), **live diets, bonding, Ascension, tactical combat & natural creature elemental defense, and ethical perks**, natural worldgen & runtime spawning, and tailored 5-layer `AetherProceduralRig` profiles:

### Stage III Ancient Colossus

| Family | Stage III (Ancient Colossus) | Affinity | Dynamic Length | Signature Behavior |
|---|---|---|---|---|
| **Zephyr Lungidae** | [Sovereign Wyrm](fauna/sovereign-wyrm.md) (`sovereignwyrm`) | Zephyr / Storm | `16.5 – 48.8` blocks (`2.2×–6.5×`, **Indeterminate**) | **Mountain-Coiler** · Rideable Sky Colossus · Clear Quartz Sheds |

### Complete Stage I → Stage II Families

| Family | Stage I (Juvenile) | Stage II (Adult) | Affinity | Habitat | Rideable (Stage II) |
|---|---|---|---|---|---|
| **Temporal Vulpinidae** | [Glimmerkit](fauna/glimmerkit.md) (`glimmerkit`) | [Chronofox](fauna/chronofox.md) (`chronofox`) | Temporal / Quartz | Surface | Companion |
| **Zephyr Lungidae** | [Cloudling](fauna/cloudling.md) (`cloudling`) | [Aurelung](fauna/aurelung.md) (`aurelung`) | Zephyr / Storm | Sky | **Yes (Sky-Mount)** |
| **Quartz Draconidae** | [Quartz Hatchling](fauna/quartz-hatchling.md) (`quartzhatchling`) | [Prism Wyvern](fauna/prism-wyvern.md) (`prismwyvern`) | Temporal / Quartz | Surface → Sky | **Yes (Sky-Mount)** |
| **Zephyr Mobulidae** | [Drift Ray](fauna/drift-ray.md) (`driftray`) | [Galewing Manta](fauna/galewing-manta.md) (`galewingmanta`) | Zephyr / Barometric | Sky | **Yes (Sky-Mount)** |
| **Sylvan Saturniidae** | [Silkgrub](fauna/silkgrub.md) (`silkgrub`) | [Lumenmoth](fauna/lumenmoth.md) (`lumenmoth`) | Lumen / Sylvan | Surface → Canopy | **Yes (Sky-Mount)** |
| **Pyroclastic Draconidae** | [Cinder Newt](fauna/cinder-newt.md) (`cindernewt`) | [Kiln Drake](fauna/kiln-drake.md) (`kilndrake`) | Pyroclastic / Kiln | Surface | Forge Guard |
| **Haline Canidae** | [Kelp Pup](fauna/kelp-pup.md) (`kelppup`) | [Tidehound](fauna/tidehound.md) (`tidehound`) | Tidal / Haline | Coastal | Amphibious Scout |
| **Sylvan Testudinidae** | [Pebble Shell](fauna/pebble-shell.md) (`pebbleshell`) | [Mossback](fauna/mossback.md) (`mossback`) | Lumen / Sylvan | Surface | Pack Garden |
| **Glacial Strigidae** | [Rime Owlet](fauna/rime-owlet.md) (`rimeowlet`) | [Glacier Strigid](fauna/glacier-strigid.md) (`glacierstrigid`) | Zephyr / Glacial | Alpine Tundra → Sky | **Yes (Sky-Mount)** |
| **Cavern Manidae** | [Geode Kit](fauna/geode-kit.md) (`geodekit`) | [Quartzback Pangolin](fauna/quartzback.md) (`quartzback`) | Temporal / Karst | Limestone Caverns | **Yes (Land Mount)** |
| **Boreal Draconidae** | [Frostling](fauna/frostling.md) (`frostling`) | [Boreal Dragon](fauna/boreal-dragon.md) (`borealdragon`) | Zephyr / Glacial | Glacial Peaks → Sky *(Blizzard)* | **Yes (Sky-Mount)** |
| **Sirocco Draconidae** | [Dune Skink](fauna/dune-skink.md) (`duneskink`) | [Sirocco Drake](fauna/sirocco-drake.md) (`siroccodrake`) | Pyroclastic / Zephyr | Arid Badlands → Sky *(Sandstorm)* | **Yes (Sky-Mount)** |
| **Maelstrom Draconidae** | [Tide Newt](fauna/tide-newt.md) (`tidenewt`) | [Tempest Leviathan](fauna/tempest-leviathan.md) (`tempestleviathan`) | Tidal / Zephyr | Stormy Coasts → Sky *(Monsoon Squall)* | **Yes (Sky-Mount)** |
| **Fen Basiliscidae** | [Mireling](fauna/mireling.md) (`mireling`) | [Bogstalker](fauna/bogstalker.md) (`bogstalker`) | Lumen / Sylvan | Peat Bogs / Wetlands *(Dense Bog-Mist)* | **Yes (Land Mount)** |
| **Caldera Draconidae** | [Cinder Whelp](fauna/cinder-whelp.md) (`cinderwhelp`) | [Pyroclast Wyvern](fauna/pyroclast-wyvern.md) (`pyroclastwyvern`) | Pyroclastic / Kiln | Basalt Ridges → Sky *(Volcanic Heatwave)* | **Yes (Sky-Mount)** |
| **Sylvan Cervidraconidae** | [Bramble Kit](fauna/bramble-kit.md) (`bramblekit`) | [Canopy Stag-Drake](fauna/canopy-stag-drake.md) (`canopystag`) | Lumen / Sylvan | Old-Growth Forests → Sky *(Canopy Glider)* | **Yes (Sky-Mount)** |

---

## Flora Registry (Herbarium — All 5 Resonance Affinities)

| Common Name | Mod ID | Binomial | Affinity | Primary Biome | Key Fauna Synergies | Entry |
|---|---|---|---|---|---|---|
| **Aetherbloom** | `aetherkin:aetherbloom` | *Crystallanthus vesperis* | Temporal / Quartz | Quartz-rich temperate clearings | Glimmerkit, Chronofox, Quartz Hatchling, Prism Wyvern | [aetherbloom.md](flora/aetherbloom.md) |
| **Tideglass Kelp** | `aetherkin:tideglasskelp` | *Laminaria vitrea* | Zephyr / Tidal | Cold-to-temperate coastal shelves | Drift Ray, Galewing Manta, Kelp Pup, Tidehound, Tide Newt, Tempest Leviathan, Aurelung | [tideglass-kelp.md](flora/tideglass-kelp.md) |
| **Canopy Glowmoss** | `aetherkin:canopyglowmoss` | *Bryum lucens* | Lumen / Sylvan | Old-growth damp woodlands & peat | Silkgrub, Lumenmoth, Pebble Shell, Mossback, Mireling, Bogstalker, Bramble Kit, Canopy Stag-Drake | [canopy-glowmoss.md](flora/canopy-glowmoss.md) |
| **Cinderwort** | `aetherkin:cinderwort` | *Ignisflora basaltica* | Pyroclastic / Kiln | Basalt scree, warm ridges & hearths | Cinder Newt, Kiln Drake, Cinder Whelp, Pyroclast Wyvern | [cinderwort.md](flora/cinderwort.md) |
| **Cloudspire Reed** | `aetherkin:cloudspirereed` | *Ventusgramen altum* | Zephyr / Storm | Windy alpine passes & highland crests | Cloudling, Aurelung, Galewing Manta, Prism Wyvern | [cloudspire-reed.md](flora/cloudspire-reed.md) |

---

## Authoring Rules

1. **One file per entry:** Every creature stage, plant, and integration topic lives in its own focused Markdown file — never merge into monoliths.
2. **Strict schema fidelity:** Copy `templates/FAUNA_TEMPLATE.md` or `templates/FLORA_TEMPLATE.md` verbatim and preserve YAML frontmatter.
3. **Sync numbers to code:** Whenever entity stats, spawns, or recipes change in `assets/aetherkin/` or `src/`, update the matching Compendium Infobox in the same change.
