using System;
using System.Collections.Generic;
using System.Linq;
using Vintagestory.API.Client;
using Vintagestory.API.Common;
using Vintagestory.API.Common.Entities;
using Vintagestory.API.MathTools;

namespace Aetherkin
{
    /// <summary>
    /// Second-order damped harmonic spring for organic secondary motion, smooth banking,
    /// and pose inertialization. Stable across variable framerates via clamped substepping.
    /// </summary>
    public struct SpringFloat
    {
        public float Value;
        public float Velocity;

        public void Step(float target, float frequencyHz, float dampingRatio, float dt)
        {
            if (dt <= 0f || !float.IsFinite(dt) || !float.IsFinite(target)) return;
            if (!float.IsFinite(Value) || !float.IsFinite(Velocity))
            {
                Value = 0f;
                Velocity = 0f;
            }
            // A long frame is taken in several steps, so that stiff springs never overshoot, however slowly the game runs
            dt = Math.Min(dt, 0.25f);
            int steps = (int)Math.Ceiling(dt / 0.025f);
            float h = dt / steps;
            float omega = frequencyHz * (2f * (float)Math.PI);
            float omega2 = omega * omega;
            float twoZetaOmega = 2f * dampingRatio * omega;

            for (int i = 0; i < steps; i++)
            {
                float accel = (target - Value) * omega2 - Velocity * twoZetaOmega;
                Velocity += accel * h;
                Value += Velocity * h;
            }
            if (!float.IsFinite(Value) || !float.IsFinite(Velocity))
            {
                Value = 0f;
                Velocity = 0f;
            }
        }

        public void Impulse(float deltaVelocity)
        {
            Velocity += deltaVelocity;
        }

        public void AddOffset(float deltaValue, float deltaVelocity = 0f)
        {
            Value += deltaValue;
            Velocity += deltaVelocity;
        }
    }

    /// <summary>
    /// High-level contextual locomotion state driving transition bridges ("animation depends on
    /// your last animation"): e.g. Idle -> LaunchDrive -> Run -> SkidTurn -> PlantStop -> Idle,
    /// Sit -> StandUp -> Walk, Idle -> PivotStep -> Idle, Airborne -> LandingCrouch -> Idle,
    /// Fly -> AirbrakeFlare -> Hover.
    /// </summary>
    public enum AetherFlowState
    {
        Idle,
        Walk,
        Run,
        Sit,
        StandUp,
        PlantStop,
        Hover,
        Fly,
        AirbrakeFlare,
        Airborne,
        LaunchDrive,
        SkidTurn,
        PivotStep,
        LandingCrouch,
        Swim
    }

    /// <summary>
    /// One bone: springs that carry the rig's own motion, and a residual that takes up a break in the clip pose and lets
    /// it fade. The result goes into ElementPose.degOffX/Y/Z, on top of the clip.
    /// </summary>
    public sealed class ProceduralBone
    {
        public readonly string Name;
        public readonly ElementPose Pose;
        /// <summary>Which child to take at each step from the root. Clip frames have the same tree as the pose.</summary>
        public int[] Path;
        public SpringFloat TargetX, TargetY, TargetZ;
        public SpringFloat InertialX, InertialY, InertialZ;
        public float Freq;
        public float Damping;

        float lastOutX, lastOutY, lastOutZ;
        float lastClipX, lastClipY, lastClipZ;
        float clipVelX, clipVelY, clipVelZ;
        float goalNowX, goalNowY, goalNowZ;
        float pushZ;
        float stroke, strokeSpeed;
        bool hasClipSample;
        float resumed = -1f;
        float poseTime;

        public ProceduralBone(string name, ElementPose pose, float freq = 3.2f, float damping = 0.85f)
        {
            Name = name;
            Pose = pose;
            Freq = freq;
            Damping = damping;
        }

        /// <summary>
        /// Follows the clip pose of the frame before. Only when the blend broke (see AetherProceduralRig.BlendBroke) is the
        /// step taken up by the residual, less what the bone was already moving. A fast swing is not a break. This comes one
        /// frame after the break has been drawn, so it is the last resort: SyncAnimatorToPhysics keeps breaks from happening.
        /// </summary>
        public void ObserveClip(float dt, bool broke)
        {
            // The pose at hand moved during the frame before, so it took that frame's time and not this one's
            float span = poseTime;
            poseTime = dt;
            if (resumed == 0f) { resumed = Math.Max(span, 0.001f); return; } // a new shape has no pose yet
            if (resumed > 0f) { span += resumed; resumed = -1f; }
            float cx = Pose.degX, cy = Pose.degY, cz = Pose.degZ;
            if (hasClipSample)
            {
                float dx = WrapDeg(cx - lastClipX), dy = WrapDeg(cy - lastClipY), dz = WrapDeg(cz - lastClipZ);
                if (broke)
                {
                    InertialX.AddOffset(GameMath.Clamp(clipVelX * span - dx, -90f, 90f));
                    InertialY.AddOffset(GameMath.Clamp(clipVelY * span - dy, -90f, 90f));
                    InertialZ.AddOffset(GameMath.Clamp(clipVelZ * span - dz, -90f, 90f));
                }
                else if (span > 0f)
                {
                    clipVelX = dx / span; clipVelY = dy / span; clipVelZ = dz / span;
                }
            }
            lastClipX = cx; lastClipY = cy; lastClipZ = cz;
            hasClipSample = true;
        }

        /// <summary>Goes on from the same bone of the rig before, when the creature's shape was built again.</summary>
        public void ContinueFrom(ProceduralBone old)
        {
            TargetX = old.TargetX; TargetY = old.TargetY; TargetZ = old.TargetZ;
            goalNowX = old.goalNowX; goalNowY = old.goalNowY; goalNowZ = old.goalNowZ;
            pushZ = old.pushZ; poseTime = old.poseTime;
            InertialX = old.InertialX; InertialY = old.InertialY; InertialZ = old.InertialZ;
            lastClipX = old.lastClipX; lastClipY = old.lastClipY; lastClipZ = old.lastClipZ;
            clipVelX = old.clipVelX; clipVelY = old.clipVelY; clipVelZ = old.clipVelZ;
            hasClipSample = old.hasClipSample;
            resumed = 0f;
            Pose.degX = old.Pose.degX; Pose.degY = old.Pose.degY; Pose.degZ = old.Pose.degZ;
            Pose.degOffX = lastOutX = old.lastOutX; Pose.degOffY = lastOutY = old.lastOutY; Pose.degOffZ = lastOutZ = old.lastOutZ;
        }

        /// <param name="strokeX">Added as it is: motion that is already smooth and has to stay in time with the clip.</param>
        public void Drive(float goalX, float goalY, float goalZ, float dt, float inertialFreqHz = 3.2f, float strokeX = 0f)
        {
            // A goal that switches from one value to another would tug at the spring all at once; it comes in over a few frames
            float ease = 1f - (float)Math.Exp(-dt * 12f);
            goalNowX += (goalX - goalNowX) * ease;
            goalNowY += (goalY - goalNowY) * ease;
            goalNowZ += (goalZ - goalNowZ) * ease;
            TargetX.Step(goalNowX, Freq, Damping, dt);
            TargetY.Step(goalNowY, Freq, Damping, dt);
            TargetZ.Step(goalNowZ, Freq, Damping, dt);

            // A push comes in over a few frames as well
            InertialZ.Impulse(pushZ * ease);
            pushZ -= pushZ * ease;

            // The residual fades to zero without passing it
            InertialX.Step(0f, inertialFreqHz, 1.0f, dt);
            InertialY.Step(0f, inertialFreqHz, 1.0f, dt);
            InertialZ.Step(0f, inertialFreqHz, 1.0f, dt);

            float outX = GameMath.Clamp(TargetX.Value + InertialX.Value + strokeX, -78f, 78f);
            strokeSpeed = strokeX == 0f && stroke == 0f ? 0f : (strokeX - stroke) / Math.Max(dt, 0.001f);
            stroke = strokeX;
            float outY = GameMath.Clamp(TargetY.Value + InertialY.Value, -78f, 78f);
            float outZ = GameMath.Clamp(TargetZ.Value + InertialZ.Value, -78f, 78f);

            Pose.degOffX = outX;
            Pose.degOffY = outY;
            Pose.degOffZ = outZ;

            lastOutX = outX;
            lastOutY = outY;
            lastOutZ = outZ;
        }

        /// <summary>Drives purely inertialized bones (passive skeleton bones) so they never pop across clip switches.</summary>
        public void DriveInertialOnly(float dt, float inertialFreqHz = 3.2f)
        {
            InertialX.Step(0f, inertialFreqHz, 1.0f, dt);
            InertialY.Step(0f, inertialFreqHz, 1.0f, dt);
            InertialZ.Step(0f, inertialFreqHz, 1.0f, dt);

            float outX = GameMath.Clamp(InertialX.Value, -55f, 55f);
            float outY = GameMath.Clamp(InertialY.Value, -55f, 55f);
            float outZ = GameMath.Clamp(InertialZ.Value, -55f, 55f);

            Pose.degOffX = outX;
            Pose.degOffY = outY;
            Pose.degOffZ = outZ;

            lastOutX = outX;
            lastOutY = outY;
            lastOutZ = outZ;
        }

        /// <summary>The stroke ends here: what is left of it swings out instead of breaking off.</summary>
        public void EndStroke() { InertialX.AddOffset(stroke, strokeSpeed); stroke = strokeSpeed = 0f; }

        /// <summary>Puts the bone at exactly this turn. If the springs take over again, they go on from here.</summary>
        public void Put(float x, float y, float z)
        {
            Pose.degOffX = lastOutX = x; Pose.degOffY = lastOutY = y; Pose.degOffZ = lastOutZ = z;
            TargetX = new SpringFloat { Value = x }; TargetY = new SpringFloat { Value = y }; TargetZ = new SpringFloat { Value = z };
            goalNowX = x; goalNowY = y; goalNowZ = z;
            InertialX = InertialY = InertialZ = default;
        }

        /// <summary>A push that swings the bone out to nearly this angle and back.</summary>
        public void PushZ(float degrees, float inertialFreqHz) =>
            pushZ += degrees * (float)Math.E * inertialFreqHz * 2f * (float)Math.PI;

        public float InertialMagnitudeDeg =>
            (float)Math.Sqrt(InertialX.Value * InertialX.Value + InertialY.Value * InertialY.Value + InertialZ.Value * InertialZ.Value);

        public (float x, float y, float z) LastOutput => (lastOutX, lastOutY, lastOutZ);

        static float WrapDeg(float d)
        {
            if (!float.IsFinite(d)) return 0f;
            return (float)Math.IEEERemainder(d, 360.0);
        }
    }

    /// <summary>
    /// A tail, a serpent's body, a whisker. It follows the way its front end has gone: each link bends as sharply as the
    /// link ahead of it did when it was at the same place. A quick turn at speed runs down the body as a shallow curve,
    /// a slow tight one as a strong curl.
    /// </summary>
    public sealed class ProceduralSpringChain
    {
        public readonly ProceduralBone[] Links;
        public readonly float PitchDragGain;
        public readonly float SwayAmpDeg;
        public readonly float SwayFreqHz;
        public readonly float PhaseOffset;
        readonly float[] lengths; // of each link, in blocks at scale 1
        readonly float[] curve; // degrees of turn for each block of way, where each link is now
        readonly float length, mostTurnDeg;
        // The wave's own clock. Effort changes how fast it runs, never where it is.
        double phase;

        public ProceduralSpringChain(
            ProceduralBone[] links,
            float pitchDragGain = 0.25f,
            float swayAmpDeg = 4.5f,
            float swayFreqHz = 0.65f,
            float phaseOffset = 0f)
        {
            Links = links;
            PitchDragGain = pitchDragGain;
            SwayAmpDeg = swayAmpDeg;
            SwayFreqHz = swayFreqHz;
            PhaseOffset = phaseOffset;
            curve = new float[links.Length];
            lengths = links.Select(LengthOf).ToArray();
            length = Math.Max(0.1f, lengths.Sum());
            // A serpent may come round to a horseshoe, never to a ring that runs into its own head
            mostTurnDeg = links.Length >= 8 ? 150f : links.Length == 1 ? 45f : 75f;
        }

        static float LengthOf(ProceduralBone link)
        {
            var e = link?.Pose?.ForElement;
            if (e?.From == null || e.To == null) return 0.1f;
            return Math.Max(0.1f, (float)Enumerable.Range(0, 3).Max(axis => Math.Abs(e.To[axis] - e.From[axis])) / 16f);
        }

        public void ContinueFrom(ProceduralSpringChain old)
        {
            phase = old.phase;
            for (int i = 0; i < curve.Length; i++) curve[i] = old.curve[Math.Min(i, old.curve.Length - 1)];
        }

        /// <summary>In water the tail drives: how far it swings (degrees), and where it is in its stroke (0 to 1).</summary>
        public float Stroke, StrokeAt;

