using System;
using System.Collections.Generic;
using System.Linq;
using Vintagestory.API.Common;

namespace Aetherkin
{
    /// <summary>
    /// Procedural Elder Morphology engine invoked during Vintage Story 1.22's per-entity
    /// `EntityBehavior.OnTesselation`. Dynamically mutates a cloned `Shape` and its `Animations`
    /// based on `ElderTier` (0..3):
    ///
    /// - Multi-legged serpentine elongation (`sovereignwyrm`, `aurelung`): procedurally inserts
    ///   articulated `ElderSeg1..N` body segments, sprouts additional balanced pairs of clawed
    ///   dragon legs (4 -> 6 -> 8 -> 10/12 legs!) so massive long dragons stay anatomically
    ///   grounded, grows branching Elder antler crowns &amp; taller crests, and injects wave keyframes!
    /// - Elder Forge-Titan (`kilndrake`): sprouts mid-flank titan legs (6 legs), glowing magma vents,
    ///   volcanic shoulder chimneys, and double caldera horns.
    /// - Elder Crystal Sovereign (`prismwyvern`): sprouts tiered amethyst crown-shards, extended wing
    ///   crystal spurs, and a 3-pronged tail-crystal fan.
    /// - Ancient Living-Grove Tortoise (`mossback`): sprouts mid-shell pillar legs (6 legs), branched
    ///   horns, and a towering glowing miniature mushroom-grove crown on its carapace.
    /// </summary>
    public static class AetherElderMorphology
    {
        public static int ComputeElderTier(string species, float scale, bool indeterminate)
        {
            if (!indeterminate) return 0;
            return species switch
            {
                "sovereignwyrm" => scale >= 4.20f ? 3 : scale >= 3.20f ? 2 : scale >= 2.50f ? 1 : 0,
                "aurelung" => scale >= 2.80f ? 3 : scale >= 1.80f ? 2 : scale >= 1.25f ? 1 : 0,
                "kilndrake" => scale >= 2.10f ? 3 : scale >= 1.65f ? 2 : scale >= 1.25f ? 1 : 0,
                "prismwyvern" => scale >= 2.30f ? 3 : scale >= 1.65f ? 2 : scale >= 1.25f ? 1 : 0,
                "mossback" => scale >= 1.80f ? 3 : scale >= 1.50f ? 2 : scale >= 1.25f ? 1 : 0,
                "borealdragon" => scale >= 3.10f ? 3 : scale >= 2.00f ? 2 : scale >= 1.35f ? 1 : 0,
                "siroccodrake" => scale >= 2.55f ? 3 : scale >= 1.85f ? 2 : scale >= 1.30f ? 1 : 0,
                "tempestleviathan" => scale >= 3.20f ? 3 : scale >= 2.05f ? 2 : scale >= 1.35f ? 1 : 0,
                "bogstalker" => scale >= 2.25f ? 3 : scale >= 1.70f ? 2 : scale >= 1.30f ? 1 : 0,
                "pyroclastwyvern" => scale >= 3.15f ? 3 : scale >= 2.05f ? 2 : scale >= 1.35f ? 1 : 0,
                "canopystag" => scale >= 2.55f ? 3 : scale >= 1.85f ? 2 : scale >= 1.30f ? 1 : 0,
                _ => 0
            };
        }

        public static string DescribeMorphology(string species, int tier)
        {
            if (tier <= 0) return null;
            return species switch
            {
                "sovereignwyrm" => tier switch
                {
                    1 => "Elder Spine (12 segments · 6 legs · branched crown)",
                    2 => "Great Elder Spine (14 segments · 8 legs · royal antlers)",
                    _ => "Ancient Mountain-Coiler (16 segments · 12 legs · twin crowns)"
                },
                "aurelung" => tier switch
                {
                    1 => "Prime Serpent (5 tail segments · 6 legs)",
                    2 => "Elder Serpent (7 tail segments · 8 legs · royal crown)",
                    _ => "Great Elder Serpent (9 tail segments · 10 legs · imperial crown)"
                },
                "kilndrake" => tier switch
                {
                    1 => "Prime Forge-Drake (brow-horns · magma vents)",
                    2 => "Elder Forge-Titan (6 legs · volcanic chimneys)",
                    _ => "Ancient Forge-Colossus (6 legs · twin caldera crown)"
                },
                "prismwyvern" => tier switch
                {
                    1 => "Prime Crystal-Wing (tiered amethyst crest)",
                    2 => "Elder Prism-Wing (crystal wing-spurs · 3-prong tail fan)",
                    _ => "Ancient Prism Monarch (halo crystal crown)"
                },
                "mossback" => tier switch
                {
                    1 => "Prime Grove-Shell (expanded glowing fungi)",
                    2 => "Elder Grove-Shell (6 pillar legs · terraced mushroom grove)",
                    _ => "Ancient World-Shell (6 pillar legs · towering living canopy)"
                },
                "borealdragon" => tier switch
                {
                    1 => "Prime Glacier Dragon (branched frost-crown antlers)",
                    2 => "Elder Frost Wyrm (glacial wing-spurs · icy tail spikes)",
                    _ => "Ancient Blizzard Sovereign (royal frost crown · triple ice-plume tail)"
                },
                "siroccodrake" => tier switch
                {
                    1 => "Prime Sun-Sail Drake (curved canyon horns · tall solar sail)",
                    2 => "Elder Sirocco Wyvern (extended wing-sails · twin tail streamers)",
                    _ => "Ancient Dune Monarch (towering sun-crest · double rudder vane)"
                },
                "tempestleviathan" => tier switch
                {
                    1 => "Prime Tide-Dragon (branched sea-crown · swept glowing barbels)",
                    2 => "Elder Monsoon Leviathan (hydrofoil wing-spurs · tall dorsal sea-sails)",
                    _ => "Ancient Maelstrom Sovereign (royal sea-crown · triple-vane rudder fluke)"
                },
                "bogstalker" => tier switch
                {
                    1 => "Prime Fen Basilisk (branched reed-antlers · double lantern throat sacs)",
                    2 => "Elder Bogstalker (mossy shoulder frills · armored tail ridge)",
                    _ => "Ancient Fen Patriarch (crowned reed-antlers · twin glowing marsh-lanterns)"
                },
                "pyroclastwyvern" => tier switch
                {
                    1 => "Prime Basalt Wyvern (branched obsidian anvil-horns · ember brow-spurs)",
                    2 => "Elder Pyroclast Wyvern (volcanic wing-spurs · saddle-clear magma chimneys)",
                    _ => "Ancient Caldera Sovereign (obsidian horn-crown · triple-flail molten mace tail)"
                },
                "canopystag" => tier switch
                {
                    1 => "Prime Redwood Glider (branched amber resin-antlers)",
                    2 => "Elder Canopy Stag-Drake (leaf-veined wing-spurs · mossy shoulder crests)",
                    _ => "Ancient Redwood Patriarch (royal amber antler rack · twin feathered tail rudders)"
                },
                _ => null
            };
        }

