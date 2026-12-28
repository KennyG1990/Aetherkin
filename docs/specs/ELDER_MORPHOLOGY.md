---
id: aetherkin-elder-morphology
title: Procedural Elder Growth & Dynamic Morphology Specification
category: spec
version: 1.0
status: Live Prototype (VS 1.22+)
---

# Procedural Elder Growth & Dynamic Morphology

> *An ancient dragon shouldn't look like a scaled-up balloon with two stubby legs stretched across forty blocks — as Aetherkin cross **Prime**, **Elder**, **Great Elder**, and **Ancient** growth thresholds, their 3D model and skeleton procedurally grow extra articulated segments, additional pairs of legs, branching antler crowns, magma chimneys, crystal spires, and living shell groves.*

---

## 1. Zero-Harmony Vintage Story `1.22` Architecture

Vintage Story `1.22` natively supports per-entity procedural geometry and skeleton mutations via `EntityBehavior.OnTesselation(ref Shape entityShape, string shapePathForLogging, ref bool shapeIsCloned, ref string[] willDeleteElements)` and `Entity.MarkShapeModified()`:

1. **Per-Entity Scale & Tier Sync (`src/AetherGrowth.cs`):**
   - `EntityBehaviorAetherGrowth` maintains each creature's continuous `aetherScale` (`WatchedAttributes`) and maps it to an integer **`ElderTier` (`0` = Young/Base, `1` = Prime, `2` = Elder, `3` = Great Elder / Ancient)**.
   - Whenever a living creature grows past an `ElderTier` boundary (from calendar age or hand-feeding), the client automatically triggers `entity.MarkShapeModified()`, re-tessellates its cloned `Shape`, rebuilds its `ClientAnimator`, and rebinds `AetherProceduralRig` to the newly sprouted bones.
   - Server-side `MaxHealth` also scales smoothly with `CurrentScale` (`baseHP × clamp(0.85 + 0.35 × scale, 0.85, 3.0)`) so ancient multi-legged elders are genuinely formidable encounters in **[Fang & Forge](https://github.com/KennyG1990/FangAndForge)**.
2. **Procedural Donor-Cloning Geometry (`src/AetherElderMorphology.cs`):**
   - Clones native textured `ShapeElement` subtrees directly from the species' own `Shape` (preserving painterly UV atlas mappings, texture codes, and per-face emissive `"glow"` lighting with zero external asset bloat).
   - Renames every cloned bone and child uniquely so `Shape.CollectElements` stays 100% warning-free.
   - Re-links `ParentElement` references and injects smooth sinusoidal wave `AnimationKeyFrameElement` entries for every procedurally inserted spine segment (`ElderSeg1..ElderSeg6`) while keeping total GPU animation joints safely below Vintage Story's `46`-joint cap (`≤ 26` joints even on an Ancient 16-segment Sovereign Wyrm!).
3. **Automatic Procedural Spring Chain Binding (`src/AetherProceduralRig.cs`):**
   - When `AetherProceduralRig` binds a species' tail chain, it detects any procedurally inserted `ElderSeg1..ElderSeg6` poses on the live `Animator` and splices them seamlessly ahead of `TailPlume` — giving an Ancient Sovereign Wyrm a silky **17-link cascading spring spine**!

---

## 2. Species Elder Morphology Progression Matrix

### A. Sovereign Wyrm (`aetherkin:sovereignwyrm`) — Multi-Legged Mountain-Coiler
| Elder Tier | Scale Band | Articulated Spine | Leg Pairs (Total Legs) | Procedural Crown & Crest Mutations |
|---|---|---|---|---|
| **Tier 0** (Young Elder) | `< 2.50×` | `10` segments (`Seg1..10`) | `2` pairs (**4 legs**) | Base crown antlers + dorsal storm-crest |
| **Tier 1** (Elder) | `2.50× – 3.19×` | `12` segments (`+ElderSeg1..2`) | `3` pairs (**6 legs**: `Body`, `Seg4`, `Seg8`) | Secondary branching antler tines + taller glowing fins |
| **Tier 2** (Great Elder Wyrm) | `3.20× – 4.19×` | `14` segments (`+ElderSeg1..4`) | `4` pairs (**8 legs**: `Body`, `Seg3`, `Seg6`, `Seg9`) | Royal multi-tine antler crown + extra golden flank ribbons |
| **Tier 3** (Ancient Mountain-Coiler) | `≥ 4.20×` | `16` segments (`+ElderSeg1..6`) | `6` pairs (**12 legs**: `Body`, `Seg2`, `Seg4`, `Seg6`, `Seg8`, `ElderSeg2`) | Twin imperial antler crowns + billowing cloud-ribbons + colossal storm-crests |

### B. Aurelung (`aetherkin:aurelung`) — Serpentine Sky-Dragon
| Elder Tier | Scale Band | Articulated Spine | Leg Pairs (Total Legs) | Procedural Mutations |
|---|---|---|---|---|
| **Tier 0** (Young Adult) | `< 1.25×` | `4` segments (`TailSeg1..4`) | `2` pairs (**4 legs**) | Base antlers & mane |
| **Tier 1** (Prime) | `1.25× – 1.79×` | `5` segments (`+ElderSeg1`) | `3` pairs (**6 legs**) | Extra antler tines + longer mane crest |
| **Tier 2** (Elder) | `1.80× – 2.79×` | `7` segments (`+ElderSeg1..3`) | `4` pairs (**8 legs**) | Branching Elder antler crown + dorsal storm fins |
| **Tier 3** (Great Elder) | `≥ 2.80×` | `9` segments (`+ElderSeg1..5`) | `5` pairs (**10 legs**) | Full Imperial multi-tined antlers + Mountain-Coil flight instinct |

### C. Kiln Drake (`aetherkin:kilndrake`) — Armored Forge-Titan
| Elder Tier | Scale Band | Leg Count | Procedural Mutations |
|---|---|---|---|
| **Tier 0** (Mature) | `< 1.25×` | `4` legs | Base basalt armor & furnace chest |
| **Tier 1** (Prime) | `1.25× – 1.64×` | `4` legs | Paired secondary brow-horns + glowing dorsal magma vents |
| **Tier 2** (Elder) | `1.65× – 2.09×` | **6 legs** *(mid-flank titan pair!)* | Volcanic basalt chimney spires along shoulders & spine |
| **Tier 3** (Ancient Forge-Colossus) | `≥ 2.10×` | **6 legs** | Towering twin caldera horn-crowns + double tail-club spikes |

### D. Prism Wyvern (`aetherkin:prismwyvern`) — Crystalline Sovereign
| Elder Tier | Scale Band | Procedural Mutations |
|---|---|---|
| **Tier 1** (Prime) | `1.25× – 1.64×` | Tiered amethyst crown-shards on `Head`/`Neck` + extra dorsal tail crystals |
| **Tier 2** (Elder) | `1.65× – 2.29×` | Extended crystalline wing-blade spurs + 3-pronged crystal tail-fan + twin brow-horns |
| **Tier 3** (Ancient Prism Monarch) | `≥ 2.30×` | Sweeping halo crystal crest across `Body` & `Head` + giant crystalline spurs |

### E. Mossback (`aetherkin:mossback`) — Living-Grove World-Shell
| Elder Tier | Scale Band | Leg Count | Procedural Mutations |
|---|---|---|---|
| **Tier 0** (Mature) | `< 1.25×` | `4` legs | Base moss shell + 3 mushrooms & ferns |
| **Tier 1** (Prime) | `1.25× – 1.49×` | `4` legs | Extra glowing carapace mushrooms & outer fern ring |
| **Tier 2** (Elder) | `1.50× – 1.79×` | **6 legs** *(mid-shell pillar legs!)* | Terraced giant mushroom grove + branched elder brow-horns |
| **Tier 3** (Ancient World-Shell) | `≥ 1.80×` | **6 legs** | Full towering miniature glowing canopy tree-cap & lichen crown atop its shell |

---

## 3. Fang & Forge Combat Synergy

When **[Fang & Forge](https://github.com/KennyG1990/FangAndForge)** is co-enabled, `EntityBehaviorAetherGrowth` exposes `aetherElderTier` (`int 0..3`) in `WatchedAttributes` alongside `aetherScale`, letting Fang & Forge scale Part-Break difficulty, Elder Crown drop tables, and Hunter Trophy records directly to a creature's visible physical morphology.