        public void Update(float dt, float turnRateDegPerSec, float speedBps, float scale, float fwdAccel, float vertVel, float speedRatio, float aeroEffort = 0f, bool ventingDive = false)
        {
            int count = Links.Length;
            bool longSerpent = count >= 8;
            float phaseStep = longSerpent ? 0.58f : 0.85f;
            // Wingless Lung dragons visibly accelerate S-wave aero-swimming thrust under heavy climb/headwind load, and tuck sleek when venting!
            float waveFreqMult = ventingDive ? 0.55f : (1f + aeroEffort * (longSerpent ? 0.85f : 0.35f));
            float waveAmpMult = ventingDive ? 0.38f : (1f + aeroEffort * (longSerpent ? 0.90f : 0.25f));
            if (!longSerpent && count > 2) waveAmpMult *= (float)Math.Sqrt(2.0 / count); // the same swing however many links share it

            phase = (phase + dt * SwayFreqHz * waveFreqMult * 2.0 * Math.PI) % (2.0 * Math.PI * 5.0); // five turns: the pitch wave runs at 0.8

            // On the spot there is no way to follow. The tail then trails through the air as if at a slow walk.
            float full = length * scale, trail = 0.6f + 0.3f * full;
            float way = (float)Math.Pow(Math.Pow(Math.Abs(speedBps), 4) + Math.Pow(trail, 4), 0.25);
            float ahead = -turnRateDegPerSec / way;
            float pitch = GameMath.Clamp((-fwdAccel * PitchDragGain - vertVel * (longSerpent ? 10f : 18f)) * (longSerpent ? count : 2.6f), longSerpent ? -70f : -45f, longSerpent ? 70f : 45f) / count;

            for (int i = 0; i < count; i++)
            {
                float link = lengths[i] * scale, here = curve[i];
                curve[i] = here + (ahead - here) * (1f - (float)Math.Exp(-way * dt / link));
                ahead = here;
                if (Links[i] == null) continue;

                float idxFactor = Math.Min(2.45f, 1f + i * (longSerpent ? 0.16f : 0.32f));
                float wavePhase = (float)phase + PhaseOffset - i * phaseStep;
                float swayY = (float)Math.Sin(wavePhase) * SwayAmpDeg * waveAmpMult * idxFactor * (1f + speedRatio * 0.35f);
                swayY -= Stroke * idxFactor * (float)Math.Sin(StrokeAt * 2 * Math.PI - (i + 1) * 0.9);
                float swayZ = (float)Math.Cos(wavePhase * 0.8f) * (SwayAmpDeg * 0.42f) * waveAmpMult * idxFactor;

                float turn = mostTurnDeg * (float)Math.Tanh(curve[i] * full / mostTurnDeg) * lengths[i] / length;
                Links[i].Drive(0f, turn + swayY, pitch + swayZ, dt);
            }
        }
    }

    /// <summary>Declarative rig profile so every Aetherkin species reuses one procedural animation engine.</summary>
    public sealed class AetherRigProfile
    {
        public bool IsFlyer;
        public bool AlignToTerrainSlope = true;
        public float SampleHalfLength = 0.55f;
        public float SpineTurnGain = 0.22f;
        public float BankRollGain = 0.35f;
        public float MaxBankDeg = 28f;
        public float BreathAmpDeg = 1.6f;
        public float BreathFreqHz = 0.42f;
        public float GazeRangeBlocks = 10f;

        public string BodyBone = "Body";
        public string AbdomenBone = "Abdomen";
        public string NeckBone = "Neck";
        public string HeadBone = "Head";
        public string LeftEarBone = "EarL";
        public string RightEarBone = "EarR";
        public string CollarBone = "CollarMedallion";

        // Flyer-specific bones
        public string[] LeftWingBones = Array.Empty<string>();
        public string[] RightWingBones = Array.Empty<string>();
        public string[] ExtraLeftWingBones = Array.Empty<string>();
        public string[] ExtraRightWingBones = Array.Empty<string>();
        public string LanternBone;

        // Trailing & head-mounted spring chains (tails, ribbons, whiskers, antennae)
        public string[][] TailChains = Array.Empty<string[]>();
        public string[][] HeadChains = Array.Empty<string[]>();

        public static AetherRigProfile Chronofox() => new()
        {
            IsFlyer = false,
            AlignToTerrainSlope = true,
            SampleHalfLength = 0.62f,
            SpineTurnGain = 0.24f,
            BankRollGain = 0.08f,
            MaxBankDeg = 10f,
            BreathAmpDeg = 1.7f,
            BreathFreqHz = 0.45f,
            TailChains = new[]
            {
                new[] { "TailL_Base", "TailL_Mid", "TailL_Tip", "TailL_Flame" },
                new[] { "TailR_Base", "TailR_Mid", "TailR_Tip", "TailR_Flame" },
            },
        };

        public static AetherRigProfile Glimmerkit() => new()
        {
            IsFlyer = false,
            AlignToTerrainSlope = true,
            SampleHalfLength = 0.42f,
            SpineTurnGain = 0.28f,
            BankRollGain = 0.07f,
            MaxBankDeg = 8f,
            BreathAmpDeg = 2.1f,
            BreathFreqHz = 0.62f,
            AbdomenBone = null,
            NeckBone = null,
            CollarBone = null,
            TailChains = new[]
            {
                new[] { "Tail_Base", "Tail_Mid", "Tail_Glow", "Tail_Flame" },
            },
        };

        public static AetherRigProfile GalewingManta() => new()
        {
            IsFlyer = true,
            AlignToTerrainSlope = false,
            SpineTurnGain = 0.14f,
            BankRollGain = 0.46f,
            MaxBankDeg = 32f,
            BreathAmpDeg = 1.2f,
            BreathFreqHz = 0.30f,
            GazeRangeBlocks = 14f,
            AbdomenBone = null,
            NeckBone = null,
            HeadBone = null,
            LeftEarBone = null,
            RightEarBone = null,
            CollarBone = null,
            LeftWingBones = new[] { "WingL_Inner", "WingL_Mid", "WingL_Tip" },
            RightWingBones = new[] { "WingR_Inner", "WingR_Mid", "WingR_Tip" },
            LanternBone = "BrassLantern",
            TailChains = new[]
            {
                new[] { "TailL_Base", "TailL_Tip" },
                new[] { "TailR_Base", "TailR_Tip" },
            },
        };

        public static AetherRigProfile SovereignWyrm() => new()
        {
            IsFlyer = true,
            AlignToTerrainSlope = false,
            SpineTurnGain = 0.22f,
            BankRollGain = 0.42f,
            MaxBankDeg = 32f,
            BreathAmpDeg = 1.2f,
            BreathFreqHz = 0.26f,
            GazeRangeBlocks = 28f,
            AbdomenBone = null,
            LeftEarBone = null,
            RightEarBone = null,
            CollarBone = null,
            TailChains = new[]
            {
                new[] { "Seg1", "Seg2", "Seg3", "Seg4", "Seg5", "Seg6", "Seg7", "Seg8", "Seg9", "Seg10", "ElderSeg1", "ElderSeg2", "ElderSeg3", "ElderSeg4", "ElderSeg5", "ElderSeg6", "TailPlume" },
            },
            HeadChains = new[]
            {
                new[] { "WhiskerL_Base", "WhiskerL_Tip" },
                new[] { "WhiskerR_Base", "WhiskerR_Tip" },
            },
        };

        public static AetherRigProfile Aurelung() => new()
        {
            IsFlyer = true,
            AlignToTerrainSlope = false,
            SpineTurnGain = 0.24f,
            BankRollGain = 0.50f,
            MaxBankDeg = 36f,
            BreathAmpDeg = 1.4f,
            BreathFreqHz = 0.34f,
            GazeRangeBlocks = 16f,
            AbdomenBone = null,
            LeftEarBone = null,
            RightEarBone = null,
            CollarBone = null,
            TailChains = new[]
            {
                new[] { "TailSeg1", "TailSeg2", "TailSeg3", "TailSeg4", "ElderSeg1", "ElderSeg2", "ElderSeg3", "ElderSeg4", "ElderSeg5", "TailPlume" },
            },
            HeadChains = new[]
            {
                new[] { "WhiskerL_Base", "WhiskerL_Tip" },
                new[] { "WhiskerR_Base", "WhiskerR_Tip" },
            },
        };

        public static AetherRigProfile PrismWyvern() => new()
        {
            IsFlyer = true,
            AlignToTerrainSlope = false,
            SpineTurnGain = 0.20f,
            BankRollGain = 0.48f,
            MaxBankDeg = 34f,
            BreathAmpDeg = 1.3f,
            BreathFreqHz = 0.36f,
            GazeRangeBlocks = 15f,
            AbdomenBone = null,
            LeftEarBone = null,
            RightEarBone = null,
            CollarBone = null,
            LeftWingBones = new[] { "WingL_Inner", "WingL_Mid", "WingL_Tip" },
            RightWingBones = new[] { "WingR_Inner", "WingR_Mid", "WingR_Tip" },
            TailChains = new[]
            {
                new[] { "Tail1", "Tail2", "Tail3" },
            },
        };

        public static AetherRigProfile Lumenmoth() => new()
        {
            IsFlyer = true,
            AlignToTerrainSlope = false,
            SpineTurnGain = 0.14f,
            BankRollGain = 0.38f,
            MaxBankDeg = 26f,
            BreathAmpDeg = 1.5f,
            BreathFreqHz = 0.40f,
            GazeRangeBlocks = 12f,
            NeckBone = null,
            LeftEarBone = null,
            RightEarBone = null,
            CollarBone = null,
            LeftWingBones = new[] { "WingL_Inner", "WingL_Outer" },
            RightWingBones = new[] { "WingR_Inner", "WingR_Outer" },
            ExtraLeftWingBones = new[] { "HindWingL" },
            ExtraRightWingBones = new[] { "HindWingR" },
            HeadChains = new[]
            {
                new[] { "AntennaL_Base", "AntennaL_Tip" },
                new[] { "AntennaR_Base", "AntennaR_Tip" },
            },
        };

        public static AetherRigProfile KilnDrake() => new()
        {
            IsFlyer = false,
            AlignToTerrainSlope = true,
            SampleHalfLength = 0.85f,
            SpineTurnGain = 0.18f,
            BankRollGain = 0.05f,
            MaxBankDeg = 7f,
            BreathAmpDeg = 2.2f,
            BreathFreqHz = 0.32f,
            GazeRangeBlocks = 12f,
            AbdomenBone = null,
            LeftEarBone = null,
            RightEarBone = null,
            CollarBone = null,
            LeftWingBones = new[] { "WingL_Inner", "WingL_Tip" },
            RightWingBones = new[] { "WingR_Inner", "WingR_Tip" },
            TailChains = new[]
            {
                new[] { "Tail1", "Tail2", "Tail3" },
            },
        };

        public static AetherRigProfile Tidehound() => new()
        {
            IsFlyer = false,
            AlignToTerrainSlope = true,
            SampleHalfLength = 0.65f,
            SpineTurnGain = 0.26f,
            BankRollGain = 0.09f,
            MaxBankDeg = 11f,
            BreathAmpDeg = 1.8f,
            BreathFreqHz = 0.50f,
            GazeRangeBlocks = 11f,
            AbdomenBone = null,
            CollarBone = null,
            TailChains = new[]
            {
                new[] { "Tail1", "Tail2", "Tail3" },
            },
        };

        public static AetherRigProfile Mossback() => new()
        {
            IsFlyer = false,
            AlignToTerrainSlope = true,
            SampleHalfLength = 0.78f,
            SpineTurnGain = 0.10f,
            BankRollGain = 0.03f,
            MaxBankDeg = 5f,
            BreathAmpDeg = 1.0f,
            BreathFreqHz = 0.24f,
            GazeRangeBlocks = 9f,
            AbdomenBone = null,
            LeftEarBone = null,
            RightEarBone = null,
            CollarBone = null,
            TailChains = new[]
            {
                new[] { "Tail" },
            },
        };

        // --- Stage I Juvenile Rig Profiles ---

        public static AetherRigProfile Cloudling() => new()
        {
            IsFlyer = true,
            AlignToTerrainSlope = false,
            SpineTurnGain = 0.30f,
            BankRollGain = 0.45f,
            MaxBankDeg = 32f,
            BreathAmpDeg = 1.8f,
            BreathFreqHz = 0.55f,
            GazeRangeBlocks = 12f,
            AbdomenBone = null,
            LeftEarBone = null,
            RightEarBone = null,
            CollarBone = null,
            TailChains = new[]
            {
                new[] { "TailSeg1", "TailSeg2", "TailPlume" },
            },
        };

        public static AetherRigProfile QuartzHatchling() => new()
        {
            IsFlyer = false,
            AlignToTerrainSlope = true,
            SampleHalfLength = 0.40f,
            SpineTurnGain = 0.28f,
            BankRollGain = 0.07f,
            MaxBankDeg = 8f,
            BreathAmpDeg = 2.0f,
            BreathFreqHz = 0.58f,
            GazeRangeBlocks = 9f,
            AbdomenBone = null,
            NeckBone = null,
            LeftEarBone = null,
            RightEarBone = null,
            CollarBone = null,
            TailChains = new[]
            {
                new[] { "Tail1", "Tail2" },
            },
        };

        public static AetherRigProfile CinderNewt() => new()
        {
            IsFlyer = false,
            AlignToTerrainSlope = true,
            SampleHalfLength = 0.38f,
            SpineTurnGain = 0.30f,
            BankRollGain = 0.07f,
            MaxBankDeg = 8f,
            BreathAmpDeg = 2.2f,
            BreathFreqHz = 0.62f,
            GazeRangeBlocks = 9f,
            AbdomenBone = null,
            NeckBone = null,
            LeftEarBone = null,
            RightEarBone = null,
            CollarBone = null,
            TailChains = new[]
            {
                new[] { "Tail1", "Tail2" },
            },
        };

        public static AetherRigProfile Silkgrub() => new()
        {
            IsFlyer = false,
            AlignToTerrainSlope = true,
            SampleHalfLength = 0.44f,
            SpineTurnGain = 0.22f,
            BankRollGain = 0.04f,
            MaxBankDeg = 5f,
            BreathAmpDeg = 1.6f,
            BreathFreqHz = 0.50f,
            GazeRangeBlocks = 7f,
            AbdomenBone = null,
            NeckBone = null,
            LeftEarBone = null,
            RightEarBone = null,
            CollarBone = null,
            TailChains = new[]
            {
                new[] { "Tail1", "Tail2", "Tail3" },
            },
            HeadChains = new[]
            {
                new[] { "AntennaL_Base" },
                new[] { "AntennaR_Base" },
            },
        };

        public static AetherRigProfile DriftRay() => new()
        {
            IsFlyer = true,
            AlignToTerrainSlope = false,
            SpineTurnGain = 0.16f,
            BankRollGain = 0.42f,
            MaxBankDeg = 28f,
            BreathAmpDeg = 1.6f,
            BreathFreqHz = 0.48f,
            GazeRangeBlocks = 11f,
            AbdomenBone = null,
            NeckBone = null,
            HeadBone = null,
            LeftEarBone = null,
            RightEarBone = null,
            CollarBone = null,
            LeftWingBones = new[] { "WingL_Inner", "WingL_Tip" },
            RightWingBones = new[] { "WingR_Inner", "WingR_Tip" },
            TailChains = new[]
            {
                new[] { "TailL_Base" },
                new[] { "TailR_Base" },
            },
        };

