---
id: aetherkin:aetherbloom
common_name: Aetherbloom
binomial: Crystallanthus vesperis
division: Herbaceous
affinity: Temporal / Quartz
growth_stages: 4
cultivable: true
status: Live Prototype
---

# Aetherbloom (*Crystallanthus vesperis*)

> *A modest pale-leafed meadow herb by noon that unfurls translucent cyan-veined bells at sundown, smelling faintly of rain on warm quartz.*

## Botanical Infobox

| Field | Value |
|---|---|
| **Mod ID** | `aetherkin:aetherflora-aetherbloom` (block) · `aetherkin:botanical-aetherbloom` (harvested petal) |
| **Scientific Name** | *Crystallanthus vesperis* |
| **Division & Habit** | Herbaceous resonant perennial |
| **Resonance Affinity** | Temporal / Quartz |
| **Climate Window** | `-15°C` to `32°C` · Rain `0.15–0.90` |
| **Preferred Substrate** | Medium-to-High Fertility Soil amended with **Quartz Sand / Crushed Quartz** (low Nitrogen, moderate Potassium `K`) |
| **Light & Luminescence** | Partial Sun / Open Clearing · Emits soft cyan petal glow (`light ~5`) from dusk through dawn |
| **Growth Cycle** | `4` stages · `~18` in-game days from seed to mature bloom |
| **Cold / Heat Tolerance** | Dormant below `-4°C` (perennial rhizome survives winter) · Wilts above `36°C` |
| **Harvest & Yield** | Knife → `2–3` Aetherbloom Petals + `1` Seed Cluster (at Stage 4 twilight peak) |
| **Primary Fauna Synergies** | [Glimmerkit](../fauna/glimmerkit.md), [Chronofox](../fauna/chronofox.md), *(Planned)* Prism Wyvern |
| **Key Craft Outputs** | Aetherbloom Nectar, Temporal Prism Oil, Stage II Ascension Glaze, Pale Cyan Dye |
| **Implementation Status** | **Live Prototype** (spawns naturally in VS `1.22.8` via `worldgen/blockpatches/aetherflora.json`, emits soft twilight light `HSV [35,5,10]`, harvests petals + replantable stems, grants `+32` symbiotic flora Trust bonus when fed, and crafts Resonance Prisms & Nesting Beds) |

---

## 1. Overview & Field Identification

**Aetherbloom** is an upright, knee-high perennial herb whose star-shaped cup blossoms stay tightly furled in muted silver-green sheaths during bright midday heat, then **open slowly at twilight** to reveal translucent pale-ivory petals threaded with glowing turquoise nectar veins.

- **Sensory Tells:** Gives off a cool ozone-and-wild-mint aroma after sunset, frequently accompanied by one or two drifting cyan pollen motes.
- **Lookalikes:** During daylight hours, closed Stage 3–4 buds resemble vanilla wild heather or cornflower stems; experienced herbalists look for tiny crystalline quartz flecks clinging to the base of the stem — or simply return at dusk.

---

## 2. Lore & Resonant Botany

*Crystallanthus vesperis* is the foundational indicator species of **Temporal / Quartz Resonance** across Vintage Story's temperate frontier (see [World Lore](../WORLD_LORE.md)). Its fibrous roots exude weak organic acids capable of dissolving microscopic silicates out of shallow quartz gravel and granite grit. Rather than expelling those trace temporal minerals, the plant channels them into translucent petal veins that trap faint temporal static and convert it into twilight luminescence.

For seraph naturalists, Aetherbloom is far more than a pretty lantern flower: its distilled nectar is the **biological bridge** that makes Temporal Resonance Prisms safe and inviting to wild foxes. Without Aetherbloom oil, a bare quartz Prism rings harshly to a creature's ears; glazed with Aetherbloom oil, it hums like a quiet meadow at dusk.

---

## 3. Morphology & Life Cycle

- **Anatomical Features:** Pale fibrous rhizome coated in quartz grit; slender silver-sage stem; cupped five-petal blossom containing a central bead of luminous cyan nectar.
- **Growth Stages:**
  1. **Stage 1 (Sprout):** Twin pale-green cotyledons; non-luminous.
  2. **Stage 2 (Rosette):** Narrow silver-edged leaves; roots begin drawing silica from substrate.
  3. **Stage 3 (Budding Stalk):** Upright stem capped by closed waxy buds; glows faintly (`light ~2`) only at midnight.
  4. **Stage 4 (Resonant Bloom):** Full dusk-to-dawn blooming cup with luminous nectar bead; ready for peak-potency knife harvest.