        public static bool Apply(Shape shape, string species, int tier, float scale)
        {
            if (shape?.Elements == null || tier <= 0) return false;
            // Clone animations before mutating keyframes so the shared base asset cache is never polluted.
            if (shape.Animations != null)
            {
                shape.Animations = shape.CloneAnimations();
            }

            bool changed = species switch
            {
                "sovereignwyrm" => MorphSovereignWyrm(shape, tier),
                "aurelung" => MorphAurelung(shape, tier),
                "kilndrake" => MorphKilnDrake(shape, tier),
                "prismwyvern" => MorphPrismWyvern(shape, tier),
                "mossback" => MorphMossback(shape, tier),
                "borealdragon" => MorphBorealDragon(shape, tier),
                "siroccodrake" => MorphSiroccoDrake(shape, tier),
                "tempestleviathan" => MorphTempestLeviathan(shape, tier),
                "bogstalker" => MorphBogstalker(shape, tier),
                "pyroclastwyvern" => MorphPyroclastWyvern(shape, tier),
                "canopystag" => MorphCanopyStag(shape, tier),
                _ => false
            };

            if (changed)
            {
                // Critical: clear stale JointId & inverseModelTransform copied from donor elements (e.g. Seg8/LegFL)
                // and moved elements (TailPlume), plus reset JointsById/AnimationsByCrc32 to fresh non-null dicts
                // so VS's AnimationManager.LoadAnimator -> Shape.CollectAndResolveReferences / InitForAnimations
                // rebuilds clean bone matrices & inverse bind poses for every grown Elder segment & leg!
                shape.JointsById = new Dictionary<int, AnimationJoint>();
                shape.AnimationsByCrc32 = new Dictionary<uint, Animation>();
                for (int i = 0; i < shape.Elements.Length; i++)
                {
                    ResetRigCachesRecursive(shape.Elements[i]);
                    shape.Elements[i].ResolveReferences();
                }
            }
            return changed;
        }

        static void ResetRigCachesRecursive(ShapeElement el)
        {
            if (el == null) return;
            el.JointId = 0;
            el.inverseModelTransform = null;
            if (el.Children == null) return;
            for (int i = 0; i < el.Children.Length; i++)
            {
                ResetRigCachesRecursive(el.Children[i]);
            }
        }

        // ------------------------------------------------------------------
        // 1. SOVEREIGN WYRM: Elongated 12->16 segment spine + 6->12 legs + Royal Antlers
        // ------------------------------------------------------------------
        static bool MorphSovereignWyrm(Shape shape, int tier)
        {
            var legDonorL = FindElement(shape.Elements, "LegFL");
            var legDonorR = FindElement(shape.Elements, "LegFR");
            var seg10 = FindElement(shape.Elements, "Seg10");
            var seg8 = FindElement(shape.Elements, "Seg8");
            var ribbonL = FindElement(shape.Elements, "ShoulderManeL");
            var ribbonR = FindElement(shape.Elements, "ShoulderManeR");

            // A. Procedurally elongate articulated spine (+2 / +4 / +6 segments before TailPlume!)
            int extraSegs = tier * 2; // 2, 4, or 6 extra segments -> 12, 14, or 16 total!
            var addedSegNames = new List<string>();
            if (seg10 != null && seg8 != null)
            {
                addedSegNames = InsertSerpentineSegments(shape, seg10, "TailPlume", donorSeg: seg8, count: extraSegs, basePhaseOffset: 10);
            }

            // B. Procedurally sprout extra balanced pairs of clawed legs based on Elder Tier!
            // Base has 2 pairs: Body (pair 1) + Seg4 (pair 2) = 4 legs.
            string[] legHostSegments = tier switch
            {
                1 => new[] { "Seg8" },                                        // +1 pair = 6 legs total
                2 => new[] { "Seg2", "Seg7", "Seg10" },                       // +3? Wait: Body + Seg2 + Seg4 + Seg7 -> pick clean balanced hosts!
                _ => new[] { "Seg2", "Seg6", "Seg8", "ElderSeg2" }            // Body + Seg2 + Seg4 + Seg6 + Seg8 + ElderSeg2 = 6 pairs = 12 legs!
            };
            if (tier == 2)
            {
                // Body + Seg4 (existing 2 pairs) + Seg7 + ElderSeg1 = 4 pairs = 8 balanced legs!
                legHostSegments = new[] { "Seg7", "ElderSeg1" };
            }

            if (legDonorL != null && legDonorR != null)
            {
                for (int i = 0; i < legHostSegments.Length; i++)
                {
                    var host = FindElement(shape.Elements, legHostSegments[i]);
                    if (host == null) continue;
                    AttachBalancedLegPair(host, legDonorL, legDonorR, $"ElderLeg{i + 3}", legScale: Math.Max(0.76, 0.96 - i * 0.05));
                }
            }

            // C. Branching Elder Antler Crown tines + extra billowing golden cloud-ribbons
            GrowDragonAntlerCrown(shape, "AntlerL", "AntlerR", tier);

            if (tier >= 2 && ribbonL != null && ribbonR != null)
            {
                var hostRibbon = FindElement(shape.Elements, tier >= 3 ? "ElderSeg1" : "Seg9");
                if (hostRibbon != null)
                {
                    AttachFlankRibbons(hostRibbon, ribbonL, ribbonR, "ElderRibbon");
                }
            }

            // D. Inject smooth S-wave animation keyframes for all newly grown ElderSegs!
            if (addedSegNames.Count > 0)
            {
                InjectSerpentineWaveAnimations(shape, addedSegNames, baseIndex: 11);
            }

            return true;
        }

        // ------------------------------------------------------------------
        // 2. AURELUNG: Elongated 5->9 tail segments + 6->10 legs + Imperial Antlers
        // ------------------------------------------------------------------
        static bool MorphAurelung(Shape shape, int tier)
        {
            var legDonorL = FindElement(shape.Elements, "LegFL");
            var legDonorR = FindElement(shape.Elements, "LegFR");
            var tail4 = FindElement(shape.Elements, "TailSeg4");
            var tail2 = FindElement(shape.Elements, "TailSeg2");

            int extraSegs = tier switch { 1 => 1, 2 => 3, _ => 5 };
            var addedSegNames = new List<string>();
            if (tail4 != null && tail2 != null)
            {
                addedSegNames = InsertSerpentineSegments(shape, tail4, "TailPlume", donorSeg: tail2, count: extraSegs, basePhaseOffset: 4);
            }

            // Base Aurelung has 4 legs (Body + TailSeg2). Add balanced pairs down the elongated spine!
            string[] legHosts = tier switch
            {
                1 => new[] { "TailSeg4" },                                // 6 legs (3 pairs)
                2 => new[] { "TailSeg4", "ElderSeg2" },                   // 8 legs (4 pairs)
                _ => new[] { "TailSeg3", "ElderSeg1", "ElderSeg3" }       // 10 legs (5 pairs)
            };

            if (legDonorL != null && legDonorR != null)
            {
                for (int i = 0; i < legHosts.Length; i++)
                {
                    var host = FindElement(shape.Elements, legHosts[i]);
                    if (host == null) continue;
                    AttachBalancedLegPair(host, legDonorL, legDonorR, $"AureElderLeg{i + 3}", legScale: Math.Max(0.72, 0.90 - i * 0.06));
                }
            }

            GrowDragonAntlerCrown(shape, "AntlerL", "AntlerR", tier);

            if (addedSegNames.Count > 0)
            {
                InjectSerpentineWaveAnimations(shape, addedSegNames, baseIndex: 5);
            }

            return true;
        }