        public static AetherRigProfile KelpPup() => new()
        {
            IsFlyer = false,
            AlignToTerrainSlope = true,
            SampleHalfLength = 0.42f,
            SpineTurnGain = 0.30f,
            BankRollGain = 0.08f,
            MaxBankDeg = 9f,
            BreathAmpDeg = 2.0f,
            BreathFreqHz = 0.64f,
            GazeRangeBlocks = 10f,
            AbdomenBone = null,
            NeckBone = null,
            CollarBone = null,
            TailChains = new[]
            {
                new[] { "Tail1", "Tail2" },
            },
        };

        public static AetherRigProfile PebbleShell() => new()
        {
            IsFlyer = false,
            AlignToTerrainSlope = true,
            SampleHalfLength = 0.38f,
            SpineTurnGain = 0.14f,
            BankRollGain = 0.04f,
            MaxBankDeg = 6f,
            BreathAmpDeg = 1.3f,
            BreathFreqHz = 0.38f,
            GazeRangeBlocks = 8f,
            AbdomenBone = null,
            NeckBone = null,
            LeftEarBone = null,
            RightEarBone = null,
            CollarBone = null,
            TailChains = new[]
            {
                new[] { "Tail" },
            },
        };

        // --- Wave 3 Alpine Tundra & Deep Cavern Rig Profiles ---

        public static AetherRigProfile RimeOwlet() => new()
        {
            IsFlyer = true,
            AlignToTerrainSlope = false,
            SpineTurnGain = 0.26f,
            BankRollGain = 0.42f,
            MaxBankDeg = 28f,
            BreathAmpDeg = 1.7f,
            BreathFreqHz = 0.56f,
            GazeRangeBlocks = 12f,
            AbdomenBone = null,
            NeckBone = null,
            CollarBone = null,
            LeftWingBones = new[] { "WingL_Inner", "WingL_Tip" },
            RightWingBones = new[] { "WingR_Inner", "WingR_Tip" },
            TailChains = new[]
            {
                new[] { "Tail1" },
            },
        };

        public static AetherRigProfile GlacierStrigid() => new()
        {
            IsFlyer = true,
            AlignToTerrainSlope = false,
            SpineTurnGain = 0.20f,
            BankRollGain = 0.46f,
            MaxBankDeg = 34f,
            BreathAmpDeg = 1.4f,
            BreathFreqHz = 0.34f,
            GazeRangeBlocks = 16f,
            AbdomenBone = null,
            CollarBone = null,
            LeftWingBones = new[] { "WingL_Inner", "WingL_Mid", "WingL_Tip" },
            RightWingBones = new[] { "WingR_Inner", "WingR_Mid", "WingR_Tip" },
            TailChains = new[]
            {
                new[] { "Tail1", "Tail2" },
            },
        };

        public static AetherRigProfile GeodeKit() => new()
        {
            IsFlyer = false,
            AlignToTerrainSlope = true,
            SampleHalfLength = 0.40f,
            SpineTurnGain = 0.26f,
            BankRollGain = 0.06f,
            MaxBankDeg = 7f,
            BreathAmpDeg = 1.8f,
            BreathFreqHz = 0.56f,
            GazeRangeBlocks = 9f,
            AbdomenBone = null,
            NeckBone = null,
            CollarBone = null,
            TailChains = new[]
            {
                new[] { "Tail1", "Tail2" },
            },
        };

        public static AetherRigProfile Quartzback() => new()
        {
            IsFlyer = false,
            AlignToTerrainSlope = true,
            SampleHalfLength = 0.86f,
            SpineTurnGain = 0.16f,
            BankRollGain = 0.05f,
            MaxBankDeg = 6f,
            BreathAmpDeg = 1.6f,
            BreathFreqHz = 0.30f,
            GazeRangeBlocks = 12f,
            AbdomenBone = null,
            LeftEarBone = null,
            RightEarBone = null,
            CollarBone = null,
            TailChains = new[]
            {
                new[] { "Tail1", "Tail2", "Tail3" },
            },
        };

        // --- Wave 4 Boreal Frost Dragon & Sirocco Desert Dragon Rig Profiles ---

        public static AetherRigProfile Frostling() => new()
        {
            IsFlyer = false,
            AlignToTerrainSlope = true,
            SampleHalfLength = 0.42f,
            SpineTurnGain = 0.28f,
            BankRollGain = 0.07f,
            MaxBankDeg = 8f,
            BreathAmpDeg = 2.0f,
            BreathFreqHz = 0.56f,
            GazeRangeBlocks = 10f,
            AbdomenBone = null,
            NeckBone = null,
            LeftEarBone = null,
            RightEarBone = null,
            CollarBone = null,
            LeftWingBones = new[] { "WingL_Inner" },
            RightWingBones = new[] { "WingR_Inner" },
            TailChains = new[]
            {
                new[] { "Tail1", "Tail2" },
            },
        };

        public static AetherRigProfile BorealDragon() => new()
        {
            IsFlyer = true,
            AlignToTerrainSlope = false,
            SpineTurnGain = 0.18f,
            BankRollGain = 0.44f,
            MaxBankDeg = 32f,
            BreathAmpDeg = 1.4f,
            BreathFreqHz = 0.30f,
            GazeRangeBlocks = 20f,
            AbdomenBone = null,
            LeftEarBone = null,
            RightEarBone = null,
            CollarBone = null,
            LeftWingBones = new[] { "WingL_Inner", "WingL_Mid", "WingL_Tip" },
            RightWingBones = new[] { "WingR_Inner", "WingR_Mid", "WingR_Tip" },
            TailChains = new[]
            {
                new[] { "Tail1", "Tail2", "Tail3", "Tail4" },
            },
        };

        public static AetherRigProfile DuneSkink() => new()
        {
            IsFlyer = false,
            AlignToTerrainSlope = true,
            SampleHalfLength = 0.40f,
            SpineTurnGain = 0.30f,
            BankRollGain = 0.08f,
            MaxBankDeg = 9f,
            BreathAmpDeg = 1.9f,
            BreathFreqHz = 0.62f,
            GazeRangeBlocks = 10f,
            AbdomenBone = null,
            NeckBone = null,
            LeftEarBone = null,
            RightEarBone = null,
            CollarBone = null,
            TailChains = new[]
            {
                new[] { "Tail1", "Tail2" },
            },
        };

        public static AetherRigProfile SiroccoDrake() => new()
        {
            IsFlyer = true,
            AlignToTerrainSlope = false,
            SpineTurnGain = 0.22f,
            BankRollGain = 0.50f,
            MaxBankDeg = 36f,
            BreathAmpDeg = 1.3f,
            BreathFreqHz = 0.36f,
            GazeRangeBlocks = 18f,
            AbdomenBone = null,
            LeftEarBone = null,
            RightEarBone = null,
            CollarBone = null,
            LeftWingBones = new[] { "WingL_Inner", "WingL_Mid", "WingL_Tip" },
            RightWingBones = new[] { "WingR_Inner", "WingR_Mid", "WingR_Tip" },
            TailChains = new[]
            {
                new[] { "Tail1", "Tail2", "Tail3", "Tail4" },
            },
        };

        // --- Wave 5 Coastal Monsoon Sea-Dragon & Peat Bog Basilisk Rig Profiles ---

        public static AetherRigProfile TideNewt() => new()
        {
            IsFlyer = false,
            AlignToTerrainSlope = true,
            SampleHalfLength = 0.40f,
            SpineTurnGain = 0.30f,
            BankRollGain = 0.08f,
            MaxBankDeg = 9f,
            BreathAmpDeg = 1.9f,
            BreathFreqHz = 0.60f,
            GazeRangeBlocks = 10f,
            AbdomenBone = null,
            NeckBone = null,
            LeftEarBone = null,
            RightEarBone = null,
            CollarBone = null,
            TailChains = new[]
            {
                new[] { "Tail1", "Tail2" },
            },
        };

        public static AetherRigProfile TempestLeviathan() => new()
        {
            IsFlyer = true,
            AlignToTerrainSlope = false,
            SpineTurnGain = 0.20f,
            BankRollGain = 0.48f,
            MaxBankDeg = 35f,
            BreathAmpDeg = 1.4f,
            BreathFreqHz = 0.32f,
            GazeRangeBlocks = 20f,
            AbdomenBone = null,
            LeftEarBone = null,
            RightEarBone = null,
            CollarBone = null,
            LeftWingBones = new[] { "WingL_Inner", "WingL_Mid", "WingL_Tip" },
            RightWingBones = new[] { "WingR_Inner", "WingR_Mid", "WingR_Tip" },
            TailChains = new[]
            {
                new[] { "Tail1", "Tail2", "Tail3", "Tail4" },
            },
            HeadChains = new[]
            {
                new[] { "BarbelL" },
                new[] { "BarbelR" },
            },
        };

        public static AetherRigProfile Mireling() => new()
        {
            IsFlyer = false,
            AlignToTerrainSlope = true,
            SampleHalfLength = 0.40f,
            SpineTurnGain = 0.28f,
            BankRollGain = 0.07f,
            MaxBankDeg = 8f,
            BreathAmpDeg = 2.0f,
            BreathFreqHz = 0.56f,
            GazeRangeBlocks = 10f,
            AbdomenBone = null,
            NeckBone = null,
            LeftEarBone = null,
            RightEarBone = null,
            CollarBone = null,
            TailChains = new[]
            {
                new[] { "Tail1", "Tail2" },
            },
        };

        public static AetherRigProfile Bogstalker() => new()
        {
            IsFlyer = false,
            AlignToTerrainSlope = true,
            SampleHalfLength = 0.92f,
            SpineTurnGain = 0.16f,
            BankRollGain = 0.05f,
            MaxBankDeg = 6f,
            BreathAmpDeg = 1.6f,
            BreathFreqHz = 0.28f,
            GazeRangeBlocks = 14f,
            AbdomenBone = null,
            LeftEarBone = null,
            RightEarBone = null,
            CollarBone = null,
            TailChains = new[]
            {
                new[] { "Tail1", "Tail2", "Tail3" },
            },
        };

        // --- Wave 6 Volcanic Pyroclast Wyvern & Old-Growth Canopy Stag-Drake Rig Profiles ---

        public static AetherRigProfile CinderWhelp() => new()
        {
            IsFlyer = false,
            AlignToTerrainSlope = true,
            SampleHalfLength = 0.40f,
            SpineTurnGain = 0.28f,
            BankRollGain = 0.08f,
            MaxBankDeg = 9f,
            BreathAmpDeg = 2.0f,
            BreathFreqHz = 0.58f,
            GazeRangeBlocks = 10f,
            AbdomenBone = null,
            NeckBone = null,
            LeftEarBone = null,
            RightEarBone = null,
            CollarBone = null,
            TailChains = new[]
            {
                new[] { "Tail1", "Tail2" },
            },
        };

        public static AetherRigProfile PyroclastWyvern() => new()
        {
            IsFlyer = true,
            AlignToTerrainSlope = false,
            SpineTurnGain = 0.18f,
            BankRollGain = 0.44f,
            MaxBankDeg = 32f,
            BreathAmpDeg = 1.5f,
            BreathFreqHz = 0.30f,
            GazeRangeBlocks = 20f,
            AbdomenBone = null,
            LeftEarBone = null,
            RightEarBone = null,
            CollarBone = null,
            LeftWingBones = new[] { "WingL_Inner", "WingL_Mid", "WingL_Tip" },
            RightWingBones = new[] { "WingR_Inner", "WingR_Mid", "WingR_Tip" },
            TailChains = new[]
            {
                new[] { "Tail1", "Tail2", "Tail3", "Tail4" },
            },
        };

        public static AetherRigProfile BrambleKit() => new()
        {
            IsFlyer = false,
            AlignToTerrainSlope = true,
            SampleHalfLength = 0.38f,
            SpineTurnGain = 0.30f,
            BankRollGain = 0.08f,
            MaxBankDeg = 9f,
            BreathAmpDeg = 2.0f,
            BreathFreqHz = 0.62f,
            GazeRangeBlocks = 10f,
            AbdomenBone = null,
            NeckBone = null,
            LeftEarBone = null,
            RightEarBone = null,
            CollarBone = null,
            TailChains = new[]
            {
                new[] { "Tail1", "Tail2" },
            },
        };

        public static AetherRigProfile CanopyStag() => new()
        {
            IsFlyer = true,
            AlignToTerrainSlope = false,
            SpineTurnGain = 0.22f,
            BankRollGain = 0.50f,
            MaxBankDeg = 36f,
            BreathAmpDeg = 1.3f,
            BreathFreqHz = 0.34f,
            GazeRangeBlocks = 18f,
            AbdomenBone = null,
            LeftEarBone = null,
            RightEarBone = null,
            CollarBone = null,
            LeftWingBones = new[] { "WingL_Inner", "WingL_Mid", "WingL_Tip" },
            RightWingBones = new[] { "WingR_Inner", "WingR_Mid", "WingR_Tip" },
            TailChains = new[]
            {
                new[] { "Tail1", "Tail2", "Tail3", "Tail4" },
            },
        };
    }

    /// <summary>
    /// Procedural motion on top of the clips, for every species, without Harmony (it is the creature's IHeadController):
    ///   - every bone of the skeleton is bound, and a real break in the clips fades instead of showing;
    ///   - what the creature does (launch, skid, stop, turn on the spot, land, flare) follows from its physics;
    ///   - it leans into turns, looks ahead, braces its legs and beats its wings as hard as the air asks;
    ///   - the pace of walk and run follows from leg length and speed;
    ///   - tails, whiskers, antennae and lanterns trail on springs.
    /// The engine calls OnFrame before it works out the frame's pose, so the rig sees each clip pose one frame late.
    /// Everything it adds must therefore be smooth by itself. tools/motion measures that.
    /// </summary>
    public sealed class AetherProceduralRig : IHeadController
    {
        readonly EntityAgent entity;
        readonly IAnimationManager animManager;
        readonly AetherRigProfile profile;
        readonly List<ProceduralBone> allBones = new();
        readonly HashSet<string> boundNames = new(StringComparer.OrdinalIgnoreCase);

