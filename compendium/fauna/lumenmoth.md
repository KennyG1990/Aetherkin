---
id: aetherkin:lumenmoth
common_name: Lumenmoth
binomial: Phalaena lucerna
family: Sylvan Saturniidae
stage: Stage II (Giant Canopy Glider)
affinity: Lumen / Sylvan
habitat_tier: Canopy
tameable: true
rideable: true
status: Live Prototype
---

# Lumenmoth (*Phalaena lucerna*)

> *Four velvety teal-and-gold wings parting the dark redwood canopy, trailing warm golden pollen like a living twilight lantern.*

## Infobox

| Field | Value |
|---|---|
| **Mod ID** | `aetherkin:lumenmoth` |
| **Scientific Name** | *Phalaena lucerna* |
| **Family & Stage** | Sylvan Saturniidae — Stage II (Giant Canopy Glider) |
| **Resonance Affinity** | Lumen / Sylvan |
| **Role** | Gentle Forest Sky-Glider, Night Pollinator & Safe Beginner Flying Mount |
| **Size & Weight Range** | Ranges from `~2.4–3.3` blocks at spawn (`0.92×–1.28×`, `89–205 kg`), maturing up to `~4.3` blocks (`1.65×`, `385 kg`) |
| **Vitality** | `32` HP · Fall Damage Multiplier `0.0` (immune to fall damage) |
| **Procedural Rig** | `AetherRigProfile.Lumenmoth()` — dual forewing + trailing hindwing elastic flex, twin golden feathery antenna spring chains, gentle canopy banking up to `26°`, `AirbrakeFlare` |
| **Spawn Climate** | `-10°C` to `34°C` · Rain `0.15–1.0` |
| **Natural Density** | Worldgen `0.04` tries/chunk · Solitary (`groupSize 1`) · Runtime max `5` (chance `0.004`) |
| **Activity Peak** | Crepuscular & Nocturnal (glides serenely around forest canopies and mossy clearings) |
| **Diet** | Sweet flower nectar, tree sap, and [Canopy Glowmoss](../flora/canopy-glowmoss.md) golden spore-caps |
| **Taming Requirement** | *(Planned full-mod loop)* [Canopy Glowmoss](../flora/canopy-glowmoss.md) Basket Lure + Copper/Bronze Sylvan Resonance Prism *(currently directly rideable in prototype)* |
| **Ascension Line** | *(Planned Stage I)* Silkgrub → **Lumenmoth** (Stage II) |
| **Implementation Status** | **Live Prototype** (spawns naturally, glides cleanly, rideable with 3D flight + 5-layer `AetherProceduralRig` in VS `1.22`) |

---

## 1. Overview & Field Identification

The **Lumenmoth** is a plush, gentle giant silk-moth prized by forest travelers as the calmest, most forgiving early flying mount in Vintage Story.

- **Silhouette & Coloration:** Thick fluffy **ivory-cream fur thorax collar** over a segmented sage-green abdomen with a softly glowing golden underside (`"glow": 180`), oversized glossy dark-emerald eyes, **twin sweeping golden-amber feathery antennae**, and **four broad velvety teal-and-seafoam wings** edged in gold with **glowing amber eye-spots** (`"glow": 210–225`).
- **Vocalizations & Ambient Tells:** Glides on velvety wings raining delicate **golden-amber lantern pollen**, and communicates through delicate `sylvan-saturniidae` 6-mood vocalizations — soft stridulation chirps (`random`), bell-like happy trills (`happy`), agitated papery wing-buzz and hiss (`angry`), faint fluttering whimpers (`sad`), gentle rhythmic twilight courtship chirrups (`mating`), and `contact` calls answered by nearby [Silkgrubs](silkgrub.md) and canopy moths.
- **Lookalikes:** Unmistakable — far fuzzier and more butterfly-silhouetted than the sleek coastal [Galewing Manta](galewing-manta.md) or angular [Prism Wyvern](prism-wyvern.md).

---

## 2. Lore & Ecological Origins