        // ------------------------------------------------------------------
        // 3. KILN DRAKE: 6 Titan Legs + Volcanic Chimneys + Caldera Horn-Crown
        // ------------------------------------------------------------------
        static bool MorphKilnDrake(Shape shape, int tier)
        {
            var body = FindElement(shape.Elements, "Body");
            var head = FindElement(shape.Elements, "Head");
            var hornL = FindElement(shape.Elements, "HornL");
            var hornR = FindElement(shape.Elements, "HornR");
            var tail1 = FindElement(shape.Elements, "Tail1");
            var tailSpike = FindElement(shape.Elements, "TailSpike");

            // Tier 1+: Paired secondary swept brow-horns + glowing dorsal vents on Tail1
            if (head != null && hornL != null && hornR != null)
            {
                var h2L = CloneWithPrefix(hornL, "ElderHorn2L");
                TranslateElement(h2L, 1.4, 0.6, 0.9);
                h2L.RotationX += 18.0;
                h2L.RotationZ += 22.0;
                ScaleBoxInPlace(h2L, 0.85, 1.15, 0.85);

                var h2R = CloneWithPrefix(hornR, "ElderHorn2R");
                TranslateElement(h2R, 1.4, 0.6, -0.9);
                h2R.RotationX -= 18.0;
                h2R.RotationZ += 22.0;
                ScaleBoxInPlace(h2R, 0.85, 1.15, 0.85);
                AddChildren(head, h2L, h2R);

                if (tier >= 3)
                {
                    // Ancient Forge-Colossus: towering twin caldera crown spires!
                    var crownL = CloneWithPrefix(hornL, "ElderCalderaL");
                    TranslateElement(crownL, -0.8, 1.4, 0.2);
                    ScaleBoxInPlace(crownL, 1.1, 1.45, 1.1);
                    crownL.RotationZ -= 14.0;

                    var crownR = CloneWithPrefix(hornR, "ElderCalderaR");
                    TranslateElement(crownR, -0.8, 1.4, -0.2);
                    ScaleBoxInPlace(crownR, 1.1, 1.45, 1.1);
                    crownR.RotationZ -= 14.0;
                    AddChildren(head, crownL, crownR);
                }
            }

            // Tier 2+: Sprout 3rd pair of heavy mid-flank titan legs (6 legs total!) + volcanic shoulder chimneys
            if (tier >= 2 && body != null)
            {
                var legL = FindElement(shape.Elements, "LegFL");
                var legR = FindElement(shape.Elements, "LegFR");
                if (legL != null && legR != null)
                {
                    var midL = CloneWithPrefix(legL, "ElderMidLegL");
                    var midR = CloneWithPrefix(legR, "ElderMidLegR");
                    TranslateElement(midL, 4.6, 0.0, 0.3);
                    TranslateElement(midR, 4.6, 0.0, -0.3);
                    AddChildren(body, midL, midR);
                }

                if (hornL != null)
                {
                    // Volcanic basalt dorsal chimney stacks along back!
                    for (int i = 0; i < (tier >= 3 ? 3 : 2); i++)
                    {
                        var ventL = CloneWithPrefix(hornL, $"ElderChimneyL{i}");
                        SetBoxAt(ventL, 2.2 + i * 4.4, 6.8, 7.6, 2.0, 3.6 + (tier - 1) * 0.8, 2.0);
                        ventL.RotationX = 16.0;
                        ventL.RotationZ = 18.0;

                        var ventR = CloneWithPrefix(hornL, $"ElderChimneyR{i}");
                        SetBoxAt(ventR, 2.2 + i * 4.4, 6.8, 0.2, 2.0, 3.6 + (tier - 1) * 0.8, 2.0);
                        ventR.RotationX = -16.0;
                        ventR.RotationZ = 18.0;
                        AddChildren(body, ventL, ventR);
                    }
                }
            }

            // Tier 3: Double tail club-spikes on Tail1 & Tail3!
            if (tier >= 3 && tail1 != null && tailSpike != null)
            {
                var sp1 = CloneWithPrefix(tailSpike, "ElderTailCrest");
                SetBoxAt(sp1, 1.8, 4.0, 1.6, 3.6, 2.6, 2.2);
                sp1.RotationZ = 24.0;
                AddChildren(tail1, sp1);
            }

            return true;
        }

        // ------------------------------------------------------------------
        // 4. PRISM WYVERN: Tiered Amethyst Crown + Wing Crystal Spurs + 3-Prong Tail Fan
        // ------------------------------------------------------------------
        static bool MorphPrismWyvern(Shape shape, int tier)
        {
            var body = FindElement(shape.Elements, "Body");
            var head = FindElement(shape.Elements, "Head");
            var shard = FindElement(shape.Elements, "BackShard1");
            var tail3 = FindElement(shape.Elements, "Tail3");
            var tailCrys = FindElement(shape.Elements, "TailCrystal");
            var wingMidL = FindElement(shape.Elements, "WingL_Mid");
            var wingMidR = FindElement(shape.Elements, "WingR_Mid");

            if (head != null && shard != null)
            {
                var cL = CloneWithPrefix(shard, "ElderHeadPrismL");
                SetBoxAt(cL, 2.2, 3.6, 4.0, 2.6, 3.4, 1.4);
                cL.RotationX = 24.0;
                cL.RotationZ = 34.0;

                var cR = CloneWithPrefix(shard, "ElderHeadPrismR");
                SetBoxAt(cR, 2.2, 3.6, -0.2, 2.6, 3.4, 1.4);
                cR.RotationX = -24.0;
                cR.RotationZ = 34.0;
                AddChildren(head, cL, cR);
            }

            if (tier >= 2 && tail3 != null && tailCrys != null)
            {
                var fanL = CloneWithPrefix(tailCrys, "ElderTailFanL");
                fanL.RotationY = 34.0;
                TranslateElement(fanL, 0.0, 0.2, 1.2);

                var fanR = CloneWithPrefix(tailCrys, "ElderTailFanR");
                fanR.RotationY = -34.0;
                TranslateElement(fanR, 0.0, 0.2, -1.2);
                AddChildren(tail3, fanL, fanR);
            }

            if (tier >= 2 && wingMidL != null && wingMidR != null && shard != null)
            {
                var spurL = CloneWithPrefix(shard, "ElderWingSpurL");
                SetBoxAt(spurL, -2.4, 0.4, 5.2, 4.6, 1.4, 2.2);
                spurL.RotationY = 22.0;
                AddChildren(wingMidL, spurL);

                var spurR = CloneWithPrefix(shard, "ElderWingSpurR");
                // WingR_Mid spans local Z [0.0, 12.0] (tip=0, root=12); mirror WingL_Mid [5.2, 7.4] cleanly to [4.6, 6.8]
                SetBoxAt(spurR, -2.4, 0.4, 4.6, 4.6, 1.4, 2.2);
                spurR.RotationY = -22.0;
                AddChildren(wingMidR, spurR);
            }

            if (tier >= 3 && body != null && shard != null)
            {
                // Ancient Prism Monarch: luminous dorsal crystal crown placed strictly clear of Saddle (x=2.8..11.4)!
                var frontCrest = CloneWithPrefix(shard, "ElderMonarchShard0");
                SetBoxAt(frontCrest, -0.4, 5.8, 2.7, 2.8, 4.8, 2.0);
                frontCrest.RotationZ = 24.0;

                var rearCrestL = CloneWithPrefix(shard, "ElderMonarchShard1");
                SetBoxAt(rearCrestL, 11.6, 5.8, 4.3, 2.8, 4.4, 1.6);
                rearCrestL.RotationX = 18.0;
                rearCrestL.RotationZ = 34.0;

                var rearCrestR = CloneWithPrefix(shard, "ElderMonarchShard2");
                SetBoxAt(rearCrestR, 11.6, 5.8, 1.5, 2.8, 4.4, 1.6);
                rearCrestR.RotationX = -18.0;
                rearCrestR.RotationZ = 34.0;

                AddChildren(body, frontCrest, rearCrestL, rearCrestR);
            }

            return true;
        }