        readonly ProceduralBone body;
        readonly ProceduralBone abdomen;
        readonly ProceduralBone neck;
        readonly ProceduralBone head;
        readonly ProceduralBone earL;
        readonly ProceduralBone earR;
        readonly ProceduralBone collar;
        readonly ProceduralBone lantern;
        readonly ProceduralBone[] wingL;
        readonly ProceduralBone[] wingR;
        readonly ProceduralBone[] extraWingL;
        readonly ProceduralBone[] extraWingR;
        readonly List<ProceduralSpringChain> tailChains = new();
        readonly List<ProceduralSpringChain> headChains = new();

        // Auto-discovered leg & passive skeleton bones for full-body procedural physics & zero-pop inertialization
        readonly List<ProceduralBone> legFLUpper = new();
        readonly List<ProceduralBone> legFRUpper = new();
        readonly List<ProceduralBone> legBLUpper = new();
        readonly List<ProceduralBone> legBRUpper = new();
        readonly List<ProceduralBone> legFLLower = new();
        readonly List<ProceduralBone> legFRLower = new();
        readonly List<ProceduralBone> legBLLower = new();
        readonly List<ProceduralBone> legBRLower = new();
        readonly List<ProceduralBone> passiveBones = new();
        readonly Dictionary<string, float> baseClipSpeeds = new(StringComparer.OrdinalIgnoreCase);
        readonly Dictionary<string, (float In, float Out)> baseEases = new(StringComparer.OrdinalIgnoreCase);
        // Keyed by RunningAnimation (reference equality!) to avoid VS AnimationMetaData's mutable value-equality GetHashCode!
        readonly Dictionary<RunningAnimation, AnimationMetaData> ownedMetasByAnim = new();

        public float YawOffset { get; set; }
        public float PitchOffset { get; set; }

        public AetherFlowState CurrentState { get; private set; }
        public AetherFlowState PreviousState { get; private set; }
        public long FramesDriven { get; private set; }
        public int BoundBoneCount => allBones.Count;
        public int BoundLegBoneCount =>
            legFLUpper.Count + legFRUpper.Count + legBLUpper.Count + legBRUpper.Count +
            legFLLower.Count + legFRLower.Count + legBLLower.Count + legBRLower.Count;
        /// <summary>How often a clip was cut off that still counted. A hit counts too: its clip ends at rest, so nothing shows.</summary>
        public int BlendBreaks { get; private set; }
        public float MaxActiveInertialDeg { get; private set; }

        double elapsed;
        float stateTimer;
        float transitionBridgeRemaining;
        float prevYaw;
        float prevSpeedBps;
        double prevPosX, prevPosZ;
        float smoothedTurnRate;
        float smoothedFwdAccel;
        float smoothedLatAccel;
        float smoothedSpeedBps;
        float smoothedVertVel;
        float smoothedSlipDeg;
        float smoothedJerk;
        float smoothedSlopeDeg;
        /// <summary>These swim with body and tail. The others paddle.</summary>
        static readonly System.Collections.Generic.HashSet<string> OfTheWater = new() { "bogstalker", "kelppup", "mireling", "tidehound", "tidenewt" };
        readonly bool ofTheWater;
        bool afloat;
        float swims, paddle; // how far it has gone over to swimming, and where it is in its stroke, both 0 to 1
        float raised;        // how much higher it lies in the water so that its head is out, in blocks

        readonly AetherFooting footing;
        AetherFooting lying;
        float deadFor;
        SpringFloat tilt;

        /// <summary>How much higher than its position the body is drawn, in blocks.</summary>
        public double Lift => ((lying ?? footing)?.Lift ?? 0) + Bob + swims * raised;

        /// <summary>It goes up and down a little with its strokes.</summary>
        double Bob => swims * 0.05 * legLength * (float)Math.Max(0.5, entity.Properties?.Client?.Size ?? 1f) * Math.Sin(paddle * 4 * Math.PI);

        /// <summary>How far a dead body is tipped to lie on a slope, in degrees. Uphill is positive.</summary>
        public double Tilt => tilt.Value;

        readonly IMountable mount;
        float earTwitchTimer = 2.5f;
        float earTwitchSide = 1f;
        float earTwitchPulse;
        float pivotPhase;
        float massWeightFactor = 1f;
        float inertialFreqHz = 3.2f;
        SpringFloat landingSpring;
        SpringFloat strokeGain;
        readonly ComingPose coming = new();
        readonly System.Func<string, float> shareOfClip;
        readonly float legLength;
        readonly AetherGait gait;
        float sinceDrawn = 1f;
        bool dying;
        float[] blendShares = Array.Empty<float>();
        bool blendStarted;
        bool resuming, resumed;
        float fadeAge;
        float restCap = -1f;
        float frameTime;
        bool initializedKinematics;

        /// <param name="previous">The rig this creature had before its shape was built again, or null.</param>
        public AetherProceduralRig(IAnimationManager animationManager, EntityAgent entity, AetherRigProfile profile, AetherProceduralRig previous = null)
        {
            animManager = animationManager;
            this.entity = entity;
            this.profile = profile;
            ofTheWater = OfTheWater.Contains(entity.Code?.Path ?? "");

            double massKg = AetherAtmosphere.ComputeBiologicalMassKg(entity);
            massWeightFactor = GameMath.Clamp((float)Math.Pow(Math.Max(8.0, massKg) / 110.0, 0.24), 0.72f, 1.85f);
            inertialFreqHz = GameMath.Clamp(3.65f / massWeightFactor, 2.1f, 4.4f);

            body = Bind(profile.BodyBone, freq: 3.4f / (0.85f + 0.15f * massWeightFactor), damping: 0.92f);
            abdomen = Bind(profile.AbdomenBone, freq: 3.0f, damping: 0.85f);
            neck = Bind(profile.NeckBone, freq: 4.1f, damping: 0.88f);
            head = Bind(profile.HeadBone, freq: 4.8f, damping: 0.84f);
            earL = Bind(profile.LeftEarBone, freq: 5.5f, damping: 0.62f);
            earR = Bind(profile.RightEarBone, freq: 5.5f, damping: 0.62f);
            collar = Bind(profile.CollarBone, freq: 4.0f, damping: 0.55f);
            lantern = Bind(profile.LanternBone, freq: 2.2f, damping: 0.42f);

            wingL = BindArray(profile.LeftWingBones, baseFreq: 3.4f, freqDrop: 0.45f, baseDamp: 0.78f);
            wingR = BindArray(profile.RightWingBones, baseFreq: 3.4f, freqDrop: 0.45f, baseDamp: 0.78f);
            extraWingL = BindArray(profile.ExtraLeftWingBones, baseFreq: 2.8f, freqDrop: 0.35f, baseDamp: 0.72f);
            extraWingR = BindArray(profile.ExtraRightWingBones, baseFreq: 2.8f, freqDrop: 0.35f, baseDamp: 0.72f);

            for (int c = 0; c < profile.TailChains.Length; c++)
            {
                // Splice any procedurally grown ElderSeg1..ElderSeg6 right ahead of TailPlume!
                var chainNames = new List<string>(profile.TailChains[c]);
                if (c == 0 && animManager?.Animator != null && chainNames.Count > 0 && chainNames[chainNames.Count - 1] == "TailPlume")
                {
                    int insertAt = chainNames.Count - 1;
                    for (int k = 1; k <= 6; k++)
                    {
                        string ename = $"ElderSeg{k}";
                        if (animManager.Animator.GetPosebyName(ename) != null)
                        {
                            chainNames.Insert(insertAt++, ename);
                        }
                    }
                }

                bool longSerpent = chainNames.Count >= 8;
                var links = BindArray(
                    chainNames.ToArray(),
                    baseFreq: longSerpent ? 2.2f : 3.3f,
                    freqDrop: longSerpent ? 0.06f : 0.35f,
                    baseDamp: longSerpent ? 0.70f : 0.58f
                );
                if (links.Length > 0)
                {
                    tailChains.Add(new ProceduralSpringChain(
                        links,
                        pitchDragGain: longSerpent ? 0.12f : (profile.IsFlyer ? 0.22f : 0.28f),
                        swayAmpDeg: longSerpent ? 3.2f : (profile.IsFlyer ? 4.2f : 5.0f),
                        swayFreqHz: longSerpent ? 0.32f : (profile.IsFlyer ? 0.52f : 0.68f),
                        phaseOffset: c * (float)Math.PI * 0.85f
                    ));
                }
            }

            for (int c = 0; c < profile.HeadChains.Length; c++)
            {
                var links = BindArray(profile.HeadChains[c], baseFreq: 4.4f, freqDrop: 0.65f, baseDamp: 0.48f);
                if (links.Length > 0)
                {
                    headChains.Add(new ProceduralSpringChain(
                        links,
                        pitchDragGain: 0.22f,
                        swayAmpDeg: 5.5f,
                        swayFreqHz: 0.90f,
                        phaseOffset: c * (float)Math.PI * 0.75f
                    ));
                }
            }

            // Auto-discover ALL remaining skeleton bones (especially all legs/paws & Elder limbs) for full-body inertialization!
            if (animManager?.Animator is AnimatorBase ab && ab.RootPoses != null)
            {
                DiscoverSkeletonBones(ab.RootPoses, hasLegAncestor: false);
                legLength = LegLength(ab.RootPoses);
                if (!profile.IsFlyer)
                {
                    shareOfClip = coming.ShareOf;
                    gait = new AetherGait(entity, ab, pose =>
                    {
                        var bone = allBones.Find(b => ReferenceEquals(b.Pose, pose));
                        if (bone == null) allBones.Add(bone = new ProceduralBone(pose.ForElement.Name, pose));
                        bone.Path ??= ComingPose.PathTo(pose, ab.RootPoses);
                        return bone;
                    }, previous?.gait);
                }
                if (profile.AlignToTerrainSlope && !profile.IsFlyer)
                {
                    double size = Math.Max(0.05, entity.Properties?.Client?.Size ?? 1f);
                    double ahead = gait is { Legs: > 0 } && body != null && JointAlong(ab.RootPoses, body.Pose, Mat4f.Create()) is { } joint ? joint - gait.Middle : 0;
                    footing = new AetherFooting(entity, profile.SampleHalfLength * 1.15 * size, legLength * 0.45 * size, ahead * size);
                    if (previous?.footing != null) footing.ContinueFrom(previous.footing);
                    mount = entity.GetInterface<IMountable>();
                }
            }

            CurrentState = profile.IsFlyer ? AetherFlowState.Hover : AetherFlowState.Idle;
            PreviousState = CurrentState;
            if (previous != null) { sinceDrawn = previous.sinceDrawn; dying = previous.dying; tilt = previous.tilt; ContinueFrom(previous); lying = previous.lying; deadFor = previous.deadFor; }
        }

        /// <summary>A creature that grows gets a new shape and a new rig. It goes on moving as it was.</summary>
        void ContinueFrom(AetherProceduralRig old)
        {
            var bones = new Dictionary<string, ProceduralBone>(StringComparer.OrdinalIgnoreCase);
            foreach (var b in old.allBones) bones[b.Name] = b;
            foreach (var b in allBones) if (bones.TryGetValue(b.Name, out var o)) b.ContinueFrom(o);
            for (int i = 0; i < Math.Min(tailChains.Count, old.tailChains.Count); i++) tailChains[i].ContinueFrom(old.tailChains[i]);
            for (int i = 0; i < Math.Min(headChains.Count, old.headChains.Count); i++) headChains[i].ContinueFrom(old.headChains[i]);

            afloat = old.afloat; swims = old.swims; paddle = old.paddle; raised = old.raised;
            CurrentState = old.CurrentState; PreviousState = old.PreviousState;
            YawOffset = old.YawOffset; PitchOffset = old.PitchOffset;
            elapsed = old.elapsed; stateTimer = old.stateTimer; transitionBridgeRemaining = old.transitionBridgeRemaining;
            prevYaw = old.prevYaw; prevSpeedBps = old.prevSpeedBps; prevPosX = old.prevPosX; prevPosZ = old.prevPosZ;
            smoothedTurnRate = old.smoothedTurnRate; smoothedFwdAccel = old.smoothedFwdAccel; smoothedLatAccel = old.smoothedLatAccel;
            smoothedSpeedBps = old.smoothedSpeedBps; smoothedVertVel = old.smoothedVertVel; smoothedSlipDeg = old.smoothedSlipDeg;
            smoothedJerk = old.smoothedJerk; smoothedSlopeDeg = old.smoothedSlopeDeg;
            earTwitchTimer = old.earTwitchTimer; earTwitchSide = old.earTwitchSide; earTwitchPulse = old.earTwitchPulse;
            pivotPhase = old.pivotPhase;
            landingSpring = old.landingSpring; strokeGain = old.strokeGain;
            flinchPitch = old.flinchPitch; flinchRoll = old.flinchRoll; flinchHead = old.flinchHead; lastBlow = old.lastBlow;
            initializedKinematics = old.initializedKinematics;
            fadeAge = old.fadeAge; restCap = old.restCap;
            blendShares = old.blendShares; blendStarted = old.blendStarted; resuming = true;
            foreach (var (code, speed) in old.baseClipSpeeds) baseClipSpeeds[code] = speed;
            foreach (var (code, ease) in old.baseEases) baseEases[code] = ease;
        }

        /// <summary>From the hip or shoulder pivot to the sole, in blocks at scale 1, averaged over the legs.</summary>
        static float LegLength(List<ElementPose> roots)
        {
            double sum = 0; int legs = 0;
            double Lowest(ShapeElement e, double y)
            {
                double from = y + e.From[1], low = Math.Min(from, y + e.To[1]);
                if (e.Children != null) foreach (var c in e.Children) low = Math.Min(low, Lowest(c, from));
                return low;
            }
            void Find(ShapeElement e, double y)
            {
                if (e.Name != null && e.Name.StartsWith("Leg", StringComparison.OrdinalIgnoreCase))
                {
                    sum += y + (e.RotationOrigin?[1] ?? e.To[1]) - Lowest(e, y); legs++;
                    return;
                }
                if (e.Children != null) foreach (var c in e.Children) Find(c, y + e.From[1]);
            }
            foreach (var r in roots) if (r?.ForElement != null) Find(r.ForElement, 0);
            return legs == 0 ? 0f : (float)(sum / legs / 16.0);
        }

