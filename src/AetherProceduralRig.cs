using System;
using System.Collections.Generic;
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
            if (dt <= 0f) return;
            // Substep if framerate dips so stiff springs never overshoot or diverge.
            int steps = dt > 0.025f ? 2 : 1;
            float h = Math.Min(dt, 0.05f) / steps;
            float omega = frequencyHz * (2f * (float)Math.PI);
            float omega2 = omega * omega;
            float twoZetaOmega = 2f * dampingRatio * omega;

            for (int i = 0; i < steps; i++)
            {
                float accel = (target - Value) * omega2 - Velocity * twoZetaOmega;
                Velocity += accel * h;
                Value += Velocity * h;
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
    /// your last animation"): e.g. Run -> PlantStop -> Idle, Sit -> StandUp -> Walk, Fly -> AirbrakeFlare -> Hover.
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
        Airborne
    }

    /// <summary>Per-bone spring smoother + zero-pop pose inertializer writing into ElementPose.degOffX/Y/Z.</summary>
    public sealed class ProceduralBone
    {
        public readonly string Name;
        public readonly ElementPose Pose;
        public SpringFloat TargetX, TargetY, TargetZ;
        public SpringFloat InertialX, InertialY, InertialZ;
        public float Freq;
        public float Damping;
        float lastOutX, lastOutY, lastOutZ;

        public ProceduralBone(string name, ElementPose pose, float freq = 3.2f, float damping = 0.85f)
        {
            Name = name;
            Pose = pose;
            Freq = freq;
            Damping = damping;
        }

        public void Drive(float goalX, float goalY, float goalZ, float dt)
        {
            TargetX.Step(goalX, Freq, Damping, dt);
            TargetY.Step(goalY, Freq, Damping, dt);
            TargetZ.Step(goalZ, Freq, Damping, dt);

            // Inertialization residual always decays critically (damping = 1.0) back to zero.
            InertialX.Step(0f, 3.6f, 1.0f, dt);
            InertialY.Step(0f, 3.6f, 1.0f, dt);
            InertialZ.Step(0f, 3.6f, 1.0f, dt);

            float outX = GameMath.Clamp(TargetX.Value + InertialX.Value, -75f, 75f);
            float outY = GameMath.Clamp(TargetY.Value + InertialY.Value, -75f, 75f);
            float outZ = GameMath.Clamp(TargetZ.Value + InertialZ.Value, -75f, 75f);

            Pose.degOffX = outX;
            Pose.degOffY = outY;
            Pose.degOffZ = outZ;

            lastOutX = outX;
            lastOutY = outY;
            lastOutZ = outZ;
        }

        /// <summary>Captures a smooth inertial impulse when an animation transition occurs.</summary>
        public void AbsorbTransition(float kickX, float kickY, float kickZ, float velScale = 0.35f)
        {
            InertialX.AddOffset(kickX, -TargetX.Velocity * velScale);
            InertialY.AddOffset(kickY, -TargetY.Velocity * velScale);
            InertialZ.AddOffset(kickZ, -TargetZ.Velocity * velScale);
        }

        public (float x, float y, float z) LastOutput => (lastOutX, lastOutY, lastOutZ);
    }

    /// <summary>Cascading multi-segment spring chain (tails, antennae, wingtips, hanging lanterns).</summary>
    public sealed class ProceduralSpringChain
    {
        public readonly ProceduralBone[] Links;
        public readonly float YawDragGain;
        public readonly float PitchDragGain;
        public readonly float SwayAmpDeg;
        public readonly float SwayFreqHz;
        public readonly float PhaseOffset;

        public ProceduralSpringChain(
            ProceduralBone[] links,
            float yawDragGain = 0.45f,
            float pitchDragGain = 0.25f,
            float swayAmpDeg = 4.5f,
            float swayFreqHz = 0.65f,
            float phaseOffset = 0f)
        {
            Links = links;
            YawDragGain = yawDragGain;
            PitchDragGain = pitchDragGain;
            SwayAmpDeg = swayAmpDeg;
            SwayFreqHz = swayFreqHz;
            PhaseOffset = phaseOffset;
        }

        public void Update(float dt, float time, float turnRateDegPerSec, float fwdAccel, float vertVel, float speedRatio, float aeroEffort = 0f, bool ventingDive = false)
        {
            float parentLagY = 0f;
            float parentLagZ = 0f;
            bool longSerpent = Links.Length >= 8;
            float maxYaw = longSerpent ? 28f : 38f;
            float maxPitch = longSerpent ? 18f : 30f;
            float phaseStep = longSerpent ? 0.58f : 0.85f;
            // Wingless Lung dragons visibly accelerate S-wave aero-swimming thrust under heavy climb/headwind load, and tuck sleek when venting!
            float waveFreqMult = ventingDive ? 0.55f : (1f + aeroEffort * (longSerpent ? 0.85f : 0.35f));
            float waveAmpMult = ventingDive ? 0.38f : (1f + aeroEffort * (longSerpent ? 0.90f : 0.25f));

            for (int i = 0; i < Links.Length; i++)
            {
                var link = Links[i];
                if (link == null) continue;

                float idxFactor = Math.Min(2.45f, 1f + i * (longSerpent ? 0.16f : 0.32f));
                float wavePhase = time * SwayFreqHz * waveFreqMult * (2f * (float)Math.PI) + PhaseOffset - i * phaseStep;
                float swayY = (float)Math.Sin(wavePhase) * SwayAmpDeg * waveAmpMult * idxFactor * (1f + speedRatio * 0.35f);
                float swayZ = (float)Math.Cos(wavePhase * 0.8f) * (SwayAmpDeg * 0.42f) * waveAmpMult * idxFactor;

                // Chain lags behind body turnRate & acceleration, cascading progressively down each link.
                float targetY = GameMath.Clamp(-turnRateDegPerSec * YawDragGain * idxFactor + parentLagY * 0.42f + swayY, -maxYaw, maxYaw);
                float targetZ = GameMath.Clamp(-fwdAccel * PitchDragGain * idxFactor - vertVel * (longSerpent ? 10f : 18f) * idxFactor + parentLagZ * 0.32f + swayZ, -maxPitch, maxPitch);

                link.Drive(0f, targetY, targetZ, dt);
                parentLagY = link.TargetY.Value;
                parentLagZ = link.TargetZ.Value;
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
                new[] { "Seg1", "Seg2", "Seg3", "Seg4", "Seg5", "Seg6", "Seg7", "Seg8", "Seg9", "Seg10", "TailPlume" },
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
                new[] { "TailSeg1", "TailSeg2", "TailSeg3", "TailSeg4", "TailPlume" },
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
            HeadChains = new[]
            {
                new[] { "AntlerL" },
                new[] { "AntlerR" },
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
            HeadChains = new[]
            {
                new[] { "AntlerL" },
                new[] { "AntlerR" },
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
            HeadChains = new[]
            {
                new[] { "HornL" },
                new[] { "HornR" },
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
                new[] { "HornL" },
                new[] { "HornR" },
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
            HeadChains = new[]
            {
                new[] { "AntlerL" },
                new[] { "AntlerR" },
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
            HeadChains = new[]
            {
                new[] { "AntlerL" },
                new[] { "AntlerR" },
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
            HeadChains = new[]
            {
                new[] { "HornL" },
                new[] { "HornR" },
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
            HeadChains = new[]
            {
                new[] { "AntlerL" },
                new[] { "AntlerR" },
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
            HeadChains = new[]
            {
                new[] { "HornL" },
                new[] { "HornR" },
            },
        };
    }

    /// <summary>
    /// Reusable, zero-Harmony procedural animation rig implementing IHeadController.
    /// Runs every client render frame right before ClientAnimator builds GPU bone matrices:
    ///   - Layer 1: Context-aware locomotion flow states (PlantStop, StandUp, AirbrakeFlare) + gait phase sync
    ///   - Layer 2: Zero-pop per-bone pose inertialization across state changes
    ///   - Layer 3: Velocity-driven spine bending, flight banking, climb/dive pitch & gaze anticipation
    ///   - Layer 4: 2nd-order cascading spring chains (twin tails, ears, hanging brass lantern, wingtips)
    ///   - Layer 5: Ground slope pitch alignment for natural uphill/downhill locomotion
    /// </summary>
    public sealed class AetherProceduralRig : IHeadController
    {
        readonly EntityAgent entity;
        readonly IAnimationManager animManager;
        readonly AetherRigProfile profile;
        readonly List<ProceduralBone> allBones = new();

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

        public float YawOffset { get; set; }
        public float PitchOffset { get; set; }

        public AetherFlowState CurrentState { get; private set; }
        public AetherFlowState PreviousState { get; private set; }
        public long FramesDriven { get; private set; }

        float elapsed;
        float stateTimer;
        float transitionBridgeRemaining;
        float prevYaw;
        float prevSpeedXZ;
        float smoothedTurnRate;
        float smoothedFwdAccel;
        float smoothedSpeedXZ;
        float smoothedVertVel;
        float smoothedSlopeDeg;
        float slopeSampleCooldown;
        float earTwitchTimer = 2.5f;
        float earTwitchSide = 1f;
        float earTwitchPulse;
        float gaitPhase;
        bool initializedKinematics;

        public AetherProceduralRig(IAnimationManager animationManager, EntityAgent entity, AetherRigProfile profile)
        {
            animManager = animationManager;
            this.entity = entity;
            this.profile = profile;

            body = Bind(profile.BodyBone, freq: 3.4f, damping: 0.92f);
            abdomen = Bind(profile.AbdomenBone, freq: 3.0f, damping: 0.85f);
            neck = Bind(profile.NeckBone, freq: 3.8f, damping: 0.88f);
            head = Bind(profile.HeadBone, freq: 4.4f, damping: 0.84f);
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
                        yawDragGain: longSerpent ? 0.18f : (profile.IsFlyer ? 0.32f : 0.42f),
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
                        yawDragGain: 0.28f,
                        pitchDragGain: 0.22f,
                        swayAmpDeg: 5.5f,
                        swayFreqHz: 0.90f,
                        phaseOffset: c * (float)Math.PI * 0.75f
                    ));
                }
            }

            CurrentState = profile.IsFlyer ? AetherFlowState.Hover : AetherFlowState.Idle;
            PreviousState = CurrentState;
        }

        ProceduralBone Bind(string boneName, float freq, float damping)
        {
            if (string.IsNullOrEmpty(boneName) || animManager?.Animator == null) return null;
            ElementPose pose = animManager.Animator.GetPosebyName(boneName);
            if (pose == null) return null;
            var pb = new ProceduralBone(boneName, pose, freq, damping);
            allBones.Add(pb);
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

        public void OnFrame(float dt)
        {
            if (dt <= 0f || !entity.Alive) return;
            float clampedDt = Math.Min(dt, 0.05f);
            elapsed += clampedDt;
            stateTimer += clampedDt;
            FramesDriven++;

            // 1. Measure real-time kinematics from entity motion & heading
            float yaw = entity.Pos.Yaw;
            float vx = (float)entity.Pos.Motion.X;
            float vy = (float)entity.Pos.Motion.Y;
            float vz = (float)entity.Pos.Motion.Z;
            float speedXZ = (float)Math.Sqrt(vx * vx + vz * vz);

            if (!initializedKinematics)
            {
                prevYaw = yaw;
                prevSpeedXZ = speedXZ;
                initializedKinematics = true;
            }

            float rawDeltaYaw = WrapAngleRad(yaw - prevYaw);
            float rawTurnDegPerSec = (rawDeltaYaw * (180f / (float)Math.PI)) / Math.Max(0.004f, clampedDt);
            rawTurnDegPerSec = GameMath.Clamp(rawTurnDegPerSec, -220f, 220f);
            float rawFwdAccel = GameMath.Clamp((speedXZ - prevSpeedXZ) / Math.Max(0.004f, clampedDt), -3.5f, 3.5f);

            prevYaw = yaw;
            prevSpeedXZ = speedXZ;

            float smooth = Math.Min(1f, clampedDt * 8.5f);
            smoothedTurnRate += (rawTurnDegPerSec - smoothedTurnRate) * smooth;
            smoothedFwdAccel += (rawFwdAccel - smoothedFwdAccel) * Math.Min(1f, clampedDt * 6.0f);
            smoothedSpeedXZ += (speedXZ - smoothedSpeedXZ) * smooth;
            smoothedVertVel += (vy - smoothedVertVel) * smooth;

            // Advance continuous locomotion stride phase so walk <-> run syncs footsteps smoothly
            gaitPhase = (gaitPhase + clampedDt * (0.8f + smoothedSpeedXZ * 16f)) % 1f;

            // 2. Context-aware Flow State Machine ("animation depends on your last animation")
            UpdateFlowState(clampedDt);

            // 3. Optional terrain slope sampling (every ~0.12s for cheap zero-GC ground awareness)
            if (profile.AlignToTerrainSlope)
            {
                slopeSampleCooldown -= clampedDt;
                if (slopeSampleCooldown <= 0f)
                {
                    slopeSampleCooldown = 0.12f;
                    smoothedSlopeDeg = SampleTerrainSlopeDeg();
                }
            }

            // 4. Drive procedural rig layers
            if (profile.IsFlyer)
                DriveFlyerRig(clampedDt);
            else
                DriveQuadrupedRig(clampedDt);

            // 5. Drive cascading secondary-motion spring chains (tails / ribbons / whiskers / antennae)
            float speedRatio = GameMath.Clamp(smoothedSpeedXZ * 10f, 0f, 1.5f);
            float tetherStrain = GameMath.Clamp(entity.WatchedAttributes.GetFloat("aetherTetherStrain", 0f), 0f, 1f);
            float aeroEffort = Math.Max(GameMath.Clamp(entity.WatchedAttributes.GetFloat("aetherFlightEffort", 0f), 0f, 1f), tetherStrain);
            bool ventingDive = entity.WatchedAttributes.GetString("aetherFlightState", "") == "venting";
            for (int i = 0; i < tailChains.Count; i++)
            {
                tailChains[i].Update(clampedDt, elapsed, smoothedTurnRate, smoothedFwdAccel, smoothedVertVel, speedRatio, aeroEffort, ventingDive);
            }
            for (int i = 0; i < headChains.Count; i++)
            {
                headChains[i].Update(clampedDt, elapsed, smoothedTurnRate, smoothedFwdAccel, smoothedVertVel, speedRatio, aeroEffort * 0.4f, ventingDive);
            }
        }

        void UpdateFlowState(float dt)
        {
            if (transitionBridgeRemaining > 0f)
            {
                transitionBridgeRemaining -= dt;
            }

            AetherFlowState desired;
            if (profile.IsFlyer)
            {
                bool fast = smoothedSpeedXZ > 0.085f || animManager.IsAnimationActive("fly");
                if (!fast && CurrentState == AetherFlowState.Fly && smoothedFwdAccel < -0.18f)
                {
                    // Fly -> Hover bridges smoothly through an aerodynamic Airbrake Flare!
                    TransitionTo(AetherFlowState.AirbrakeFlare, bridgeSeconds: 0.55f);
                    return;
                }
                if (CurrentState == AetherFlowState.AirbrakeFlare && transitionBridgeRemaining > 0f)
                    return;

                desired = fast ? AetherFlowState.Fly : AetherFlowState.Hover;
            }
            else
            {
                bool sitting = animManager.IsAnimationActive("sit");
                bool running = animManager.IsAnimationActive("run") || smoothedSpeedXZ > 0.032f;
                bool walking = animManager.IsAnimationActive("walk") || smoothedSpeedXZ > 0.004f;

                if (!entity.OnGround && Math.Abs(smoothedVertVel) > 0.06f)
                {
                    desired = AetherFlowState.Airborne;
                }
                else if (sitting)
                {
                    desired = AetherFlowState.Sit;
                }
                else if (CurrentState == AetherFlowState.Sit && (walking || running))
                {
                    // Sit -> Walk bridges through a natural StandUp rise instead of sliding while seated!
                    TransitionTo(AetherFlowState.StandUp, bridgeSeconds: 0.38f);
                    return;
                }
                else if (CurrentState == AetherFlowState.StandUp && transitionBridgeRemaining > 0f)
                {
                    return;
                }
                else if (running)
                {
                    desired = AetherFlowState.Run;
                }
                else if (walking)
                {
                    desired = AetherFlowState.Walk;
                }
                else if ((CurrentState == AetherFlowState.Run || (CurrentState == AetherFlowState.Walk && smoothedFwdAccel < -0.12f)) && stateTimer > 0.25f)
                {
                    // Run -> Idle bridges through a physical PlantStop deceleration recoil!
                    TransitionTo(AetherFlowState.PlantStop, bridgeSeconds: 0.42f);
                    return;
                }
                else if (CurrentState == AetherFlowState.PlantStop && transitionBridgeRemaining > 0f)
                {
                    return;
                }
                else
                {
                    desired = AetherFlowState.Idle;
                }
            }

            if (desired != CurrentState)
            {
                // Phase-sync walk <-> run stride frame so legs never teleport on speed change
                if ((CurrentState == AetherFlowState.Walk && desired == AetherFlowState.Run) ||
                    (CurrentState == AetherFlowState.Run && desired == AetherFlowState.Walk))
                {
                    SyncGaitClipPhase(desired == AetherFlowState.Run ? "run" : "walk");
                }
                TransitionTo(desired, bridgeSeconds: 0f);
            }
        }

        void TransitionTo(AetherFlowState next, float bridgeSeconds)
        {
            PreviousState = CurrentState;
            CurrentState = next;
            stateTimer = 0f;
            transitionBridgeRemaining = bridgeSeconds;

            // Trigger zero-pop Pose Inertialization across all bones + contextual momentum kicks!
            float stopKickZ = next == AetherFlowState.PlantStop ? -8.5f
                            : next == AetherFlowState.AirbrakeFlare ? -12.0f
                            : next == AetherFlowState.StandUp ? 10.0f
                            : 0f;

            for (int i = 0; i < allBones.Count; i++)
            {
                var b = allBones[i];
                float kickZ = (b == body) ? stopKickZ : (b == head ? -stopKickZ * 0.6f : 0f);
                b.AbsorbTransition(0f, 0f, kickZ, velScale: 0.30f);
            }

            // Secondary momentum surge on lantern / tails when braking hard
            if (next == AetherFlowState.PlantStop || next == AetherFlowState.AirbrakeFlare)
            {
                lantern?.TargetZ.Impulse(-55f);
                foreach (var chain in tailChains)
                    if (chain.Links.Length > 0)
                        chain.Links[0].TargetZ.Impulse(38f);
            }
        }

        void SyncGaitClipPhase(string targetAnimCode)
        {
            var running = animManager?.Animator?.GetAnimationState(targetAnimCode);
            if (running?.Animation != null && running.Animation.QuantityFrames > 1)
            {
                running.CurrentFrame = gaitPhase * (running.Animation.QuantityFrames - 1);
            }
        }

        void DriveQuadrupedRig(float dt)
        {
            float breath = (float)Math.Sin(elapsed * profile.BreathFreqHz * (2f * (float)Math.PI)) * profile.BreathAmpDeg;

            // Contextual flow pitch & lean
            float flowPitch = CurrentState switch
            {
                AetherFlowState.PlantStop => -7.5f,
                AetherFlowState.StandUp => -6.0f * (transitionBridgeRemaining / 0.38f),
                AetherFlowState.Run => 4.0f,
                AetherFlowState.Airborne => GameMath.Clamp(-smoothedVertVel * 48f, -18f, 18f),
                _ => GameMath.Clamp(smoothedFwdAccel * 5.0f, -5f, 5f)
            };

            // Spine curves gracefully into turns: head & neck anticipate, abdomen trails
            float spineYaw = GameMath.Clamp(smoothedTurnRate * profile.SpineTurnGain, -24f, 24f);
            float bodyRoll = GameMath.Clamp(smoothedTurnRate * profile.BankRollGain, -profile.MaxBankDeg, profile.MaxBankDeg);
            float bodyPitch = GameMath.Clamp(smoothedSlopeDeg + flowPitch + breath * 0.45f, -28f, 28f);

            body?.Drive(bodyRoll, spineYaw * 0.25f, bodyPitch, dt);
            abdomen?.Drive(-bodyRoll * 0.4f, -spineYaw * 0.65f, -smoothedSlopeDeg * 0.25f - breath * 0.35f, dt);

            // Gaze tracking: smoothly look toward nearest player (or lead into turn direction)
            (float gazeYawDeg, float gazePitchDeg) = ComputeSmoothGaze();
            float headLeadYaw = GameMath.Clamp(gazeYawDeg + spineYaw * 0.75f + YawOffset, -48f, 48f);
            float headLeadPitch = GameMath.Clamp(gazePitchDeg - bodyPitch * 0.55f + PitchOffset, -28f, 28f);

            if (neck != null)
            {
                neck.Drive(0f, headLeadYaw * 0.42f, headLeadPitch * 0.38f - breath * 0.5f, dt);
                head?.Drive(-bodyRoll * 0.45f, headLeadYaw * 0.58f, headLeadPitch * 0.62f, dt);
            }
            else
            {
                head?.Drive(-bodyRoll * 0.45f, headLeadYaw * 0.85f, headLeadPitch * 0.80f - breath * 0.35f, dt);
            }

            // Expressive ear micro-life (alert swivel + periodic independent flick + speed layback)
            earTwitchTimer -= dt;
            if (earTwitchTimer <= 0f)
            {
                earTwitchTimer = 2.2f + (float)((entity.EntityId * 13 + (int)(elapsed * 7)) % 40) * 0.1f;
                earTwitchSide = -earTwitchSide;
                earTwitchPulse = 1f;
            }
            earTwitchPulse = Math.Max(0f, earTwitchPulse - dt * 5.2f);
            float earLayback = CurrentState == AetherFlowState.Run ? -16f : (CurrentState == AetherFlowState.PlantStop ? -10f : 0f);
            float twitchL = earTwitchSide > 0f ? (float)Math.Sin(earTwitchPulse * Math.PI) * 15f : 0f;
            float twitchR = earTwitchSide < 0f ? (float)Math.Sin(earTwitchPulse * Math.PI) * 15f : 0f;

            earL?.Drive(twitchL * 0.6f, GameMath.Clamp(gazeYawDeg * 0.18f, -12f, 12f), earLayback - twitchL, dt);
            earR?.Drive(-twitchR * 0.6f, GameMath.Clamp(gazeYawDeg * 0.18f, -12f, 12f), earLayback - twitchR, dt);

            // Subtle bounce & sway on Chronofox temporal medallion
            collar?.Drive(-bodyRoll * 0.9f, -spineYaw * 0.35f, GameMath.Clamp(smoothedSpeedXZ * 110f + Math.Abs(breath) * 2.2f, -15f, 24f), dt);

            // Grounded winged drakes (e.g., Kiln Drake): subtle breathing wing mantle & run-flare
            float wingFlare = CurrentState == AetherFlowState.Run ? -10f : (CurrentState == AetherFlowState.PlantStop ? -14f : 0f);
            for (int i = 0; i < wingL.Length; i++)
                wingL[i]?.Drive(wingFlare - breath * 1.4f, 0f, 0f, dt);
            for (int i = 0; i < wingR.Length; i++)
                wingR[i]?.Drive(-wingFlare + breath * 1.4f, 0f, 0f, dt);
        }

        void DriveFlyerRig(float dt)
        {
            float breath = (float)Math.Sin(elapsed * profile.BreathFreqHz * (2f * (float)Math.PI)) * profile.BreathAmpDeg;

            // Banking roll inward into turns (+turnRate = left turn -> +degOffX dips left wing) & climb/dive pitch + AirbrakeFlare!
            float bankRoll = GameMath.Clamp(smoothedTurnRate * profile.BankRollGain * (0.75f + smoothedSpeedXZ * 4.5f), -profile.MaxBankDeg, profile.MaxBankDeg);
            float climbPitch = GameMath.Clamp(-smoothedVertVel * 115f, -24f, 24f);
            float flarePitch = CurrentState == AetherFlowState.AirbrakeFlare
                ? -14f * (float)Math.Sin((transitionBridgeRemaining / 0.55f) * Math.PI)
                : 0f;

            body?.Drive(bankRoll, 0f, climbPitch + flarePitch + breath * 0.5f, dt);

            // Head & neck gaze tracking + turn anticipation for winged dragons/serpents/moths
            if (head != null || neck != null)
            {
                float spineYaw = GameMath.Clamp(smoothedTurnRate * profile.SpineTurnGain, -22f, 22f);
                (float gazeYawDeg, float gazePitchDeg) = ComputeSmoothGaze();
                float leadYaw = GameMath.Clamp(gazeYawDeg * 0.65f + spineYaw * 0.85f + YawOffset, -42f, 42f);
                float leadPitch = GameMath.Clamp(gazePitchDeg * 0.55f - climbPitch * 0.45f + PitchOffset, -24f, 24f);
                if (neck != null)
                {
                    neck.Drive(-bankRoll * 0.25f, leadYaw * 0.45f, leadPitch * 0.42f, dt);
                    head?.Drive(-bankRoll * 0.35f, leadYaw * 0.55f, leadPitch * 0.58f, dt);
                }
                else
                {
                    head?.Drive(-bankRoll * 0.35f, leadYaw * 0.80f, leadPitch * 0.75f, dt);
                }
            }

            // Velocity-reactive aerodynamic wing sweep, flap effort, glide lock, stall buffet & harpoon struggle thrash
            float tetherStrain = GameMath.Clamp(entity.WatchedAttributes.GetFloat("aetherTetherStrain", 0f), 0f, 1f);
            float aeroEffort = Math.Max(GameMath.Clamp(entity.WatchedAttributes.GetFloat("aetherFlightEffort", 0f), 0f, 1f), tetherStrain);
            string flightState = entity.WatchedAttributes.GetString("aetherFlightState", "");
            bool isStalling = flightState == "stalling";
            bool isGliding = flightState == "gliding" && tetherStrain < 0.15f;
            bool isFlapping = flightState == "flapping" || tetherStrain >= 0.15f;

            float speedSweep = GameMath.Clamp(smoothedSpeedXZ * 55f, 0f, 16f) + (isGliding ? 5f : 0f);
            float diveFlex = GameMath.Clamp(smoothedVertVel * 55f, -12f, 12f);
            float flareCup = CurrentState == AetherFlowState.AirbrakeFlare ? -10f : 0f;
            float activeFlap = isFlapping ? (float)Math.Sin(elapsed * (11f + aeroEffort * 7f)) * (7f + aeroEffort * 9f) : 0f;
            float stallBuffet = (isStalling ? (float)Math.Sin(elapsed * 29f) * 4.5f : 0f) + (tetherStrain > 0.25f ? (float)Math.Sin(elapsed * 23f) * (tetherStrain * 6.5f) : 0f);

            for (int i = 0; i < wingL.Length; i++)
            {
                float seg = 1f + i * 0.35f;
                // Left wing (+Z): -X lifts UP, +Y sweeps BACK
                wingL[i]?.Drive(diveFlex * seg + flareCup * 0.5f + activeFlap * seg + stallBuffet * (0.5f + i * 0.4f), (speedSweep + flareCup) * (0.55f + i * 0.25f), 0f, dt);
            }
            for (int i = 0; i < wingR.Length; i++)
            {
                float seg = 1f + i * 0.35f;
                // Right wing (-Z): +X lifts UP, -Y sweeps BACK
                wingR[i]?.Drive(-diveFlex * seg - flareCup * 0.5f - activeFlap * seg - stallBuffet * (0.5f + i * 0.4f), -(speedSweep + flareCup) * (0.55f + i * 0.25f), 0f, dt);
            }
            for (int i = 0; i < extraWingL.Length; i++)
                extraWingL[i]?.Drive(diveFlex * 0.8f + flareCup * 0.35f + activeFlap * 0.6f, speedSweep * 0.45f, 0f, dt);
            for (int i = 0; i < extraWingR.Length; i++)
                extraWingR[i]?.Drive(-diveFlex * 0.8f - flareCup * 0.35f - activeFlap * 0.6f, -speedSweep * 0.45f, 0f, dt);

            // Hanging brass lantern pendulum: trails backward (+X -> +degOffZ) with airspeed, swings forward on braking, damped roll against bank
            if (lantern != null)
            {
                float swingRoll = GameMath.Clamp(-bankRoll * 0.35f + (float)Math.Sin(elapsed * 2.1f) * 4.0f, -34f, 34f);
                float swingBack = GameMath.Clamp(smoothedSpeedXZ * 135f + smoothedFwdAccel * 18f + flarePitch * 0.7f, -28f, 38f);
                lantern.Drive(swingRoll, 0f, swingBack, dt);
            }
        }

        (float yawDeg, float pitchDeg) ComputeSmoothGaze()
        {
            if (entity.Api is not ICoreClientAPI capi) return (0f, 0f);
            var playerEnt = capi.World?.Player?.Entity;
            if (playerEnt == null) return (0f, 0f);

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

        float SampleTerrainSlopeDeg()
        {
            var ba = entity.World?.BlockAccessor;
            if (ba == null) return 0f;
            double yaw = entity.Pos.Yaw;
            double fx = Math.Sin(yaw) * profile.SampleHalfLength;
            double fz = Math.Cos(yaw) * profile.SampleHalfLength;

            int yFront = ba.GetTerrainMapheightAt(new BlockPos((int)Math.Floor(entity.Pos.X + fx), 0, (int)Math.Floor(entity.Pos.Z + fz)));
            int yBack = ba.GetTerrainMapheightAt(new BlockPos((int)Math.Floor(entity.Pos.X - fx), 0, (int)Math.Floor(entity.Pos.Z - fz)));
            float diff = yFront - yBack;
            if (Math.Abs(diff) > 2.2f) return 0f; // Ignore cliff edges so body doesn't flip vertically
            // Going uphill (+diff): front (-X) should pitch UP -> negative rotationZ
            float rad = (float)Math.Atan2(diff, profile.SampleHalfLength * 2f);
            return GameMath.Clamp(-rad * (180f / (float)Math.PI) * 0.85f, -24f, 24f);
        }

        static float WrapAngleRad(float rad)
        {
            while (rad > Math.PI) rad -= (float)(2.0 * Math.PI);
            while (rad < -Math.PI) rad += (float)(2.0 * Math.PI);
            return rad;
        }
    }
}