        // ------------------------------------------------------------------
        // 5. MOSSBACK: 6 Pillar Legs + Towering Living Mushroom-Tree Grove on Shell!
        // ------------------------------------------------------------------
        static bool MorphMossback(Shape shape, int tier)
        {
            var body = FindElement(shape.Elements, "Body");
            var head = FindElement(shape.Elements, "Head");
            var shroom = FindElement(shape.Elements, "ShroomBig_Stem");
            var fern = FindElement(shape.Elements, "Fern1");
            var legFL = FindElement(shape.Elements, "LegFL");
            var legFR = FindElement(shape.Elements, "LegFR");
            var hornL = FindElement(shape.Elements, "HornL");
            var hornR = FindElement(shape.Elements, "HornR");

            if (body == null) return false;

            // Tier 1+: Extra glowing shell mushrooms & fern ring
            if (shroom != null)
            {
                var s1 = CloneWithPrefix(shroom, "ElderShroomA");
                TranslateElement(s1, -3.4, -0.4, 1.6);
                ScaleBoxInPlace(s1, 1.15, 1.25, 1.15);

                var s2 = CloneWithPrefix(shroom, "ElderShroomB");
                TranslateElement(s2, 2.4, -0.6, -3.2);
                ScaleBoxInPlace(s2, 1.10, 1.15, 1.10);
                AddChildren(body, s1, s2);
            }
            if (fern != null)
            {
                var f1 = CloneWithPrefix(fern, "ElderFernA");
                TranslateElement(f1, 6.4, -0.2, 5.2);
                var f2 = CloneWithPrefix(fern, "ElderFernB");
                TranslateElement(f2, -1.2, -0.4, 4.6);
                AddChildren(body, f1, f2);
            }

            // Tier 2+: Sprout 3rd pair of heavy mid-shell pillar legs (6 legs total!) + branched elder horns
            if (tier >= 2 && legFL != null && legFR != null)
            {
                var midL = CloneWithPrefix(legFL, "ElderMidLegL");
                var midR = CloneWithPrefix(legFR, "ElderMidLegR");
                TranslateElement(midL, 4.7, 0.0, 0.2);
                TranslateElement(midR, 4.7, 0.0, -0.2);
                AddChildren(body, midL, midR);
            }

            if (tier >= 2 && head != null && hornL != null && hornR != null)
            {
                var h2L = CloneWithPrefix(hornL, "ElderBrowHornL");
                TranslateElement(h2L, 1.4, 0.8, 0.6);
                h2L.RotationX = 24.0;
                var h2R = CloneWithPrefix(hornR, "ElderBrowHornR");
                TranslateElement(h2R, 1.4, 0.8, -0.6);
                h2R.RotationX = -24.0;
                AddChildren(head, h2L, h2R);
            }

            // Tier 3 (Ancient World-Shell): Towering centerpiece glowing canopy mushroom-tree on ShellDome2!
            if (tier >= 3 && shroom != null)
            {
                var giant = CloneWithPrefix(shroom, "ElderWorldTree");
                SetBoxAt(giant, 6.2, 11.2, 5.2, 2.2, 5.6, 2.2);
                if (giant.Children != null && giant.Children.Length > 0)
                {
                    var cap = giant.Children[0];
                    SetBoxAt(cap, -2.8, 5.2, -2.8, 7.8, 2.6, 7.8);
                }
                AddChildren(body, giant);
            }

            return true;
        }

        // ------------------------------------------------------------------
        // 6. BOREAL DRAGON: Branching Frost-Crystal Crown + Glacial Wing-Spurs + Icy Tail Spikes
        // ------------------------------------------------------------------
        static bool MorphBorealDragon(Shape shape, int tier)
        {
            var body = FindElement(shape.Elements, "Body");
            var ridge = FindElement(shape.Elements, "BackRidge1");
            var wingMidL = FindElement(shape.Elements, "WingL_Mid");
            var wingMidR = FindElement(shape.Elements, "WingR_Mid");
            var tail3 = FindElement(shape.Elements, "Tail3");
            var tail4 = FindElement(shape.Elements, "Tail4");
            var tailPlume = FindElement(shape.Elements, "TailPlume");

            // Tier 1+: Branching translucent frost-crown antler tines!
            GrowDragonAntlerCrown(shape, "AntlerL", "AntlerR", tier);

            // Tier 2+: Glacial wing-spurs along mid-wing spars + serrated icy tail spikes!
            if (tier >= 2 && wingMidL != null && wingMidR != null && ridge != null)
            {
                var spurL = CloneWithPrefix(ridge, "ElderFrostWingSpurL");
                SetBoxAt(spurL, -2.6, 0.4, 5.6, 4.8, 1.4, 2.4);
                spurL.RotationY = 24.0;
                AddChildren(wingMidL, spurL);

                var spurR = CloneWithPrefix(ridge, "ElderFrostWingSpurR");
                // WingR_Mid spans local Z [0.0, 14.4]; mirror WingL_Mid [5.6, 8.0] cleanly to [6.4, 8.8]
                SetBoxAt(spurR, -2.6, 0.4, 6.4, 4.8, 1.4, 2.4);
                spurR.RotationY = -24.0;
                AddChildren(wingMidR, spurR);
            }

            if (tier >= 2 && tail3 != null && ridge != null)
            {
                var spL = CloneWithPrefix(ridge, "ElderIceTailSpikeL");
                SetBoxAt(spL, 2.2, 2.2, 2.6, 3.6, 2.8, 1.3);
                spL.RotationX = 28.0;
                spL.RotationZ = 30.0;

                var spR = CloneWithPrefix(ridge, "ElderIceTailSpikeR");
                SetBoxAt(spR, 2.2, 2.2, -0.7, 3.6, 2.8, 1.3);
                spR.RotationX = -28.0;
                spR.RotationZ = 30.0;
                AddChildren(tail3, spL, spR);
            }

            // Tier 3: Ancient Blizzard Sovereign — towering dorsal glacial crests placed clear of Saddle (x=4.4..13.2) + triple frost-plume tail fan!
            if (tier >= 3 && body != null && ridge != null)
            {
                double[] crestX = { 0.8, 13.6, 16.4 };
                for (int i = 0; i < crestX.Length; i++)
                {
                    var crest = CloneWithPrefix(ridge, $"ElderGlacierCrest{i}");
                    SetBoxAt(crest, crestX[i], 7.2, 3.5, 3.2, 5.2 - i * 0.4, 2.2);
                    crest.RotationZ = 24.0 + i * 5.0;
                    AddChildren(body, crest);
                }
            }

            if (tier >= 3 && tail4 != null && tailPlume != null)
            {
                var fanL = CloneWithPrefix(tailPlume, "ElderFrostFanL");
                fanL.RotationY = 32.0;
                TranslateElement(fanL, 0.0, 0.2, 1.2);

                var fanR = CloneWithPrefix(tailPlume, "ElderFrostFanR");
                fanR.RotationY = -32.0;
                TranslateElement(fanR, 0.0, 0.2, -1.2);
                AddChildren(tail4, fanL, fanR);
            }

            return true;
        }