        void DiscoverSkeletonBones(List<ElementPose> poses, bool hasLegAncestor)
        {
            if (poses == null) return;
            for (int i = 0; i < poses.Count; i++)
            {
                var p = poses[i];
                string name = p?.ForElement?.Name;
                bool childHasLegAncestor = hasLegAncestor;
                if (!string.IsNullOrEmpty(name) && !boundNames.Contains(name))
                {
                    string lo = name.ToLowerInvariant();
                    // Only bind top-level articulated limb roots as primary upper joints (!hasLegAncestor) so child
                    // Talon*/Paw* bones under Leg* never double-rotate (P1-1), while root Paw* on Cloudling still binds!
                    bool isPrimaryUpper = !hasLegAncestor && (
                        lo is "legfl" or "legfr" or "legbl" or "legbr"
                        or "legfl_upper" or "legfr_upper" or "legbl_upper" or "legbr_upper"
                        or "leg1l" or "leg1r" or "leg2l" or "leg2r" or "leg3l" or "leg3r"
                        or "legl" or "legr"
                        or "talonfl" or "talonfr" or "talonbl" or "talonbr"
                        or "pawfl" or "pawfr" or "pawbl" or "pawbr");
                    bool isPrimaryLower =
                        lo is "legfl_lower" or "legfr_lower" or "legbl_lower" or "legbr_lower"
                        or "legfl_fore" or "legfr_fore" or "legbl_fore" or "legbr_fore";

                    if (isPrimaryUpper || isPrimaryLower)
                    {
                        childHasLegAncestor = true;
                        bool isBack = lo.Contains("bl") || lo.Contains("br") || lo.StartsWith("leg3");
                        bool isRight = lo.Contains("fr") || lo.Contains("br") || lo == "legr" || lo.EndsWith("1r") || lo.EndsWith("2r") || lo.EndsWith("3r");

                        var pb = new ProceduralBone(name, p, freq: isPrimaryLower ? 5.2f : 4.2f, damping: 0.84f);
                        allBones.Add(pb);
                        boundNames.Add(name);

                        if (isBack)
                        {
                            if (isRight) (isPrimaryLower ? legBRLower : legBRUpper).Add(pb);
                            else (isPrimaryLower ? legBLLower : legBLUpper).Add(pb);
                        }
                        else
                        {
                            if (isRight) (isPrimaryLower ? legFRLower : legFRUpper).Add(pb);
                            else (isPrimaryLower ? legFLLower : legFLUpper).Add(pb);
                        }
                    }
                    else
                    {
                        // Decorative leg child plates/paws/claws/talons & all other skeleton bones stay in passiveBones:
                        // they inherit parent leg swing cleanly with zero double-rotation while getting 100% zero-pop inertialization!
                        var pb = new ProceduralBone(name, p, freq: 3.6f, damping: 0.90f);
                        allBones.Add(pb);
                        passiveBones.Add(pb);
                        boundNames.Add(name);
                    }
                }
                if (p?.ChildElementPoses != null && p.ChildElementPoses.Count > 0)
                {
                    DiscoverSkeletonBones(p.ChildElementPoses, childHasLegAncestor);
                }
            }
        }

        ProceduralBone Bind(string boneName, float freq, float damping)
        {
            if (string.IsNullOrEmpty(boneName) || animManager?.Animator == null || boundNames.Contains(boneName)) return null;
            ElementPose pose = animManager.Animator.GetPosebyName(boneName);
            if (pose == null) return null;
            var pb = new ProceduralBone(boneName, pose, freq, damping) { Path = ComingPose.PathTo(pose, (animManager.Animator as AnimatorBase)?.RootPoses) };
            allBones.Add(pb);
            boundNames.Add(boneName);
            return pb;
        }

        ProceduralBone[] BindArray(string[] names, float baseFreq, float freqDrop, float baseDamp)
        {
            if (names == null || names.Length == 0) return Array.Empty<ProceduralBone>();
            var list = new List<ProceduralBone>(names.Length);
            for (int i = 0; i < names.Length; i++)
            {
                float f = Math.Max(1.4f, baseFreq - i * freqDrop);
                float d = Math.Max(0.38f, baseDamp - i * 0.05f);
                var b = Bind(names[i], f, d);
                if (b != null) list.Add(b);
            }
            return list.ToArray();
        }

        /// <summary>
        /// The engine fades clips in and out by weight, so the pose stays whole while clips come and go. It breaks when a clip
        /// that still counted is cut off, or when one starts at full weight.
        /// </summary>
        bool BlendBroke()
        {
            var clips = animManager?.Animator?.Animations;
            if (clips == null) return false;
            if (blendShares.Length != clips.Length) { blendShares = new float[clips.Length]; blendStarted = false; }
            if (resuming) { resuming = false; resumed = true; return false; } // the new animator has not run yet
            bool firstPose = resumed;
            resumed = false;
            float sum = 0f;
            for (int i = 0; i < clips.Length; i++)
            {
                if (clips[i].Running && clips[i].meta != null && clips[i].meta.BlendMode != EnumAnimationBlendMode.Add)
                    sum += clips[i].meta.Weight * clips[i].EasingFactor;
            }
            bool broke = false;
            for (int i = 0; i < clips.Length; i++)
            {
                var c = clips[i];
                float share = !c.Running || c.meta == null ? 0f
                    : c.meta.BlendMode == EnumAnimationBlendMode.Add ? c.EasingFactor
                    : sum > 0f ? c.EasingFactor / Math.Max(c.meta.WeightCapFactor, sum / c.meta.Weight) : 0f;
                if (blendStarted && (!c.Running && blendShares[i] > 0.1f || blendShares[i] < 0.01f && share > 0.5f
                    || firstPose && Math.Abs(share - blendShares[i]) > 0.1f)) broke = true;
                blendShares[i] = share;
            }
            blendStarted = true;
            return broke;
        }

        public void OnFrame(float dt)
        {
            if (dt <= 0f || !double.IsFinite(entity.Pos.X + entity.Pos.Y + entity.Pos.Z + entity.Pos.Yaw)) return;
            // In a slow frame nothing slows down, and speeds are worked out over the time that has really passed
            float clampedDt = frameTime = Math.Min(dt, 0.2f);
            if (!entity.Alive)
            {
                // The death clip has the body to itself, once it has faded in
                if (!dying) gait?.LetGo();
                dying = true;
                SyncAnimatorToPhysics(clampedDt);
                for (int i = 0; i < allBones.Count; i++) { allBones[i].EndStroke(); allBones[i].Drive(0f, 0f, 0f, clampedDt, inertialFreqHz); }
                // The body lies on the ground as steep as that is
                if (lying == null)
                {
                    lying = AetherFooting.Lying(entity); deadFor = 0f;
                    if (footing != null) lying.ContinueFrom(footing);
                }
                // While it falls over it changes its length
                if ((deadFor += dt) < 3f)
                {
                    double size = Math.Max(0.05, entity.Properties?.Client?.Size ?? 1f); (double front, double back) = Length();
                    lying.Reaches(front * size, back * size, deadFor > 2.5f);
                }
                lying.Update(clampedDt, dt, 0, false);
                tilt.Step((float)lying.SlopeDeg, 3f, 1f, clampedDt);
                (entity.Properties?.Client?.Renderer as AetherShapeRenderer)?.Place(lying.Lift, tilt.Value);
                return;
            }
            if (dying) { lying = null; tilt = default; (entity.Properties?.Client?.Renderer as AetherShapeRenderer)?.Place(0); }
            dying = false;
            elapsed += clampedDt;
            stateTimer += clampedDt;
            FramesDriven++;

            // 1. Read authoritative physics kinematics from AetherLocomotion / AetherFlight (with remote client displacement fallback!)
            float yaw = entity.Pos.Yaw;
            double curX = entity.Pos.X;
            double curZ = entity.Pos.Z;
            float vy = (float)entity.Pos.Motion.Y;

            if (!initializedKinematics)
            {
                prevYaw = yaw;
                prevPosX = curX;
                prevPosZ = curZ;
                prevSpeedBps = 0f;
                initializedKinematics = true;
            }

            var loco = !profile.IsFlyer ? entity.GetBehavior<EntityBehaviorAetherLocomotion>() : null;
            var flight = profile.IsFlyer ? entity.GetBehavior<EntityBehaviorAetherFlight>() : null;

            double dispVx = (curX - prevPosX) / Math.Max(0.004f, clampedDt);
            double dispVz = (curZ - prevPosZ) / Math.Max(0.004f, clampedDt);
            float dispSpeedBps = GameMath.Clamp((float)Math.Sqrt(dispVx * dispVx + dispVz * dispVz), 0f, 24f);
            float motionSpeedBps = (float)Math.Sqrt(entity.Pos.Motion.X * entity.Pos.Motion.X + entity.Pos.Motion.Z * entity.Pos.Motion.Z) * 60f;
            float rawSpeedBps = loco != null && loco.LiveSpeedBps > 0.02f
                ? loco.LiveSpeedBps
                : (flight != null && flight.LiveSpeedBps > 0.02f ? flight.LiveSpeedBps : Math.Max(motionSpeedBps, dispSpeedBps));

            float rawDeltaYaw = WrapAngleRad(yaw - prevYaw);
            float rawTurnDegPerSec = (rawDeltaYaw * (180f / (float)Math.PI)) / Math.Max(0.004f, clampedDt);
            rawTurnDegPerSec = GameMath.Clamp(rawTurnDegPerSec, -220f, 220f);
            if (loco != null && Math.Abs(loco.LiveYawVelDeg) > 1.5f)
                rawTurnDegPerSec = loco.LiveYawVelDeg;
            else if (flight != null && Math.Abs(flight.LiveYawVelDeg) > 1.5f)
                rawTurnDegPerSec = flight.LiveYawVelDeg;

            float rawFwdAccel = loco != null && Math.Abs(loco.LiveFwdAccel) > 0.05f
                ? loco.LiveFwdAccel
                : (flight != null && Math.Abs(flight.LiveFwdAccel) > 0.05f
                    ? flight.LiveFwdAccel
                    : GameMath.Clamp((rawSpeedBps - prevSpeedBps) / Math.Max(0.004f, clampedDt), -14f, 14f));

            float rawLatAccel = loco != null ? loco.LiveLatAccel : (flight != null ? flight.LiveLatAccel : (rawSpeedBps * (rawTurnDegPerSec * ((float)Math.PI / 180f))));
            float rawSlipDeg = loco != null ? loco.LiveSlipDeg : (flight != null ? flight.LiveSlipDeg : 0f);
            float rawJerk = loco != null ? loco.LiveJerk : (flight != null ? flight.LiveJerk : Math.Abs(rawFwdAccel - smoothedFwdAccel) / Math.Max(0.01f, clampedDt));

            prevYaw = yaw;
            prevPosX = curX;
            prevPosZ = curZ;
            prevSpeedBps = rawSpeedBps;

            float smooth = Math.Min(1f, clampedDt * 8.5f);
            smoothedTurnRate += (rawTurnDegPerSec - smoothedTurnRate) * smooth;
            smoothedFwdAccel += (rawFwdAccel - smoothedFwdAccel) * Math.Min(1f, clampedDt * 6.5f);
            smoothedLatAccel += (rawLatAccel - smoothedLatAccel) * Math.Min(1f, clampedDt * 6.5f);
            smoothedSpeedBps += (rawSpeedBps - smoothedSpeedBps) * smooth;
            smoothedVertVel += (vy - smoothedVertVel) * smooth;
            smoothedSlipDeg += (rawSlipDeg - smoothedSlipDeg) * Math.Min(1f, clampedDt * 7.0f);
            smoothedJerk += (rawJerk - smoothedJerk) * Math.Min(1f, clampedDt * 5.5f);

            // Detect touchdown landing impact and kick damped suspension crouch spring!
            if (loco != null)
            {
                float impact = loco.ConsumeLandingImpact();
                if (impact > 0.12f)
                {
                    landingSpring.AddOffset(impact * 16f, impact * 45f);
                    if (!profile.IsFlyer && CurrentState != AetherFlowState.Sit)
                        TransitionTo(AetherFlowState.LandingCrouch, bridgeSeconds: 0.32f + impact * 0.18f);
                }
            }
            landingSpring.Step(0f, 3.8f / (0.85f + 0.15f * massWeightFactor), 0.72f, clampedDt);

            if (Math.Abs(smoothedTurnRate) > 14f && smoothedSpeedBps < 0.65f)
            {
                pivotPhase = (pivotPhase + clampedDt * (Math.Abs(smoothedTurnRate) / 48f + 1.4f)) % 1f;
            }

            // The engine poses only creatures that are drawn. The rest keep their pose, and only their speeds are followed.
            sinceDrawn += dt;
            if (!entity.IsRendered && !entity.IsShadowRendered) return;

            // 2. After a break in the clips, what is left of the step fades
            bool broke = BlendBroke();
            if (broke) BlendBreaks++;

            float maxInert = 0f;
            for (int i = 0; i < allBones.Count; i++)
            {
                allBones[i].ObserveClip(frameTime, broke);
                float mag = allBones[i].InertialMagnitudeDeg;
                if (mag > maxInert) maxInert = mag;
            }
            MaxActiveInertialDeg = maxInert;

            // At its waterline the game says now that it swims and now that it does not. It swims until it stands or leaves the water
            afloat = !profile.IsFlyer && (entity.Swimming || afloat && entity.FeetInLiquid && !entity.OnGround);
            swims += ((afloat ? 1f : 0f) - swims) * (1f - (float)Math.Exp(-clampedDt * 5f));
            if (swims < 0.001f) { swims = 0f; raised = 0f; }
            else
            {
                paddle = (paddle + StrokesPerSecond() * clampedDt) % 1f;
                // The game puts two thirds of every animal under water. One that carries its head low lies higher, or it would drown
                if ((head ?? body)?.Pose is { AnimModelMatrix: { } m, ForElement: { To: not null } e })
                {
                    double tall = (entity.SelectionBox?.YSize ?? 1f), middle = (m[1] * (e.To[0] - e.From[0]) + m[5] * (e.To[1] - e.From[1]) + m[9] * (e.To[2] - e.From[2])) / 32 + m[13];
                    float wants = (float)GameMath.Clamp(tall * 0.69 - middle * Math.Max(0.05, entity.Properties?.Client?.Size ?? 1f), 0, tall * 0.35);
                    raised += (wants - raised) * (1f - (float)Math.Exp(-clampedDt * 3f));
                }
            }

            // 3. Context-aware Flow State Machine ("animation depends on your last animation")
            UpdateFlowState(clampedDt, loco, flight);

            // 4. Sync VS ClientAnimator clip ease rates & velocity-locked AnimationSpeed (zero foot-skating!)
            SyncAnimatorToPhysics(clampedDt);

            // 5. The ground under the whole creature: how steep it is, and how high the body rides over it
            if (footing != null)
            {
                footing.Afloat = afloat;
                footing.Update(Math.Min(sinceDrawn, 0.3f), sinceDrawn, smoothedSpeedBps, mount?.AnyMounted() == true);
                smoothedSlopeDeg = -(float)footing.SlopeDeg; // uphill the nose goes up, which is a turn the other way
                (entity.Properties?.Client?.Renderer as AetherShapeRenderer)?.Place(Lift);
            }

            // 6. Drive procedural rig layers (torso, neck, head, wings, legs, passive inertial bones)
            if (profile.IsFlyer)
                DriveFlyerRig(clampedDt);
            else
                DriveQuadrupedRig(clampedDt, loco);

            // Drive all remaining passive skeleton bones so their inertialization residuals smoothly settle to 0
            for (int i = 0; i < passiveBones.Count; i++)
            {
                passiveBones[i].DriveInertialOnly(clampedDt, inertialFreqHz);
            }

            // 7. Drive cascading secondary-motion spring chains (tails / ribbons / whiskers / antennae)
            float speedRatio = GameMath.Clamp(smoothedSpeedBps * 0.16f, 0f, 1.6f);
            float tetherStrain = GameMath.Clamp(entity.WatchedAttributes.GetFloat("aetherTetherStrain", 0f), 0f, 1f);
            float aeroEffort = Math.Max(GameMath.Clamp(entity.WatchedAttributes.GetFloat("aetherFlightEffort", 0f), 0f, 1f), tetherStrain);
            bool ventingDive = entity.WatchedAttributes.GetString("aetherFlightState", "") == "venting";
            // Slip is an angle and no turn: a creature that slides sideways flies the same curve
            float chainTurnDrive = smoothedTurnRate;
            float chainAccelDrive = smoothedFwdAccel * 0.22f;
            float chainScale = Math.Max(0.2f, entity.WatchedAttributes.GetFloat("aetherScale", 1f));
            for (int i = 0; i < tailChains.Count; i++)
            {
                tailChains[i].Stroke = swims * (ofTheWater ? 7f + 9f * GameMath.Clamp(smoothedSpeedBps / 1.2f, 0f, 1f) : 3f); tailChains[i].StrokeAt = paddle;
                tailChains[i].Update(clampedDt, chainTurnDrive, smoothedSpeedBps, chainScale, chainAccelDrive, smoothedVertVel, speedRatio, aeroEffort, ventingDive);
            }
            for (int i = 0; i < headChains.Count; i++)
            {
                headChains[i].Update(clampedDt, chainTurnDrive * 0.85f, smoothedSpeedBps, chainScale, chainAccelDrive, smoothedVertVel, speedRatio, aeroEffort * 0.4f, ventingDive);
            }

            // 8. The body has its place: now the legs, from where the feet stand
            if (gait is { Legs: > 0 })
            {
                coming.Look(animManager.Animator, animManager.ActiveAnimationsByAnimCode, frameTime);
                gait.Afloat = afloat; gait.Paddle = paddle; gait.Trails = ofTheWater ? swims * GameMath.Clamp(smoothedSpeedBps / 1.2f, 0f, 1f) : 0;
                gait.Step(frameTime, sinceDrawn, coming, StridesPerSecond(1f), smoothedTurnRate, StrideOfClip(), shareOfClip, Lift, footing?.Grade ?? 0, footing?.Carried ?? entity.OnGround);
            }
            sinceDrawn = 0f;
        }