In damp old-growth oak and redwood hollows where [Canopy Glowmoss](../flora/canopy-glowmoss.md) traps gentle **Latent Temporal Resonance** (see [World Lore — Atmospheric Flight Physics](../WORLD_LORE.md#5-atmospheric-flight-physics--why-wingless-dragons-can-fly)), giant nocturnal silk-moths adapted to harvest luminous spore-nectar straight from the upper boughs. Aerodynamically (`AerodynamicWing`), a Lumenmoth pairs a featherlight `72 kg` dry frame with four broad, ultra-low-wing-loading wings ($S = 42.0\text{ m}^2$, $AR = 4.0$, high drag). That geometry yields a tiny stall speed (`v_stall ≈ 3.37 b/s` wild / `4.84 b/s` mounted; cruise `6.8 b/s`) ideal for slow, nimble canopy hovering and gentle forest landings — with two real-physics trade-offs every rider learns quickly: **strong crosswinds and alpine gales physically buffet and push a Lumenmoth off course** (making sheltered woodland air its true domain), and strapping a rider in heavy steel or Quartzback plate armor noticeably increases climb effort and energy drain! Like every winged flyer, it obeys **Atlas Core's** altitude-thinning air, warm top-of-world inversion ceiling (`y > MapSizeY - 56`), and **Fang & Forge** `wings` shred gravity descents.

Woodland homesteaders love Lumenmoths not just as peaceful canopy gliders, but as unmatched farm helpers: wherever a Lumenmoth hovers over fruit trees or flower beds, its drifting golden pollen accelerates blossom pollination.

---

## 3. Anatomy, Motion & Behavior

Built on a 28-cuboid four-winged moth skeleton driven by `AetherProceduralRig`:

- **Anatomical Adaptations:** Dual articulated forewings (`WingL/R_Inner` → `WingL/R_Outer`) paired with independently flexing trailing hindwings (`HindWingL/R`); twin 2-segment feathery antennae (`AntennaL/R_Base` → `Tip`) sample wind gusts and sweet scents.
- **Wild Routine:** Cruises lazily at `~3.8` blocks clearance (`wildGlideSpeed: 0.04`) above woodlands, flower glades, and forest edges.
- **Readable Body Language (Live Procedural Rig):**
  - **Four-Wing Flutter Cascade:** Forewings flex dynamically into climbs and dives while trailing hindwings follow smoothly with slightly looser spring damping.
  - **Expressive Feathery Antennae:** Both golden antennae sway continuously on head-mounted spring chains, sweeping backward during flight and curling forward curiously when hovering near a player.
  - **Soft Canopy Banking & `AirbrakeFlare`:** Banks gently (up to `26°`) with zero sudden snaps, cupping all four wings forward softly when slowing to a hover.
- **Temperament:** Utterly docile and curious; drawn peacefully to warm lantern light and Glowmoss scent.

---

## 4. Habitat & Natural Spawning

Synced directly to `assets/aetherkin/entities/lumenmoth.json`:

- **Terrain & Cover:** `habitat: "Air"` (`tryOnlySurface: true`); spawns cleanly in open air, tall grass, flower clearings, and forest leaf canopies (`game:air`, `game:tallgrass-*`, `game:flower-*`, `game:leaves-*`).
- **Climate Window:** Cool-to-warm moist woodlands (`-10°C` to `34°C`, rainfall `0.15–1.0`).
- **Social Structure:** Solitary canopy gliders (`TriesPerChunk: 0.04`, `groupSize: 1`, runtime cap `5`).

---

## 5. Ecology, Diet & Food Web

- **Wild Diet:** Feeds gently on luminous [Canopy Glowmoss](../flora/canopy-glowmoss.md) spore-dew, wildflower nectar, and sweet fruit blossoms.
- **Symbiotic Flora:** Anchored to [Canopy Glowmoss](../flora/canopy-glowmoss.md) for diet, lures, and Sylvan Prism oil; shares damp woodland ranges with grounded [Mossbacks](mossback.md).
- **Ecological Role:** Prime nocturnal forest pollinator and gentle spore distributor.

---

## 6. Taming & Resonance Bonding

> **Live Bonding Requirement:** Wild Lumenmoths spawn **untamed** and refuse wild riders — earn Trust with their preferred diet and attune a **Resonance Prism** before mounting, or ascend a bonded [Silkgrub](silkgrub.md).

- **Preparation *(Designed)*:** Gather `4–6` fresh [Canopy Glowmoss](../flora/canopy-glowmoss.md) Tufts (or a **Hanging Glowmoss Basket**) and craft a **Copper or Tin-Bronze Sylvan Resonance Prism** oiled with Sylvan Glow-Oil.
- **Approach & Trust Protocol *(Designed)*:**
  1. Walk into a forest clearing at dusk holding a fresh Glowmoss tuft or lantern.
  2. Stand calmly as the Lumenmoth glides down on silent wings; watch its golden antennae sweep forward in curiosity.
  3. Hand-offer `3` Glowmoss tufts, wait for its golden eye-spots to brighten warmly, and raise your **Sylvan Resonance Prism** to complete the bond.
- **What Breaks Trust:** Swinging weapons, bright explosive fire nearby, or sprinting through brush while it tries to land.
- **Bond Confirmation:** Emits a shower of warm golden pollen sparkles and settles gently to shoulder height for mounting.

---

## 7. Breeding, Rearing & Ascension

- **Courtship & Pairing *(Designed)*:** Two bonded Lumenmoths fed fresh Glowmoss near planted oak/birch trees during Spring or Summer perform a twin lantern-dance above the canopy.
- **Nesting & Hatching *(Designed)*:** Attaches a silky golden **Canopy Cocoon-Clutch** to wood or leaves (`10` days incubation), hatching a plump bioluminescent Stage I *Silkgrub*.
- **Juvenile Rearing & Ascension *(Planned)*:** Feed a *Silkgrub* sweet leaves and Glowmoss tufts; wrapping a **Golden Spore-Silk Catalyst** during damp twilight triggers its final cocoon metamorphosis into a rideable **Lumenmoth**.

---

## 8. Partner Utility, Riding & Combat

- **Live Flight Controls (`EntityBehaviorAetherFlight`):**
  - **Mount:** Right-click the saddle (`Rider` AP).
  - **Steer:** `W / A / S / D` steers smoothly with the gentlest turn control in the fleet (`cruiseSpeed: 0.24`, sprint boost `1.45×` = `0.348`).
  - **Altitude:** `Space` ascends (`0.14`); `Ctrl` descends (`0.13`, while `Shift` dismounts cleanly); `fallDamageMultiplier: 0.0`.
- **Homestead & Orchard Utility *(Designed)*:** Hovering near berry bushes, skeps, or fruit trees boosts pollination and provides warm eye-spot illumination through dark forests.
- **Combat Profile:** Fragile (`32` HP) peaceful mount; avoid aerial skirmishes and use vertical canopy cover to evade grounded predators.

---

## 9. Rare Morphs, Seasonal Variations & Ethical Forage

- **Coat & Glow Morphs *(Planned)*:**
  - *Luna-Frost Moth* (cool birch highlands): pale moon-silver wings with turquoise eye-spots.
  - *Autumn-Amber Moth* (larch/maple groves): warm russet-gold wings mirroring autumn leaves.
- **Non-Lethal Forage *(Designed)*:** Grooming a bonded Lumenmoth gently collects **Luminous Moth Silk** (woven into lightweight twilight gliding cloaks and lantern wicks).

---

## 10. Field Notes & Cross-References

> *"If heights make your knees shake on a Wyvern or Aurelung, start with a Lumenmoth. It climbs like thistledown, hovers like a warm lantern, and lands softer than falling snow."* — Forest Apiary & Mounts Guide

- **Evolution Line:** *(Planned Stage I)* Silkgrub → **Stage II Lumenmoth**
- **Symbiotic Flora:** [Canopy Glowmoss](../flora/canopy-glowmoss.md)
- **World Context:** [World Lore — The Resonance Awakening](../WORLD_LORE.md)