        // ------------------------------------------------------------------
        // 7. SIROCCO DRAKE: Curved Canyon Horns + Tall Solar Sail-Crests + Twin Tail Streamers
        // ------------------------------------------------------------------
        static bool MorphSiroccoDrake(Shape shape, int tier)
        {
            var body = FindElement(shape.Elements, "Body");
            var sail = FindElement(shape.Elements, "BackSail1");
            var wingMidL = FindElement(shape.Elements, "WingL_Mid");
            var wingMidR = FindElement(shape.Elements, "WingR_Mid");
            var tail4 = FindElement(shape.Elements, "Tail4");
            var tailSail = FindElement(shape.Elements, "TailSail");

            // Tier 1+: Sweeping branched desert canyon horns + taller solar dorsal crest
            GrowDragonAntlerCrown(shape, "HornL", "HornR", tier);

            if (body != null && sail != null)
            {
                // Keep solar crests strictly clear of Saddle / Rider seat footprint (x=3.4..11.8)!
                double[] sailX = tier >= 3 ? new[] { 0.2, 12.2, 15.0 } : new[] { 0.2, 12.2 };
                for (int i = 0; i < sailX.Length; i++)
                {
                    var crest = CloneWithPrefix(sail, $"ElderSunSail{i}");
                    SetBoxAt(crest, sailX[i], 5.8, 3.0, 3.0, 4.4 + tier * 0.6 - i * 0.3, 1.6);
                    crest.RotationZ = 22.0 + i * 4.0;
                    AddChildren(body, crest);
                }
            }

            // Tier 2+: Extended golden desert wing-sails & twin tail streamers!
            if (tier >= 2 && wingMidL != null && wingMidR != null && sail != null)
            {
                var wL = CloneWithPrefix(sail, "ElderSunWingSpurL");
                SetBoxAt(wL, -2.4, 0.3, 6.4, 4.4, 1.2, 2.2);
                wL.RotationY = 20.0;
                AddChildren(wingMidL, wL);

                var wR = CloneWithPrefix(sail, "ElderSunWingSpurR");
                // WingR_Mid spans local Z [0.0, 14.8]; mirror WingL_Mid [6.4, 8.6] cleanly to [6.2, 8.4]
                SetBoxAt(wR, -2.4, 0.3, 6.2, 4.4, 1.2, 2.2);
                wR.RotationY = -20.0;
                AddChildren(wingMidR, wR);
            }

            if (tier >= 2 && tail4 != null && tailSail != null)
            {
                var strL = CloneWithPrefix(tailSail, "ElderTailStreamerL");
                strL.RotationY = 28.0;
                TranslateElement(strL, 0.2, 0.1, 1.1);

                var strR = CloneWithPrefix(tailSail, "ElderTailStreamerR");
                strR.RotationY = -28.0;
                TranslateElement(strR, 0.2, 0.1, -1.1);
                AddChildren(tail4, strL, strR);
            }

            return true;
        }

        // ------------------------------------------------------------------
        // 8. TEMPEST LEVIATHAN: Sea-Crown Horns + Swept Barbels + Hydrofoil Spurs + Multi-Vane Fluke
        // ------------------------------------------------------------------
        static bool MorphTempestLeviathan(Shape shape, int tier)
        {
            var body = FindElement(shape.Elements, "Body");
            var head = FindElement(shape.Elements, "Head");
            var barbelL = FindElement(shape.Elements, "BarbelL");
            var barbelR = FindElement(shape.Elements, "BarbelR");
            var backFin = FindElement(shape.Elements, "BackFin1");
            var wingMidL = FindElement(shape.Elements, "WingL_Mid");
            var wingMidR = FindElement(shape.Elements, "WingR_Mid");
            var tail1 = FindElement(shape.Elements, "Tail1");
            var tail4 = FindElement(shape.Elements, "Tail4");
            var tailFluke = FindElement(shape.Elements, "TailFluke");

            // Tier 1+: Branched aqua sea-crown horns + swept glowing ocean-crest barbels
            GrowDragonAntlerCrown(shape, "HornL", "HornR", tier);

            if (head != null && barbelL != null && barbelR != null)
            {
                var bL = CloneWithPrefix(barbelL, "ElderBarbelL");
                TranslateElement(bL, -0.8, -0.9, 0.6);
                ScaleBoxInPlace(bL, 1.1, 1.45, 1.0);
                bL.RotationZ += 16.0;

                var bR = CloneWithPrefix(barbelR, "ElderBarbelR");
                TranslateElement(bR, -0.8, -0.9, -0.6);
                ScaleBoxInPlace(bR, 1.1, 1.45, 1.0);
                bR.RotationZ += 16.0;
                AddChildren(head, bL, bR);
            }

            // Tier 2+: Symmetric hydrofoil wing-fin spurs (positive local Z in WingR_Mid!) + tall dorsal sea-sails clear of Saddle (x=4.2..12.8)
            if (tier >= 2 && wingMidL != null && wingMidR != null && backFin != null)
            {
                var spurL = CloneWithPrefix(backFin, "ElderHydroSpurL");
                SetBoxAt(spurL, -2.6, 0.4, 6.0, 4.8, 1.3, 2.4);
                spurL.RotationY = 22.0;
                AddChildren(wingMidL, spurL);

                var spurR = CloneWithPrefix(backFin, "ElderHydroSpurR");
                // WingR_Mid spans local Z [0.0, 14.8]; mirror WingL_Mid [6.0, 8.4] cleanly to [6.4, 8.8]
                SetBoxAt(spurR, -2.6, 0.4, 6.4, 4.8, 1.3, 2.4);
                spurR.RotationY = -22.0;
                AddChildren(wingMidR, spurR);
            }

            if (tier >= 2 && body != null && backFin != null)
            {
                // Keep every dorsal sea-sail strictly outside Saddle footprint (x=4.2..12.8)!
                double[] sailX = { 0.4, 13.4 };
                for (int i = 0; i < sailX.Length; i++)
                {
                    var crest = CloneWithPrefix(backFin, $"ElderSeaSail{i}");
                    SetBoxAt(crest, sailX[i], 6.4, 3.3, 3.0, 4.6 + tier * 0.5, 1.8);
                    crest.RotationZ = 24.0 + i * 4.0;
                    AddChildren(body, crest);
                }
            }

            // Tier 3: Ancient Maelstrom Sovereign — elevated dorsal tail-sail on Tail1 + triple-vane rudder fluke!
            if (tier >= 3 && tail1 != null && backFin != null)
            {
                var tSail = CloneWithPrefix(backFin, "ElderTailSeaSail");
                SetBoxAt(tSail, 1.6, 4.0, 1.7, 3.8, 4.8, 1.6);
                tSail.RotationZ = 26.0;
                AddChildren(tail1, tSail);
            }

            if (tier >= 3 && tail4 != null && tailFluke != null)
            {
                var flukeL = CloneWithPrefix(tailFluke, "ElderFlukeL");
                flukeL.RotationY = 28.0;
                TranslateElement(flukeL, 0.2, 0.2, 1.2);

                var flukeR = CloneWithPrefix(tailFluke, "ElderFlukeR");
                flukeR.RotationY = -28.0;
                TranslateElement(flukeR, 0.2, 0.2, -1.2);
                AddChildren(tail4, flukeL, flukeR);
            }

            return true;
        }