        /// <summary>How far the creature reaches before and behind its position, in blocks of the model.</summary>
        (double Front, double Back) Length()
        {
            double front = 0.15, back = 0.15;
            void Look(System.Collections.Generic.List<ElementPose> poses)
            {
                foreach (var pose in poses)
                {
                    var e = pose.ForElement;
                    if (e?.To != null && pose.AnimModelMatrix != null && Math.Abs(e.To[0] - e.From[0]) * Math.Abs(e.To[1] - e.From[1]) > 0.01)
                        for (int i = 0; i < 8; i++)
                        {
                            float x = (i & 1) * (float)(e.To[0] - e.From[0]) / 16, y = (i >> 1 & 1) * (float)(e.To[1] - e.From[1]) / 16, z = (i >> 2) * (float)(e.To[2] - e.From[2]) / 16; var m = pose.AnimModelMatrix;
                            double ahead = 0.5 - (m[0] * x + m[4] * y + m[8] * z + m[12]);
                            front = Math.Max(front, ahead); back = Math.Max(back, -ahead);
                        }
                    if (pose.ChildElementPoses != null) Look(pose.ChildElementPoses);
                }
            }
            if (animManager?.Animator is AnimatorBase ab && ab.RootPoses != null) Look(ab.RootPoses);
            return (Math.Min(front, 9), Math.Min(back, 9));
        }

        void SyncAnimatorToPhysics(float dt)
        {
            var anims = animManager?.Animator?.Animations;
            if (anims == null) return;

            var active = animManager.ActiveAnimationsByAnimCode;
            fadeAge += dt;
            foreach (var ra in anims)
                if (ra?.Animation?.Code != null && ra.Active != active.ContainsKey(ra.Animation.Code)) fadeAge = 0f;

            // With no other clip to blend with, the engine gives a clip its full weight at once, and keeps it until it stops. The
            // cap makes it fade from and to the pose at rest instead. The first pose of a creature needs no fade.
            bool playing = false;
            foreach (var ra in anims)
                playing |= ra?.Animation?.Code != null && active.TryGetValue(ra.Animation.Code, out var m) && m.BlendMode != EnumAnimationBlendMode.Add;
            restCap = restCap < 0f ? 0f : GameMath.Clamp(restCap + (playing ? -dt * 2f : dt * 4f), 0f, 1f);
            for (int i = 0; i < anims.Length; i++)
            {
                var ra = anims[i];
                string code = ra?.Animation?.Code;
                if (code == null || code == "hurt") continue;

                AnimationMetaData meta;
                if (active.TryGetValue(code, out var asked) && !ra.Active)
                {
                    // The engine starts this clip right after this call: it gets its settings and its place in time first
                    active[code] = ownedMetasByAnim[ra] = meta = asked.Clone();
                    asked.StartFrameOnce = 0f;
                    if (meta.StartFrameOnce == 0f) meta.StartFrameOnce = StartFrame(ra, anims);
                }
                else if (!ra.Running || ra.meta == null) continue;
                // The rig changes its own copy, so the settings of the entity file stay as they are
                else if (ownedMetasByAnim.TryGetValue(ra, out meta) && ReferenceEquals(ra.meta, meta)) { }
                else ownedMetasByAnim[ra] = ra.meta = meta = ra.meta.Clone();

                if (!baseClipSpeeds.TryGetValue(code, out float baseSpd))
                    baseClipSpeeds[code] = baseSpd = Math.Max(0.25f, meta.AnimationSpeed);
                if (!baseEases.TryGetValue(code, out var ease)) baseEases[code] = ease = (meta.EaseInSpeed, meta.EaseOutSpeed);

                meta.AnimationSpeed = ClipSpeed(code, baseSpd, ra.Animation.QuantityFrames);

                // A fade takes longer on a heavy creature. A clip that plays once has to be seen in full before it ends.
                bool loops = ra.Animation.OnAnimationEnd == EnumEntityAnimationEndHandling.Repeat;
                float seconds = ra.Animation.QuantityFrames / 30f / Math.Max(0.1f, meta.AnimationSpeed);
                float slowest = GameMath.Clamp(4.2f / massWeightFactor, 2.2f, 4.5f), fastest = loops ? slowest : Math.Max(slowest, 8f / seconds);
                // A fade that begins at full speed shows as a jerk
                float begin = GameMath.Clamp(fadeAge / (loops ? 0.2f : Math.Min(0.2f, seconds / 6f)), 0.15f, 1f);
                // The engine fades faster when a clip plays faster, and a heavy clip counts sooner. Neither should change how it looks.
                float pace = Math.Max(1f, meta.AnimationSpeed) / begin, weight = meta.BlendMode == EnumAnimationBlendMode.Add ? 1f : Math.Max(1f, meta.Weight);
                if (!loops) weight = (float)Math.Sqrt(weight);
                meta.EaseInSpeed = Math.Min(ease.In, fastest) / pace / weight;
                meta.EaseOutSpeed = Math.Min(ease.Out, slowest) / pace;
                meta.WeightCapFactor = restCap;
            }
        }

        float ClipSpeed(string code, float authored, int frames)
        {
            float effort = GameMath.Clamp(entity.WatchedAttributes.GetFloat("aetherFlightEffort", 0.35f), 0f, 1f);
            // A tall body takes longer to fall over
            if (code == "die") return authored / (float)Math.Sqrt(Math.Max(0.25f, entity.WatchedAttributes.GetFloat("aetherScale", 1f)));
            if (!profile.IsFlyer) return code is "walk" or "run" ? StridesPerSecond(authored * 30f / frames) * frames / 30f : authored;
            return code switch
            {
                "fly" => authored * GameMath.Clamp(0.68f + effort * 0.62f + smoothedSpeedBps * 0.025f, 0.65f, 1.65f),
                "hover" => authored * GameMath.Clamp(0.75f + effort * 0.50f, 0.70f, 1.45f),
                _ => authored
            };
        }

        /// <summary>
        /// Where a clip starts. One that is still fading out goes on where it is. A gait or a wing beat takes over the stride
        /// or stroke of the one before it: the clips of a species are drawn in step with each other.
        /// </summary>
        static float StartFrame(RunningAnimation clip, RunningAnimation[] all)
        {
            if (clip.Running && clip.Animation.OnAnimationEnd == EnumEntityAnimationEndHandling.Repeat) return clip.CurrentFrame;
            string before = clip.Animation.Code switch { "walk" => "run", "run" => "walk", "fly" => "hover", "hover" => "fly", _ => null };
            foreach (var other in all)
                if (before != null && other.Running && other.Animation.Code == before)
                    return other.CurrentFrame / other.Animation.QuantityFrames * clip.Animation.QuantityFrames;
            return 0f;
        }

        /// <summary>How far the walk or run clip is in its stride, 0 to 1. Below 0 when neither plays.</summary>
        float StrideOfClip()
        {
            foreach (var clip in animManager.Animator.Animations)
                if (clip.Active && clip.Animation.Code is "walk" or "run") return clip.CurrentFrame / clip.Animation.QuantityFrames % 1f;
            return -1f;
        }

        /// <summary>
        /// Animals of every size take strides of 2.3 h (v² / g h)^0.3, with h the leg length (R. McN. Alexander's measurements
        /// of running and walking animals). A long leg swings slowly and a short one quickly, without a number per species.
        /// </summary>
        float StridesPerSecond(float authored)
        {
            float h = legLength * Math.Max(0.5f, entity.WatchedAttributes.GetFloat("aetherScale", 1f)), v = smoothedSpeedBps;
            if (afloat) return StrokesPerSecond();
            if (h < 0.02f) return authored;
            if (v < 0.15f) return authored * 0.35f;
            double stride = 2.3 * h * Math.Pow(v * v / (AetherAtmosphere.Gravity * h), 0.3);
            return GameMath.Clamp((float)(v / stride), 0.35f * authored, 8f);
        }

        /// <summary>Slower for longer legs, and only a little faster at speed.</summary>
        float StrokesPerSecond()
        {
            float h = Math.Max(0.1f, (legLength < 0.02f ? 0.25f : legLength) * Math.Max(0.5f, entity.WatchedAttributes.GetFloat("aetherScale", 1f)));
            return Math.Min(3.5f, (0.8f + 0.5f * smoothedSpeedBps) * (float)Math.Sqrt(0.4f / h));
        }