- **Seasonal & Diurnal Rhythm:** Dormant underground through freezing winter months (`< -4°C`), re-sprouting vigorously in Spring thaw once soil warms above `4°C`.

---

## 4. Habitat & Natural Distribution

- **Biomes & Climate:** Temperate birch forests, pine clearings, highland meadows, and mossy granite hills (`-15°C` to `32°C`, rainfall `0.15–0.90`).
- **Geological Indicators:** Most concentrated in chunks with **granite, chalk, or slate strata** and near surface clear-quartz bits.
- **Companion Vegetation:** Frequently grows alongside vanilla heather, wild lupine, red-currant shrubs, and sparse birch saplings — directly overlapping [Glimmerkit](../fauna/glimmerkit.md) and [Chronofox](../fauna/chronofox.md) spawn territories.

---

## 5. Cultivation, Soil & Propagation

Grounded in Vintage Story's farming mechanics:

- **Propagation:** Harvest Stage 4 blooms with a **knife** (hand-breaking damages the rhizome and cuts seed recovery in half). Each mature harvest reliably returns `1` seed cluster (`+15%` bonus seed chance when pollinated by a nearby Chronofox or Glimmerkit).
- **Soil & Nutrients:** Consumes moderate **Potassium (`K`)** and light Phosphorus (`P`). **Critical requirement:** To produce *Resonant* (glowing) blooms instead of dull ornamental petals, plant in farmland dusted with **Crushed Quartz** (1 crushed quartz per plot) or adjacent to a natural quartz block.
- **Moisture, Light & Greenhouses:** Prefers steady moderate moisture (`40%–75%`) without waterlogging. Thrives inside a standard **Vintage Story glass greenhouse** (`+5°C` buffer), extending fresh petal harvests deep into late autumn and early spring.
- **Common Farming Mistakes:** Over-fertilizing with heavy nitrogen rot/compost produces lush leaves with **zero luminous nectar**; harvesting at high noon yields dry petals with half the oil output of a **dusk/twilight harvest**.

---

## 6. Creature Synergies

| Creature | Interaction Type | Effect & Player Use |
|---|---|---|
| [Glimmerkit](../fauna/glimmerkit.md) | Lure, Diet & Ascension | Fresh petals calm skittish wild kits; `4` dusk servings of Aetherbloom Nectar prepare a bonded kit for Stage II Ascension. |
| [Chronofox](../fauna/chronofox.md) | Lure, Prism Oil, Breeding & Pollination | Core oil for tuning the **Brass Temporal Resonance Prism**; planting `2+` stems near a den enables courtship; foxes increase bonus seed yield. |
| *(Planned)* Prism Wyvern | Secondary Resonance Polish | Combined with crushed quartz to calm territorial cavern wyverns during early trust-building. |

---

## 7. Harvesting, Processing & Craft Uses

- **Optimal Harvest Method:** Cut Stage 4 blooms with a copper-or-better **knife between 18:00 and 06:00** while petals are open and glowing.
- **Preservation & Storage:** Fresh petals keep for `8` days in a cellar (`21` days dried on a rack, though dried petals lose half their nectar oil yield). Sealed nectar jars keep indefinitely in cool storage.
- **Processing Chain:**
  - **Fruit Press / Mortar:** Press `8` fresh twilight petals → `0.5 L` **Aetherbloom Nectar** (direct feeding treat for Glimmerkits & Chronofoxes).
  - **Barrel Infusion / Alembic:** Steep Aetherbloom Nectar + beeswax or flax oil in a sealed barrel (`48h`) → **Temporal Prism Oil** (required to attune Copper & Brass Temporal Resonance Prisms and finish the Chronofox **Temporal Collar**).
  - **Homestead Craft:** Crushed petals steeped with alum produce a soft **Celadon-Cyan Cloth Dye** for banners and saddle trims.

---

## 8. Field Notes & Cross-References

> *"If you pick Aetherbloom under the midday sun, you've brought home nothing but pretty mint. Wait until the birch shadows stretch blue across the grass — when the petals open like tiny cups of starlight, cut quickly and seal the nectar before dawn."* — Herbarium of the Western Reach, Folio XII

- **Dependent Fauna:** [Glimmerkit](../fauna/glimmerkit.md), [Chronofox](../fauna/chronofox.md)
- **Related Flora & Lore:** [Tideglass Kelp](tideglass-kelp.md) · [World Lore — The Resonance Awakening](../WORLD_LORE.md)