        // ------------------------------------------------------------------
        // 9. BOGSTALKER: Branched Reed-Antlers + Double Lantern Throat Sacs + Moss Frills + Armored Tail
        // ------------------------------------------------------------------
        static bool MorphBogstalker(Shape shape, int tier)
        {
            var body = FindElement(shape.Elements, "Body");
            var neck = FindElement(shape.Elements, "Neck");
            var lanternL = FindElement(shape.Elements, "ThroatLanternL");
            var lanternR = FindElement(shape.Elements, "ThroatLanternR");
            var backCrest = FindElement(shape.Elements, "BackCrest1");
            var tail1 = FindElement(shape.Elements, "Tail1");
            var tail2 = FindElement(shape.Elements, "Tail2");
            var tail3 = FindElement(shape.Elements, "Tail3");
            var tailBud = FindElement(shape.Elements, "TailGlowBud");

            // Tier 1+: Branched elder reed-antlers + double-tiered glowing marsh-lantern throat sacs
            GrowDragonAntlerCrown(shape, "AntlerL", "AntlerR", tier);

            if (neck != null && lanternL != null && lanternR != null)
            {
                var sacL = CloneWithPrefix(lanternL, "ElderLanternL");
                TranslateElement(sacL, -1.2, -1.2, 0.5);
                ScaleBoxInPlace(sacL, 1.12, 1.18, 1.05);

                var sacR = CloneWithPrefix(lanternR, "ElderLanternR");
                TranslateElement(sacR, -1.2, -1.2, -0.5);
                ScaleBoxInPlace(sacR, 1.12, 1.18, 1.05);
                AddChildren(neck, sacL, sacR);
            }

            // Tier 2+: Paired lateral moss-frills strictly clear of Saddle (x=5.0..13.4) + armored dorsal tail ridge
            if (tier >= 2 && body != null && backCrest != null)
            {
                var frillL = CloneWithPrefix(backCrest, "ElderMossFrillL");
                SetBoxAt(frillL, 0.6, 5.4, 8.4, 3.4, 3.6, 1.8);
                frillL.RotationX = 24.0;
                frillL.RotationZ = 14.0;

                var frillR = CloneWithPrefix(backCrest, "ElderMossFrillR");
                SetBoxAt(frillR, 0.6, 5.4, -0.2, 3.4, 3.6, 1.8);
                frillR.RotationX = -24.0;
                frillR.RotationZ = 14.0;

                var shoulderCrest = CloneWithPrefix(backCrest, "ElderShoulderMoss");
                SetBoxAt(shoulderCrest, 0.8, 8.2, 3.6, 3.2, 3.6 + tier * 0.4, 2.8);
                shoulderCrest.RotationZ = 16.0;

                var rumpCrest = CloneWithPrefix(backCrest, "ElderRumpMoss");
                SetBoxAt(rumpCrest, 13.8, 8.0, 3.6, 2.6, 3.4 + tier * 0.4, 2.8);
                rumpCrest.RotationZ = 22.0;

                AddChildren(body, frillL, frillR, shoulderCrest, rumpCrest);
            }

            if (tier >= 2 && backCrest != null)
            {
                if (tail1 != null)
                {
                    var tr1 = CloneWithPrefix(backCrest, "ElderTailRidge1");
                    SetBoxAt(tr1, 2.0, 5.0, 1.9, 4.4, 3.0, 2.2);
                    tr1.RotationZ = 18.0;
                    AddChildren(tail1, tr1);
                }
                if (tail2 != null)
                {
                    var tr2 = CloneWithPrefix(backCrest, "ElderTailRidge2");
                    SetBoxAt(tr2, 1.8, 3.6, 1.3, 4.0, 2.6, 1.7);
                    tr2.RotationZ = 20.0;
                    AddChildren(tail2, tr2);
                }
            }

            // Tier 3: Ancient Fen Patriarch — twin glowing rump lantern buds (clear of Saddle x=5.0..13.4) + twin glowing tail-tip lanterns!
            if (tier >= 3 && body != null && tailBud != null)
            {
                var rBudL = CloneWithPrefix(tailBud, "ElderRumpLanternL");
                SetBoxAt(rBudL, 14.0, 7.6, 6.4, 2.4, 2.8, 1.6);
                rBudL.RotationX = 18.0;

                var rBudR = CloneWithPrefix(tailBud, "ElderRumpLanternR");
                SetBoxAt(rBudR, 14.0, 7.6, 2.0, 2.4, 2.8, 1.6);
                rBudR.RotationX = -18.0;
                AddChildren(body, rBudL, rBudR);
            }

            if (tier >= 3 && tail3 != null && tailBud != null)
            {
                var tBudL = CloneWithPrefix(tailBud, "ElderTailBudL");
                tBudL.RotationY = 26.0;
                TranslateElement(tBudL, 0.2, 0.3, 0.9);

                var tBudR = CloneWithPrefix(tailBud, "ElderTailBudR");
                tBudR.RotationY = -26.0;
                TranslateElement(tBudR, 0.2, 0.3, -0.9);
                AddChildren(tail3, tBudL, tBudR);
            }

            return true;
        }

        // ------------------------------------------------------------------
        // 10. PYROCLAST WYVERN: Branched Obsidian Anvil-Horns + Symmetric Volcanic Wing-Spurs + Triple-Flail Mace
        // ------------------------------------------------------------------
        static bool MorphPyroclastWyvern(Shape shape, int tier)
        {
            var body = FindElement(shape.Elements, "Body");
            var backVent = FindElement(shape.Elements, "BackFin1");
            var wingMidL = FindElement(shape.Elements, "WingL_Mid");
            var wingMidR = FindElement(shape.Elements, "WingR_Mid");
            var tail1 = FindElement(shape.Elements, "Tail1");
            var tail4 = FindElement(shape.Elements, "Tail4");
            var tailFlail = FindElement(shape.Elements, "TailFluke");

            // Tier 1+: Branched obsidian anvil-horns
            GrowDragonAntlerCrown(shape, "HornL", "HornR", tier);

            // Tier 2+: Symmetric obsidian wing-spurs (WingR_Mid local Z [0.0, 14.8], mirror [6.0, 8.4] -> [6.4, 8.8]) + saddle-clear magma chimneys
            if (tier >= 2 && wingMidL != null && wingMidR != null && backVent != null)
            {
                var spurL = CloneWithPrefix(backVent, "ElderPyroSpurL");
                SetBoxAt(spurL, -2.6, 0.4, 6.0, 4.8, 1.4, 2.4);
                spurL.RotationY = 22.0;
                AddChildren(wingMidL, spurL);

                var spurR = CloneWithPrefix(backVent, "ElderPyroSpurR");
                SetBoxAt(spurR, -2.6, 0.4, 6.4, 4.8, 1.4, 2.4);
                spurR.RotationY = -22.0;
                AddChildren(wingMidR, spurR);
            }

            if (tier >= 2 && body != null && backVent != null)
            {
                // Keep magma chimneys strictly clear of Saddle (x=4.2..12.8)!
                double[] ventX = { 0.4, 13.4 };
                for (int i = 0; i < ventX.Length; i++)
                {
                    var crest = CloneWithPrefix(backVent, $"ElderMagmaChimney{i}");
                    SetBoxAt(crest, ventX[i], 6.4, 3.2, 3.0, 4.8 + tier * 0.5, 2.0);
                    crest.RotationZ = 22.0 + i * 5.0;
                    AddChildren(body, crest);
                }
            }

            // Tier 3: Ancient Caldera Sovereign — dorsal basalt ridge on Tail1 + triple molten tail-flail spikes!
            if (tier >= 3 && tail1 != null && backVent != null)
            {
                var tRidge = CloneWithPrefix(backVent, "ElderTailBasaltCrest");
                SetBoxAt(tRidge, 1.6, 4.0, 1.7, 3.8, 4.6, 1.8);
                tRidge.RotationZ = 24.0;
                AddChildren(tail1, tRidge);
            }

            if (tier >= 3 && tail4 != null && tailFlail != null)
            {
                var flailL = CloneWithPrefix(tailFlail, "ElderFlailL");
                flailL.RotationY = 30.0;
                TranslateElement(flailL, 0.2, 0.2, 1.2);

                var flailR = CloneWithPrefix(tailFlail, "ElderFlailR");
                flailR.RotationY = -30.0;
                TranslateElement(flailR, 0.2, 0.2, -1.2);
                AddChildren(tail4, flailL, flailR);
            }

            return true;
        }