        void UpdateFlowState(float dt, EntityBehaviorAetherLocomotion loco, EntityBehaviorAetherFlight flight)
        {
            if (transitionBridgeRemaining > 0f)
            {
                transitionBridgeRemaining -= dt;
            }

            AetherFlowState desired;
            if (profile.IsFlyer)
            {
                bool fast = smoothedSpeedBps > 3.2f || animManager.IsAnimationActive("fly");
                bool airbrakeReq = (flight != null && flight.LiveAirbraking) || (CurrentState == AetherFlowState.Fly && smoothedFwdAccel < -2.4f);
                if (airbrakeReq && CurrentState != AetherFlowState.AirbrakeFlare)
                {
                    TransitionTo(AetherFlowState.AirbrakeFlare, bridgeSeconds: 0.55f);
                    return;
                }
                if (CurrentState == AetherFlowState.AirbrakeFlare && (transitionBridgeRemaining > 0f || (flight != null && flight.LiveAirbraking)))
                    return;

                desired = fast ? AetherFlowState.Fly : AetherFlowState.Hover;
            }
            else
            {
                // Without ground under the feet there is no braking, no start and no skid
                if (afloat)
                {
                    if (CurrentState != AetherFlowState.Swim) TransitionTo(AetherFlowState.Swim, bridgeSeconds: 0.4f);
                    return;
                }
                bool sitting = animManager.IsAnimationActive("sit");
                bool braking = (loco != null && loco.LiveIsBraking) || smoothedFwdAccel < -2.6f;
                bool launching = smoothedFwdAccel > 2.2f && smoothedSpeedBps > 0.35f && smoothedSpeedBps < 4.5f;
                bool skidding = smoothedSpeedBps > 2.2f && (Math.Abs(smoothedSlipDeg) > 13f || Math.Abs(smoothedLatAccel) > 4.8f);
                bool pivoting = smoothedSpeedBps < 0.65f && Math.Abs(smoothedTurnRate) > 16f && entity.OnGround;
                bool running = animManager.IsAnimationActive("run") || smoothedSpeedBps > 3.4f;
                bool walking = animManager.IsAnimationActive("walk") || smoothedSpeedBps > 0.30f;

                if (!entity.OnGround && Math.Abs(smoothedVertVel) > 0.06f)
                {
                    desired = AetherFlowState.Airborne;
                }
                else if (sitting)
                {
                    desired = AetherFlowState.Sit;
                }
                else if (CurrentState == AetherFlowState.LandingCrouch && transitionBridgeRemaining > 0f)
                {
                    return;
                }
                else if (CurrentState == AetherFlowState.Sit && (walking || running))
                {
                    TransitionTo(AetherFlowState.StandUp, bridgeSeconds: 0.38f);
                    return;
                }
                else if (CurrentState == AetherFlowState.StandUp && transitionBridgeRemaining > 0f)
                {
                    return;
                }
                else if (braking && (CurrentState == AetherFlowState.Run || CurrentState == AetherFlowState.SkidTurn || smoothedSpeedBps > 1.6f))
                {
                    if (CurrentState != AetherFlowState.PlantStop)
                        TransitionTo(AetherFlowState.PlantStop, bridgeSeconds: 0.44f);
                    return;
                }
                else if (CurrentState == AetherFlowState.PlantStop && (transitionBridgeRemaining > 0f || (braking && smoothedSpeedBps > 0.4f)))
                {
                    return;
                }
                else if (skidding)
                {
                    desired = AetherFlowState.SkidTurn;
                }
                else if (launching && (CurrentState == AetherFlowState.Idle || CurrentState == AetherFlowState.PivotStep || CurrentState == AetherFlowState.StandUp))
                {
                    TransitionTo(AetherFlowState.LaunchDrive, bridgeSeconds: 0.35f);
                    return;
                }
                else if (CurrentState == AetherFlowState.LaunchDrive && transitionBridgeRemaining > 0f)
                {
                    return;
                }
                else if (running)
                {
                    desired = AetherFlowState.Run;
                }
                else if (pivoting)
                {
                    desired = AetherFlowState.PivotStep;
                }
                else if (walking)
                {
                    desired = AetherFlowState.Walk;
                }
                else if (CurrentState == AetherFlowState.Run && stateTimer > 0.25f)
                {
                    TransitionTo(AetherFlowState.PlantStop, bridgeSeconds: 0.42f);
                    return;
                }
                else
                {
                    desired = AetherFlowState.Idle;
                }
            }

            if (desired != CurrentState)
            {
                TransitionTo(desired, bridgeSeconds: 0f);
            }
        }

        void TransitionTo(AetherFlowState next, float bridgeSeconds)
        {
            PreviousState = CurrentState;
            CurrentState = next;
            stateTimer = 0f;
            transitionBridgeRemaining = bridgeSeconds;

            // The weight shifts: the body tips and the head holds against it
            float tip = next switch
            {
                AetherFlowState.PlantStop => -9.5f,
                AetherFlowState.AirbrakeFlare => -13.0f,
                AetherFlowState.StandUp => 10.0f,
                AetherFlowState.LaunchDrive => 7.5f,
                AetherFlowState.LandingCrouch => 8.5f,
                _ => 0f
            };
            if (tip != 0f)
            {
                body?.PushZ(tip, inertialFreqHz);
                head?.PushZ(-tip * 0.65f, inertialFreqHz);
            }

            if (next == AetherFlowState.PlantStop || next == AetherFlowState.AirbrakeFlare)
            {
                lantern?.TargetZ.Impulse(-58f);
                foreach (var chain in tailChains)
                    if (chain.Links.Length > 0)
                        chain.Links[0].TargetZ.Impulse(42f);
            }
        }

        /// <summary>
        /// A blow pushes the body away from where it came: from the front the chest goes up, from the side the body tips over its
        /// feet. Harder for a hard blow, less for a heavy animal, and the head stays behind for a moment.
        /// </summary>
        void Flinch(float dt)
        {
            int blows = entity.WatchedAttributes.GetInt("onHurtCounter");
            float away = entity.WatchedAttributes.GetFloat("onHurtDir", -999f), damage = entity.WatchedAttributes.GetFloat("onHurt");
            if (blows != lastBlow && lastBlow >= 0 && away > -900f && damage > 0.05f && entity.Alive)
            {
                float off = away - entity.Pos.Yaw, push = GameMath.Clamp((5f + 1.6f * damage) / massWeightFactor, 5f, 20f);
                float speed = FlinchHz * 2f * (float)Math.PI * 1.9f; // so fast that it gets as far as the push
                flinchPitch.Impulse(push * (float)Math.Cos(off) * speed);
                flinchRoll.Impulse(push * (float)Math.Sin(off) * speed);
                flinchHead.Impulse(-push * (float)Math.Sin(off) * speed);
            }
            lastBlow = blows;
            flinchPitch.Step(0f, FlinchHz, 0.55f, dt); flinchRoll.Step(0f, FlinchHz, 0.55f, dt); flinchHead.Step(0f, FlinchHz, 0.55f, dt);
        }

        const float FlinchHz = 1.9f;
        SpringFloat flinchPitch, flinchRoll, flinchHead;
        int lastBlow = -1;

        void DriveQuadrupedRig(float dt, EntityBehaviorAetherLocomotion loco)
        {
            float breath = (float)Math.Sin(elapsed * profile.BreathFreqHz * (2f * (float)Math.PI)) * profile.BreathAmpDeg;
            float landingDeg = landingSpring.Value;
            Flinch(dt);

            // Physics-driven contextual pitch (nose UP = negative Z, nose DOWN = positive Z)
            float accelPitch = GameMath.Clamp(smoothedFwdAccel * 1.45f, -10f, 9f);
            float flowPitch = CurrentState switch
            {
                AetherFlowState.PlantStop => -9.5f + Math.Min(0f, smoothedFwdAccel * 0.7f),
                AetherFlowState.LaunchDrive => 7.5f,
                AetherFlowState.SkidTurn => -4.5f,
                AetherFlowState.StandUp => -6.0f * (transitionBridgeRemaining / 0.38f),
                AetherFlowState.LandingCrouch => landingDeg * 0.45f,
                AetherFlowState.Run => 3.5f + accelPitch * 0.45f,
                AetherFlowState.Airborne => GameMath.Clamp(-smoothedVertVel * 48f, -18f, 18f),
                _ => accelPitch * 0.55f
            };

            // In water it lies flatter, turns without leaning, and rolls and winds with its strokes. The head stays out
            float goes = GameMath.Clamp(smoothedSpeedBps / 1.2f, 0f, 1f), stroke = (float)Math.Sin(paddle * 2 * Math.PI), wind = 0f, rolls = 0f, headUp = 0f;
            if (swims > 0.001f)
            {
                flowPitch += (GameMath.Lerp(ofTheWater ? -5f : -10f, ofTheWater ? -1f : -6f, goes) + 1.2f * (float)Math.Sin(paddle * 4 * Math.PI) - flowPitch) * swims;
                rolls = swims * stroke * (ofTheWater ? 1.5f : 3f);
                wind = swims * stroke * (ofTheWater ? 3f + 5f * goes : 1.5f);
                headUp = swims * (ofTheWater ? 6f : 12f);
            }

            // Coordinated centripetal cornering lean (real bicycle/horse physics: bank = atan(latAccel / g)!)
            float centripetalBankDeg = (float)(Math.Atan(smoothedLatAccel / AetherAtmosphere.Gravity) * (180.0 / Math.PI));
            float bodyRoll = GameMath.Clamp(
                smoothedTurnRate * profile.BankRollGain * 0.55f + centripetalBankDeg * 0.65f,
                -profile.MaxBankDeg * 1.45f,
                profile.MaxBankDeg * 1.45f
            );

            // Jerk-recovery anticipation cascade: head & neck lead FIRST, shoulders curve, hips swing with lateral slip!
            float spineYaw = GameMath.Clamp(smoothedTurnRate * profile.SpineTurnGain, -26f, 26f);
            float slipHipYaw = GameMath.Clamp(-smoothedSlipDeg * 0.55f, -22f, 22f);
            bodyRoll += (bodyRoll * 0.35f - bodyRoll) * swims;
            float bodyPitch = smoothedSlopeDeg + GameMath.Clamp(flowPitch + landingDeg * 0.35f + breath * 0.45f, -30f, 30f);

            body?.Drive(bodyRoll + rolls + flinchRoll.Value, spineYaw * 0.28f + wind, bodyPitch + flinchPitch.Value, dt, inertialFreqHz);
            abdomen?.Drive(-bodyRoll * 0.42f, -spineYaw * 0.62f + slipHipYaw - 1.6f * wind, -breath * 0.35f - landingDeg * 0.25f, dt, inertialFreqHz);

            // Vestibular head stabilization & turn-lead gaze anticipation
            (float gazeYawDeg, float gazePitchDeg) = ComputeSmoothGaze();
            float jerkLeadBoost = 1f + GameMath.Clamp(smoothedJerk * 0.03f, 0f, 0.45f);
            float headLeadYaw = GameMath.Clamp(gazeYawDeg + spineYaw * 0.90f * jerkLeadBoost + YawOffset + flinchHead.Value - wind, -52f, 52f);
            float headLeadPitch = GameMath.Clamp(gazePitchDeg - bodyPitch * 0.65f + PitchOffset - headUp, -30f, 30f);

            if (neck != null)
            {
                neck.Drive(-bodyRoll * 0.30f - rolls * 0.4f, headLeadYaw * 0.45f, headLeadPitch * 0.40f - breath * 0.5f, dt, inertialFreqHz);
                head?.Drive(-bodyRoll * 0.60f - rolls * 0.6f, headLeadYaw * 0.55f, headLeadPitch * 0.60f, dt, inertialFreqHz);
            }
            else
            {
                head?.Drive(-bodyRoll * 0.65f - rolls, headLeadYaw * 0.85f, headLeadPitch * 0.80f - breath * 0.35f, dt, inertialFreqHz);
            }

            // Expressive ear micro-life (alert swivel + periodic flick + sprint/brake layback)
            earTwitchTimer -= dt;
            if (earTwitchTimer <= 0f)
            {
                earTwitchTimer = 2.2f + (float)((entity.EntityId * 13 + (int)(elapsed * 7)) % 40) * 0.1f;
                earTwitchSide = -earTwitchSide;
                earTwitchPulse = 1f;
            }
            earTwitchPulse = Math.Max(0f, earTwitchPulse - dt * 5.2f);
            float earLayback = CurrentState == AetherFlowState.Run || CurrentState == AetherFlowState.LaunchDrive ? -16f
                             : (CurrentState == AetherFlowState.PlantStop || CurrentState == AetherFlowState.SkidTurn ? -12f : 0f);
            float twitchL = earTwitchSide > 0f ? (float)Math.Sin(earTwitchPulse * Math.PI) * 15f : 0f;
            float twitchR = earTwitchSide < 0f ? (float)Math.Sin(earTwitchPulse * Math.PI) * 15f : 0f;

            earL?.Drive(twitchL * 0.6f, GameMath.Clamp(gazeYawDeg * 0.18f, -12f, 12f), earLayback - twitchL, dt, inertialFreqHz);
            earR?.Drive(-twitchR * 0.6f, GameMath.Clamp(gazeYawDeg * 0.18f, -12f, 12f), earLayback - twitchR, dt, inertialFreqHz);

            // Subtle bounce & sway on Chronofox temporal medallion
            collar?.Drive(-bodyRoll * 0.9f, -spineYaw * 0.35f, GameMath.Clamp(smoothedSpeedBps * 3.2f + Math.Abs(breath) * 2.2f, -15f, 24f), dt, inertialFreqHz);

            // Grounded winged drakes (e.g., Kiln Drake): mantle flare on brake/launch/skid
            float wingFlare = CurrentState == AetherFlowState.PlantStop || CurrentState == AetherFlowState.SkidTurn ? -16f
                            : (CurrentState == AetherFlowState.Run || CurrentState == AetherFlowState.LaunchDrive ? -11f : 0f);
            for (int i = 0; i < wingL.Length; i++)
                wingL[i]?.Drive(wingFlare - breath * 1.4f, 0f, 0f, dt, inertialFreqHz);
            for (int i = 0; i < wingR.Length; i++)
                wingR[i]?.Drive(-wingFlare + breath * 1.4f, 0f, 0f, dt, inertialFreqHz);

            // Layer 4: Procedural Leg Articulation (Braking Brace, Launch Push, Skid Lean, Pivot-Step, Landing Suspension, Slope Adaptation!)
            if (gait is not { Legs: > 0 }) DriveProceduralLegs(dt, bodyRoll, landingDeg);
        }

        void DriveProceduralLegs(float dt, float bodyRoll, float landingDeg)
        {
            if (BoundLegBoneCount == 0) return;

            // Remember right-hand rule around +Z (left) for downward legs (-Y):
            //   -degOffZ swings foot FORWARD (-X); +degOffZ swings foot BACKWARD (+X)!
            float frontUpperZ = 0f, frontLowerZ = 0f;
            float backUpperZ = 0f, backLowerZ = 0f;
            float legRollX = GameMath.Clamp(-bodyRoll * 0.45f, -14f, 14f);
            float legTurnY = GameMath.Clamp(smoothedTurnRate * 0.08f, -12f, 12f);

            // 1. Braking / PlantStop: front legs reach forward to brace, hind legs tuck under hips!
            if (CurrentState == AetherFlowState.PlantStop)
            {
                float brakeIntensity = GameMath.Clamp(0.55f + Math.Abs(smoothedFwdAccel) * 0.08f, 0.45f, 1.15f);
                frontUpperZ -= 22f * brakeIntensity; // Reach forward (-X)
                frontLowerZ += 12f * brakeIntensity; // Lock heel forward
                backUpperZ -= 16f * brakeIntensity;  // Hind legs tuck forward under squat
                backLowerZ += 20f * brakeIntensity;  // Flex hock into crouch
            }
            // 2. LaunchDrive: hind legs drive rearward (+X), forelegs reach into acceleration stride!
            else if (CurrentState == AetherFlowState.LaunchDrive)
            {
                float launchInt = GameMath.Clamp(smoothedFwdAccel * 0.14f, 0.35f, 1.0f);
                frontUpperZ -= 10f * launchInt;
                backUpperZ += 18f * launchInt;
                backLowerZ -= 12f * launchInt;
            }
            // 3. SkidTurn: wide lateral brace + front legs dig into slip direction
            else if (CurrentState == AetherFlowState.SkidTurn)
            {
                float slipInt = GameMath.Clamp(Math.Abs(smoothedSlipDeg) / 28f, 0.35f, 1.0f);
                frontUpperZ -= 12f * slipInt;
                backUpperZ -= 8f * slipInt;
                legRollX += Math.Sign(smoothedSlipDeg) * 10f * slipInt;
            }

            // 4. Landing suspension crouch (2nd-order spring bounce on touchdown!)
            if (Math.Abs(landingDeg) > 0.25f)
            {
                frontUpperZ -= landingDeg * 1.15f;
                frontLowerZ += landingDeg * 1.35f;
                backUpperZ += landingDeg * 1.05f;
                backLowerZ -= landingDeg * 1.25f;
            }

            // 5. Terrain slope counter-reach so feet follow uphill/downhill grades naturally
            if (Math.Abs(smoothedSlopeDeg) > 1.5f)
            {
                frontUpperZ -= smoothedSlopeDeg * 0.42f;
                backUpperZ += smoothedSlopeDeg * 0.35f;
            }

            // 6. Turn-in-place PivotStep: alternating diagonal foot lifts so stationary turns step organically!
            float flPivotZ = 0f, frPivotZ = 0f, blPivotZ = 0f, brPivotZ = 0f;
            float flPivotLowZ = 0f, frPivotLowZ = 0f, blPivotLowZ = 0f, brPivotLowZ = 0f;
            if (CurrentState == AetherFlowState.PivotStep)
            {
                float dir = Math.Sign(smoothedTurnRate);
                float waveA = (float)Math.Sin(pivotPhase * 2.0 * Math.PI);
                float liftA = Math.Max(0f, waveA);
                float liftB = Math.Max(0f, -waveA);
                flPivotZ = -dir * waveA * 14f;
                brPivotZ = dir * waveA * 12f;
                frPivotZ = dir * waveA * 14f;
                blPivotZ = -dir * waveA * 12f;
                flPivotLowZ = liftA * 18f;
                brPivotLowZ = liftA * 16f;
                frPivotLowZ = liftB * 18f;
                blPivotLowZ = liftB * 16f;
            }

            DriveLegList(legFLUpper, legRollX, legTurnY, frontUpperZ + flPivotZ, dt);
            DriveLegList(legFRUpper, legRollX, legTurnY, frontUpperZ + frPivotZ, dt);
            DriveLegList(legBLUpper, -legRollX * 0.7f, -legTurnY * 0.7f, backUpperZ + blPivotZ, dt);
            DriveLegList(legBRUpper, -legRollX * 0.7f, -legTurnY * 0.7f, backUpperZ + brPivotZ, dt);

            DriveLegList(legFLLower, 0f, 0f, frontLowerZ + flPivotLowZ, dt);
            DriveLegList(legFRLower, 0f, 0f, frontLowerZ + frPivotLowZ, dt);
            DriveLegList(legBLLower, 0f, 0f, backLowerZ + blPivotLowZ, dt);
            DriveLegList(legBRLower, 0f, 0f, backLowerZ + brPivotLowZ, dt);
        }

        void DriveLegList(List<ProceduralBone> list, float gx, float gy, float gz, float dt)
        {
            for (int i = 0; i < list.Count; i++)
                list[i].Drive(gx, gy, gz, dt, inertialFreqHz);
        }

        void DriveFlyerRig(float dt)
        {
            float breath = (float)Math.Sin(elapsed * profile.BreathFreqHz * (2f * (float)Math.PI)) * profile.BreathAmpDeg;

            // Coordinated aerodynamic banking: blends real centripetal G-load bank atan(v*omega/g) with turn rate!
            float centripetalBank = (float)(Math.Atan(smoothedLatAccel / AetherAtmosphere.Gravity) * (180.0 / Math.PI));
            float rawBank = smoothedTurnRate * profile.BankRollGain * (0.55f + smoothedSpeedBps * 0.06f) + centripetalBank * 0.55f;
            float bankRoll = GameMath.Clamp(rawBank, -profile.MaxBankDeg * 1.25f, profile.MaxBankDeg * 1.25f);
            float climbPitch = GameMath.Clamp(-smoothedVertVel * 115f, -24f, 24f);
            float accelPitch = GameMath.Clamp(smoothedFwdAccel * 0.9f, -7f, 7f);
            float flarePitch = CurrentState == AetherFlowState.AirbrakeFlare
                ? -15f * Math.Max(0.45f, (float)Math.Sin(GameMath.Clamp(transitionBridgeRemaining / 0.55f, 0f, 1f) * Math.PI))
                : 0f;

            Flinch(dt);
            body?.Drive(bankRoll + flinchRoll.Value, GameMath.Clamp(-smoothedSlipDeg * 0.25f, -14f, 14f), climbPitch + accelPitch + flarePitch + breath * 0.5f + flinchPitch.Value, dt, inertialFreqHz);

            // Head & neck gaze tracking + turn anticipation (head looks into the turn FIRST on jerk turns!)
            if (head != null || neck != null)
            {
                float spineYaw = GameMath.Clamp(smoothedTurnRate * profile.SpineTurnGain, -24f, 24f);
                (float gazeYawDeg, float gazePitchDeg) = ComputeSmoothGaze();
                float leadYaw = GameMath.Clamp(gazeYawDeg * 0.65f + spineYaw * 0.95f + YawOffset + flinchHead.Value, -46f, 46f);
                float leadPitch = GameMath.Clamp(gazePitchDeg * 0.55f - climbPitch * 0.48f + PitchOffset, -26f, 26f);
                if (neck != null)
                {
                    neck.Drive(-bankRoll * 0.28f, leadYaw * 0.45f, leadPitch * 0.42f, dt, inertialFreqHz);
                    head?.Drive(-bankRoll * 0.42f, leadYaw * 0.55f, leadPitch * 0.58f, dt, inertialFreqHz);
                }
                else
                {
                    head?.Drive(-bankRoll * 0.45f, leadYaw * 0.80f, leadPitch * 0.75f, dt, inertialFreqHz);
                }
            }

            // Velocity-reactive aerodynamic wing sweep, flap effort, glide lock, stall buffet & harpoon struggle thrash
            float tetherStrain = GameMath.Clamp(entity.WatchedAttributes.GetFloat("aetherTetherStrain", 0f), 0f, 1f);
            float aeroEffort = Math.Max(GameMath.Clamp(entity.WatchedAttributes.GetFloat("aetherFlightEffort", 0f), 0f, 1f), tetherStrain);
            string flightState = entity.WatchedAttributes.GetString("aetherFlightState", "");
            bool isStalling = flightState == "stalling";
            bool isDiving = flightState == "diving", isGliding = (isDiving || flightState == "gliding") && tetherStrain < 0.15f;
            bool isFlapping = flightState == "flapping" || tetherStrain >= 0.15f;

            float speedSweep = GameMath.Clamp(smoothedSpeedBps * 1.45f, 0f, 18f) + (isDiving ? 32f : isGliding ? 5f : 0f); // to come down it folds the wings back
            float diveFlex = GameMath.Clamp(smoothedVertVel * 55f, -12f, 12f);
            float flareCup = CurrentState == AetherFlowState.AirbrakeFlare ? -12f : 0f;
            // The clip beats the wings. Effort makes its strokes bigger; in a glide the wings are held out nearly still.
            coming.Look(animManager.Animator, animManager.ActiveAnimationsByAnimCode, frameTime);
            strokeGain.Step(isGliding ? -0.65f : isFlapping ? 0.10f + aeroEffort * 0.35f : 0f, 1.1f, 1f, dt);
            float stallBuffet = (isStalling ? (float)Math.Sin(elapsed * 29f) * 4.5f : 0f) + (tetherStrain > 0.25f ? (float)Math.Sin(elapsed * 23f) * (tetherStrain * 6.5f) : 0f);

            for (int i = 0; i < wingL.Length; i++)
            {
                float seg = 1f + i * 0.35f;
                wingL[i]?.Drive(diveFlex * seg + flareCup * 0.55f + stallBuffet * (0.5f + i * 0.4f), (speedSweep + flareCup) * (0.55f + i * 0.25f), 0f, dt, inertialFreqHz, coming.DegX(wingL[i]) * strokeGain.Value);
            }
            for (int i = 0; i < wingR.Length; i++)
            {
                float seg = 1f + i * 0.35f;
                wingR[i]?.Drive(-diveFlex * seg - flareCup * 0.55f - stallBuffet * (0.5f + i * 0.4f), -(speedSweep + flareCup) * (0.55f + i * 0.25f), 0f, dt, inertialFreqHz, coming.DegX(wingR[i]) * strokeGain.Value);
            }
            for (int i = 0; i < extraWingL.Length; i++)
                extraWingL[i]?.Drive(diveFlex * 0.8f + flareCup * 0.35f, speedSweep * 0.45f, 0f, dt, inertialFreqHz, coming.DegX(extraWingL[i]) * strokeGain.Value);
            for (int i = 0; i < extraWingR.Length; i++)
                extraWingR[i]?.Drive(-diveFlex * 0.8f - flareCup * 0.35f, -speedSweep * 0.45f, 0f, dt, inertialFreqHz, coming.DegX(extraWingR[i]) * strokeGain.Value);

            // Tuck flyer legs sleekly backward during high-speed flight, extend down when airbraking/hovering!
            if (BoundLegBoneCount > 0)
            {
                float tuckZ = CurrentState == AetherFlowState.AirbrakeFlare
                    ? -18f // Reach talons forward to prepare landing/flare
                    : GameMath.Clamp(smoothedSpeedBps * 2.4f, 0f, 26f); // Tuck legs cleanly rearward at cruise!
                DriveLegList(legFLUpper, -bankRoll * 0.2f, 0f, tuckZ, dt);
                DriveLegList(legFRUpper, -bankRoll * 0.2f, 0f, tuckZ, dt);
                DriveLegList(legBLUpper, -bankRoll * 0.2f, 0f, tuckZ * 1.15f, dt);
                DriveLegList(legBRUpper, -bankRoll * 0.2f, 0f, tuckZ * 1.15f, dt);
                DriveLegList(legFLLower, 0f, 0f, -tuckZ * 0.4f, dt);
                DriveLegList(legFRLower, 0f, 0f, -tuckZ * 0.4f, dt);
                DriveLegList(legBLLower, 0f, 0f, -tuckZ * 0.4f, dt);
                DriveLegList(legBRLower, 0f, 0f, -tuckZ * 0.4f, dt);
            }

            // Hanging brass lantern pendulum: trails backward with airspeed, swings forward on braking, damped roll against bank
            if (lantern != null)
            {
                float swingRoll = GameMath.Clamp(-bankRoll * 0.35f + (float)Math.Sin(elapsed * 2.1f) * 4.0f, -34f, 34f);
                float swingBack = GameMath.Clamp(smoothedSpeedBps * 2.8f + smoothedFwdAccel * 2.6f + flarePitch * 0.7f, -28f, 38f);
                lantern.Drive(swingRoll, 0f, swingBack, dt, inertialFreqHz);
            }
        }

        (float yawDeg, float pitchDeg) ComputeSmoothGaze()
        {
            if (entity.Api is not ICoreClientAPI capi || entity.AnimManager.IsAnimationActive("eat")) return (0f, 0f); // it looks at its food
            var playerEnt = capi.World?.Player?.Entity;
            if (playerEnt == null || playerEnt.MountedOn?.Entity == entity) return (0f, 0f); // it does not look round at its own rider

            double dx = playerEnt.Pos.X - entity.Pos.X;
            double dy = (playerEnt.Pos.Y + playerEnt.LocalEyePos.Y) - (entity.Pos.Y + entity.Properties.EyeHeight);
            double dz = playerEnt.Pos.Z - entity.Pos.Z;
            double distSq = dx * dx + dy * dy + dz * dz;
            if (distSq > profile.GazeRangeBlocks * profile.GazeRangeBlocks || distSq < 0.04)
                return (0f, 0f);

            // Vintage Story entity horizontal forward at Pos.Yaw: (+sin(yaw), +cos(yaw))
            float targetWorldYaw = (float)Math.Atan2(dx, dz);
            float relYawRad = WrapAngleRad(targetWorldYaw - entity.Pos.Yaw);
            float relYawDeg = relYawRad * (180f / (float)Math.PI);

            // Only track targets within natural front visual cone (~±82°)
            if (Math.Abs(relYawDeg) > 82f) return (0f, 0f);

            double horiz = Math.Sqrt(dx * dx + dz * dz);
            float relPitchDeg = (float)(Math.Atan2(dy, Math.Max(0.2, horiz)) * (180.0 / Math.PI));
            // Local -X forward: +degOffY rotates nose LEFT (+Z), -degOffZ lifts nose UP (+Y)
            return (GameMath.Clamp(relYawDeg * 0.72f, -45f, 45f), GameMath.Clamp(-relPitchDeg * 0.65f, -24f, 24f));
        }

        /// <summary>Where the joint of a part is along the resting model, in blocks.</summary>
        static double? JointAlong(List<ElementPose> poses, ElementPose wanted, float[] above)
        {
            foreach (var pose in poses ?? new List<ElementPose>())
            {
                var e = pose.ForElement; var o = e.RotationOrigin ?? new double[3];
                if (ReferenceEquals(pose, wanted)) return above[0] * o[0] / 16 + above[4] * o[1] / 16 + above[8] * o[2] / 16 + above[12];
                var own = Mat4f.Create();
                Mat4f.Mul(own, above, e.GetLocalTransformMatrix(0));
                if (JointAlong(pose.ChildElementPoses, wanted, own) is { } found) return found;
            }
            return null;
        }

        static float WrapAngleRad(float rad)
        {
            if (!float.IsFinite(rad)) return 0f;
            return (float)Math.IEEERemainder(rad, 2.0 * Math.PI);
        }
    }
}