        // ------------------------------------------------------------------
        // 11. CANOPY STAG-DRAKE: Royal Amber Antlers + Symmetric Leaf-Vein Wing-Spurs + Twin Feathered Rudders
        // ------------------------------------------------------------------
        static bool MorphCanopyStag(Shape shape, int tier)
        {
            var body = FindElement(shape.Elements, "Body");
            var crestRef = FindElement(shape.Elements, "BackFin1");
            var wingMidL = FindElement(shape.Elements, "WingL_Mid");
            var wingMidR = FindElement(shape.Elements, "WingR_Mid");
            var tail4 = FindElement(shape.Elements, "Tail4");
            var tailRudder = FindElement(shape.Elements, "TailFluke");

            // Tier 1+: Branched royal amber-resin antler rack!
            GrowDragonAntlerCrown(shape, "HornL", "HornR", tier);

            // Tier 2+: Symmetric leaf-veined gliding wing-spurs + mossy dorsal crests clear of Saddle (x=4.2..12.8)!
            if (tier >= 2 && wingMidL != null && wingMidR != null && crestRef != null)
            {
                var spurL = CloneWithPrefix(crestRef, "ElderCanopySpurL");
                SetBoxAt(spurL, -2.4, 0.4, 6.0, 4.6, 1.2, 2.2);
                spurL.RotationY = 20.0;
                AddChildren(wingMidL, spurL);

                var spurR = CloneWithPrefix(crestRef, "ElderCanopySpurR");
                // WingR_Mid spans local Z [0.0, 14.8]; mirror [6.0, 8.2] cleanly to [6.6, 8.8]
                SetBoxAt(spurR, -2.4, 0.4, 6.6, 4.6, 1.2, 2.2);
                spurR.RotationY = -20.0;
                AddChildren(wingMidR, spurR);
            }

            if (tier >= 2 && body != null && crestRef != null)
            {
                double[] mossX = { 0.4, 13.4 };
                for (int i = 0; i < mossX.Length; i++)
                {
                    var crest = CloneWithPrefix(crestRef, $"ElderCanopyCrest{i}");
                    SetBoxAt(crest, mossX[i], 6.4, 3.3, 2.8, 4.2 + tier * 0.4, 1.8);
                    crest.RotationZ = 22.0 + i * 4.0;
                    AddChildren(body, crest);
                }
            }

            // Tier 3: Ancient Redwood Patriarch — twin feathered tail-rudder plumes!
            if (tier >= 3 && tail4 != null && tailRudder != null)
            {
                var rL = CloneWithPrefix(tailRudder, "ElderRudderL");
                rL.RotationY = 28.0;
                TranslateElement(rL, 0.2, 0.2, 1.1);

                var rR = CloneWithPrefix(tailRudder, "ElderRudderR");
                rR.RotationY = -28.0;
                TranslateElement(rR, 0.2, 0.2, -1.1);
                AddChildren(tail4, rL, rR);
            }

            return true;
        }

        // ------------------------------------------------------------------
        // Shared Procedural Geometry Helpers
        // ------------------------------------------------------------------

        static List<string> InsertSerpentineSegments(
            Shape shape,
            ShapeElement lastBaseSeg,
            string plumeName,
            ShapeElement donorSeg,
            int count,
            int basePhaseOffset)
        {
            var addedNames = new List<string>();
            if (count <= 0 || lastBaseSeg.Children == null) return addedNames;

            // Detach TailPlume from lastBaseSeg so we can splice ElderSeg1..N smoothly in front of it!
            ShapeElement plume = null;
            var keptChildren = new List<ShapeElement>();
            foreach (var ch in lastBaseSeg.Children)
            {
                if (ch.Name == plumeName) plume = ch;
                else keptChildren.Add(ch);
            }
            if (plume == null) return addedNames;

            // Find dorsal fin donor child inside donorSeg (e.g. Fin_Seg8 or Fin2)
            ShapeElement finDonor = donorSeg.Children?.FirstOrDefault(c =>
                c.Name != null && (c.Name.StartsWith("Fin", StringComparison.OrdinalIgnoreCase)));

            double curLen = SizeX(lastBaseSeg);
            double curH = SizeY(lastBaseSeg);
            double curW = SizeZ(lastBaseSeg);
            ShapeElement parent = lastBaseSeg;
            parent.Children = keptChildren.ToArray();

            for (int k = 1; k <= count; k++)
            {
                string segName = $"ElderSeg{k}";
                addedNames.Add(segName);

                // Gently taper each newly grown segment for a graceful serpentine tail
                double newLen = Math.Max(5.8, curLen * 0.96);
                double newH = Math.Max(2.2, curH * 0.95);
                double newW = Math.Max(2.0, curW * 0.94);

                double yOff = (curH - newH) * 0.45;
                double zOff = (curW - newW) * 0.50;
                double xStart = curLen - 0.8;

                var seg = CloneSingleBoxOnly(donorSeg, segName);
                seg.From = new[] { xStart, yOff, zOff };
                seg.To = new[] { xStart + newLen, yOff + newH, zOff + newW };
                seg.RotationOrigin = new[] { xStart + 0.4, yOff + newH * 0.5, zOff + newW * 0.5 };
                seg.RotationX = 0.0;
                seg.RotationY = 0.0;
                seg.RotationZ = 0.0;

                if (finDonor != null)
                {
                    var fin = CloneSingleBoxOnly(finDonor, $"Fin_{segName}");
                    fin.From = new[] { 0.6, newH - 0.6, newW * 0.36 };
                    fin.To = new[] { newLen + 0.4, newH + Math.Max(1.4, newH * 0.72), newW * 0.64 };
                    fin.RotationOrigin = new[] { 1.0, newH - 0.3, newW * 0.5 };
                    fin.RotationZ = -18.0;
                    AddChildren(seg, fin);
                }

                AddChildren(parent, seg);
                parent = seg;
                curLen = newLen;
                curH = newH;
                curW = newW;
            }

            // Re-attach TailPlume cleanly at the tip of the final newly grown ElderSeg!
            double pLen = SizeX(plume);
            double pH = SizeY(plume);
            double pW = SizeZ(plume);
            double pX = curLen - 0.5;
            double pY = (curH - pH) * 0.35;
            double pZ = (curW - pW) * 0.5;
            plume.From = new[] { pX, pY, pZ };
            plume.To = new[] { pX + pLen, pY + pH, pZ + pW };
            plume.RotationOrigin = new[] { pX + 0.3, pY + pH * 0.5, pZ + pW * 0.5 };
            AddChildren(parent, plume);

            return addedNames;
        }

        static void AttachBalancedLegPair(ShapeElement hostSeg, ShapeElement legDonorL, ShapeElement legDonorR, string prefix, double legScale)
        {
            double slen = SizeX(hostSeg);
            double sw = SizeZ(hostSeg);
            double xBase = Math.Max(0.8, slen * 0.25);

            double donorW = SizeZ(legDonorL);
            double inset = Math.Min(1.2, donorW * 0.48);

            var legL = CloneWithPrefix(legDonorL, prefix + "L");
            double dxL = xBase - (legL.From?[0] ?? 0.0);
            double dzL = (sw - inset) - (legL.From?[2] ?? 0.0);
            TranslateElement(legL, dxL, 0.0, dzL);
            legL.ScaleX = legL.ScaleY = legL.ScaleZ = legScale;

            var legR = CloneWithPrefix(legDonorR, prefix + "R");
            double dxR = xBase - (legR.From?[0] ?? 0.0);
            double dzR = (-donorW + inset) - (legR.From?[2] ?? 0.0);
            TranslateElement(legR, dxR, 0.0, dzR);
            legR.ScaleX = legR.ScaleY = legR.ScaleZ = legScale;

            AddChildren(hostSeg, legL, legR);
        }

        static void GrowDragonAntlerCrown(Shape shape, string antlerLName, string antlerRName, int tier)
        {
            var antL = FindElement(shape.Elements, antlerLName);
            var antR = FindElement(shape.Elements, antlerRName);
            if (antL == null || antR == null) return;

            var head = antL.ParentElement ?? FindElement(shape.Elements, "Head");
            if (head == null) return;

            // Sprout sweeping swept-back Elder antler forks!
            for (int b = 1; b <= Math.Min(2, tier); b++)
            {
                var forkL = CloneWithPrefix(antL, $"ElderCrownL{b}");
                TranslateElement(forkL, b * 1.1, b * 0.5, b * 0.6);
                forkL.RotationX += 16.0 * b;
                forkL.RotationZ += 16.0 * b;
                ScaleBoxInPlace(forkL, 0.9, 1.12 + 0.12 * b, 0.9);

                var forkR = CloneWithPrefix(antR, $"ElderCrownR{b}");
                TranslateElement(forkR, b * 1.1, b * 0.5, -b * 0.6);
                forkR.RotationX -= 16.0 * b;
                forkR.RotationZ += 16.0 * b;
                ScaleBoxInPlace(forkR, 0.9, 1.12 + 0.12 * b, 0.9);

                AddChildren(head, forkL, forkR);
            }
        }

        static void AttachFlankRibbons(ShapeElement host, ShapeElement donorL, ShapeElement donorR, string prefix)
        {
            double sw = SizeZ(host);
            double sh = SizeY(host);
            var rL = CloneSingleBoxOnly(donorL, prefix + "L");
            SetBoxAt(rL, 0.8, sh * 0.35, sw - 0.2, 8.2, 2.2, 1.6);
            rL.RotationX = 16.0;
            rL.RotationY = -12.0;

            var rR = CloneSingleBoxOnly(donorR, prefix + "R");
            SetBoxAt(rR, 0.8, sh * 0.35, -1.4, 8.2, 2.2, 1.6);
            rR.RotationX = -16.0;
            rR.RotationY = 12.0;
            AddChildren(host, rL, rR);
        }

        static void InjectSerpentineWaveAnimations(Shape shape, List<string> segNames, int baseIndex)
        {
            if (shape.Animations == null) return;
            foreach (var anim in shape.Animations)
            {
                if (anim?.KeyFrames == null) continue;
                bool isHover = string.Equals(anim.Code, "hover", StringComparison.OrdinalIgnoreCase);
                bool isFly = string.Equals(anim.Code, "fly", StringComparison.OrdinalIgnoreCase);
                if (!isHover && !isFly) continue;

                double ampY = isFly ? 15.0 : 11.0;
                double ampZ = isFly ? 7.5 : 5.5;
                int totalFrames = Math.Max(1, anim.QuantityFrames);

                for (int f = 0; f < anim.KeyFrames.Length; f++)
                {
                    var kf = anim.KeyFrames[f];
                    if (kf.Elements == null) continue;
                    double phaseDeg = (kf.Frame / (double)totalFrames) * 360.0;
                    for (int idx = 0; idx < segNames.Count; idx++)
                    {
                        double rad = (phaseDeg - (baseIndex + idx) * 36.0) * (Math.PI / 180.0);
                        kf.Elements[segNames[idx]] = new AnimationKeyFrameElement
                        {
                            RotationX = 0.0,
                            RotationY = Math.Sin(rad) * ampY,
                            RotationZ = Math.Cos(rad) * ampZ
                        };
                    }
                }
            }
        }

        static ShapeElement FindElement(ShapeElement[] roots, string name)
        {
            if (roots == null) return null;
            for (int i = 0; i < roots.Length; i++)
            {
                var el = roots[i];
                if (el == null) continue;
                if (string.Equals(el.Name, name, StringComparison.Ordinal)) return el;
                var hit = FindElement(el.Children, name);
                if (hit != null) return hit;
            }
            return null;
        }

        static ShapeElement CloneSingleBoxOnly(ShapeElement src, string newName)
        {
            var c = src.Clone();
            c.Name = newName;
            c.Children = null;
            c.AttachmentPoints = null;
            return c;
        }

        static ShapeElement CloneWithPrefix(ShapeElement src, string prefix)
        {
            var c = src.Clone();
            RenameRecursive(c, prefix, isRoot: true);
            return c;
        }

        static void RenameRecursive(ShapeElement el, string prefix, bool isRoot)
        {
            el.Name = isRoot ? prefix : $"{prefix}_{el.Name}";
            el.AttachmentPoints = null;
            if (el.Children == null) return;
            for (int i = 0; i < el.Children.Length; i++)
            {
                RenameRecursive(el.Children[i], prefix, isRoot: false);
            }
        }

        static void AddChildren(ShapeElement parent, params ShapeElement[] toAdd)
        {
            var list = parent.Children != null ? new List<ShapeElement>(parent.Children) : new List<ShapeElement>();
            foreach (var el in toAdd)
            {
                if (el == null) continue;
                el.ParentElement = parent;
                list.Add(el);
            }
            parent.Children = list.ToArray();
        }

        static void TranslateElement(ShapeElement el, double dx, double dy, double dz)
        {
            if (el.From != null) { el.From[0] += dx; el.From[1] += dy; el.From[2] += dz; }
            if (el.To != null) { el.To[0] += dx; el.To[1] += dy; el.To[2] += dz; }
            if (el.RotationOrigin != null) { el.RotationOrigin[0] += dx; el.RotationOrigin[1] += dy; el.RotationOrigin[2] += dz; }
        }

        static void SetBoxAt(ShapeElement el, double x, double y, double z, double sx, double sy, double sz)
        {
            el.From = new[] { x, y, z };
            el.To = new[] { x + sx, y + sy, z + sz };
            el.RotationOrigin = new[] { x + sx * 0.5, y + sy * 0.5, z + sz * 0.5 };
        }

        static void ScaleBoxInPlace(ShapeElement el, double fx, double fy, double fz)
        {
            if (el.From == null || el.To == null) return;
            double sx = (el.To[0] - el.From[0]) * fx;
            double sy = (el.To[1] - el.From[1]) * fy;
            double sz = (el.To[2] - el.From[2]) * fz;
            el.To[0] = el.From[0] + sx;
            el.To[1] = el.From[1] + sy;
            el.To[2] = el.From[2] + sz;
        }

        static double SizeX(ShapeElement el) => (el?.To != null && el?.From != null) ? Math.Abs(el.To[0] - el.From[0]) : 6.0;
        static double SizeY(ShapeElement el) => (el?.To != null && el?.From != null) ? Math.Abs(el.To[1] - el.From[1]) : 4.0;
        static double SizeZ(ShapeElement el) => (el?.To != null && el?.From != null) ? Math.Abs(el.To[2] - el.From[2]) : 4.0;
    }
}
