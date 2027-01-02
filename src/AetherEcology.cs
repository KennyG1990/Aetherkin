using System;
using System.Text;
using Vintagestory.API.Common;
using Vintagestory.API.Common.Entities;
using Vintagestory.API.Datastructures;
using Vintagestory.API.MathTools;
using Vintagestory.API.Server;
using Vintagestory.GameContent;

namespace Aetherkin
{
    /// <summary>
    /// Logical creature ecology, diets, feeding, Resonance Prism bonding, Stage I -> Stage II live Ascension,
    /// non-lethal partner perks, rideable mount gating, and Society Sim behavioral directive execution for all Aetherkin.
    /// </summary>
    public sealed class EntityBehaviorAetherEcology : EntityBehavior
    {
        public const string AttrSatiety = "aetherSatiety";
        public const string AttrEnergy = "aetherEnergy";
        public const string AttrTrust = "aetherTrust";
        public const string AttrOwnerUid = "aetherOwnerUid";
        public const string AttrOwnerName = "aetherOwnerName";
        public const string AttrFollow = "aetherFollow";
        public const string AttrActivity = "aetherActivity";
        public const string AttrLastHarvestDay = "aetherLastHarvestDay";
        public const string AttrDirective = "aetherDirective";
        public const string AttrDirectiveX = "aetherDirectiveX";
        public const string AttrDirectiveY = "aetherDirectiveY";
        public const string AttrDirectiveZ = "aetherDirectiveZ";
        public const string AttrDirectiveUntil = "aetherDirectiveUntil";

        string[] dietKeywords = Array.Empty<string>();
        string dietDisplay = "Berries & Quartz";
        string ascendsTo;
        string ascendCatalyst = "aetherkin:resonanceprism-brass";
        string perkKind = "none";
        string circadian = "diurnal"; // diurnal | crepuscular | nocturnal | all
        int bondTrustNeeded = 60;
        bool isJuvenile;
        bool mountainCoiler;

        float tickAccum;
        float simSatiety = -1f;
        float simEnergy = -1f;
        float lastSyncedSat = -1f;
        float lastSyncedEng = -1f;
        string lastSyncedActivity;
        Vec3d peakAnchor;

        /// <summary>How it carries out what the simulation tells it, on land.</summary>
        public AetherErrand Errand { get; private set; }

        public string[] DietKeywords => dietKeywords;
        public string DietDisplay => dietDisplay;
        public float Satiety => entity.WatchedAttributes.GetFloat(AttrSatiety, 0.72f);
        public float Energy => entity.WatchedAttributes.GetFloat(AttrEnergy, 0.85f);
        public float Trust => entity.WatchedAttributes.GetFloat(AttrTrust, 0f);
        public string OwnerUid => entity.WatchedAttributes.GetString(AttrOwnerUid, "");
        public string OwnerName => entity.WatchedAttributes.GetString(AttrOwnerName, "");
        public bool IsBonded => !string.IsNullOrEmpty(OwnerUid);
        /// <summary>Its owner, as long as they are in the game. The engine also knows players who have left, until it is started again.</summary>
        public EntityPlayer Owner => IsBonded && entity.World.PlayerByUid(OwnerUid)?.Entity is { } them && them.State != EnumEntityState.Despawned ? them : null;
        public bool IsFollowing => entity.WatchedAttributes.GetBool(AttrFollow, true);
        public bool IsJuvenile => isJuvenile;
        public string AscendCatalyst => ascendCatalyst;
        public bool IsMountainCoiler => mountainCoiler;
        public string Activity => entity.WatchedAttributes.GetString(AttrActivity, "Exploring");

        public EntityBehaviorAetherEcology(Entity entity) : base(entity) { }

        public override string PropertyName() => "aetherecology";

        public override void Initialize(EntityProperties properties, JsonObject attributes)
        {
            base.Initialize(properties, attributes);
            if (attributes != null)
            {
                dietKeywords = attributes["dietKeywords"].AsArray(Array.Empty<string>());
                dietDisplay = attributes["dietDisplay"].AsString("Wild Forage");
                ascendsTo = attributes["ascendsTo"].AsString(null);
                ascendCatalyst = attributes["ascendCatalyst"].AsString("aetherkin:resonanceprism-brass");
                perkKind = attributes["perkKind"].AsString("none");
                circadian = attributes["circadian"].AsString("diurnal");
                bondTrustNeeded = attributes["bondTrustNeeded"].AsInt(60);
                isJuvenile = attributes["isJuvenile"].AsBool(false);
                mountainCoiler = attributes["mountainCoiler"].AsBool(false);
            }

            Errand = new AetherErrand(entity);
            if (entity.Api.Side == EnumAppSide.Server && properties.Habitat != EnumHabitat.Air && attributes?["family"].AsString(null) is { } family)
                Company = new AetherCompany(entity, family, attributes["keepsTogether"].AsBool(false), attributes["plays"].AsBool(false), isJuvenile);
            if (entity.Api.Side == EnumAppSide.Server)
            {
                if (properties.Habitat != EnumHabitat.Air && entity is EntityAgent agent && entity.GetBehavior<EntityBehaviorTaskAI>() is { } tasks)
                    tasks.TaskManager.AddTask(new AiTaskAetherStay(agent, new JsonObject(new Newtonsoft.Json.Linq.JObject()), null) { Errand = Errand });
                if (!entity.WatchedAttributes.HasAttribute(AttrSatiety))
                {
                    float initSat = 0.65f + (float)entity.World.Rand.NextDouble() * 0.25f;
                    float initEng = 0.75f + (float)entity.World.Rand.NextDouble() * 0.20f;
                    string initAct = mountainCoiler ? "Seeking mountain peak" : "Foraging";
                    entity.WatchedAttributes.SetFloat(AttrSatiety, initSat);
                    entity.WatchedAttributes.SetFloat(AttrEnergy, initEng);
                    entity.WatchedAttributes.SetFloat(AttrTrust, 0f);
                    entity.WatchedAttributes.SetString(AttrActivity, initAct);
                }
                simSatiety = Satiety;
                simEnergy = Energy;
                lastSyncedSat = simSatiety;
                lastSyncedEng = simEnergy;
                lastSyncedActivity = Activity;
                AetherBreeding.EnsureMorphAssigned(entity);
            }
        }

        const string AttrPostX = "aetherPostX", AttrPostZ = "aetherPostZ";
        const double Near = 10;
        bool wasRidden;

        void Follow(bool yes)
        {
            entity.WatchedAttributes.SetBool(AttrFollow, yes);
            entity.WatchedAttributes.SetString(AttrDirective, ""); // what it was about to do elsewhere is over
            Order.Breaks();
            Post();
        }

        /// <summary>
        /// Where a bonded companion belongs while its owner is not with it: where it was told to stay, where its rider left it or
        /// where it was last at its owner's side. It eats and rests close by. A wild one belongs nowhere.
        /// </summary>
        public Vec3d Home
        {
            get
            {
                if (!IsBonded || entity.Api.Side != EnumAppSide.Server) return null;
                if (!entity.Attributes.HasAttribute(AttrPostX)) Post();
                return new Vec3d(entity.Attributes.GetDouble(AttrPostX), 0, entity.Attributes.GetDouble(AttrPostZ));
            }
        }

        /// <summary>How far a companion is from the place where it belongs, in blocks. 0 for a wild one.</summary>
        public double FromHome => Home is { } home ? Math.Sqrt((entity.Pos.X - home.X) * (entity.Pos.X - home.X) + (entity.Pos.Z - home.Z) * (entity.Pos.Z - home.Z)) : 0;

        double nearest, stuck;
        bool returns;

        /// <summary>A companion on land that has strolled too far off walks back. Where it cannot get back, it stays where it is.</summary>
        void KeepNear(double elapsed)
        {
            double far = FromHome;
            if (far > 64) Post(); // somebody took it elsewhere
            if (!returns) { if (far <= Near + 2 || far > 64) return; returns = true; nearest = double.MaxValue; stuck = 0; }
            if (far < Near / 2) { returns = false; return; }
            if (far < nearest - 0.25) { nearest = far; stuck = 0; } else stuck += elapsed;
            if (stuck > 20) { returns = false; Post(); return; }
            SteerGroundToward(Home, speed: 0.035);
        }

        void Post()
        {
            entity.Attributes.SetDouble(AttrPostX, entity.Pos.X);
            entity.Attributes.SetDouble(AttrPostZ, entity.Pos.Z);
        }

        /// <summary>Accepts a logical behavioral directive from Society Sim / Kin &amp; Craft.</summary>
        /// <param name="number">The number of the order, when the simulation wants to hear how it went.</param>
        public void ApplySocietyDirective(string directive, double tx, double ty, double tz, double durationHours, long number = 0)
        {
            if (entity.Api.Side != EnumAppSide.Server) return;
            OnItsOwn = false;
            Order.Takes(number);
            Sets(directive, tx, ty, tz, durationHours);
        }

        /// <summary>Something it takes up by itself, because no simulation told it anything. What it last reported about an order stays as it is.</summary>
        public void Undertakes(string what, double tx, double ty, double tz, double durationHours)
        {
            if (entity.Api.Side != EnumAppSide.Server) return;
            OnItsOwn = true;
            Order.TimeIsUp();
            Sets(what, tx, ty, tz, durationHours);
        }

        void Sets(string directive, double tx, double ty, double tz, double durationHours)
        {
            double until = (entity.World.Calendar?.TotalHours ?? 0.0) + Math.Max(0.25, durationHours);
            entity.WatchedAttributes.SetString(AttrDirective, directive ?? "");
            entity.WatchedAttributes.SetDouble(AttrDirectiveX, tx);
            entity.WatchedAttributes.SetDouble(AttrDirectiveY, ty);
            entity.WatchedAttributes.SetDouble(AttrDirectiveZ, tz);
            entity.WatchedAttributes.SetDouble(AttrDirectiveUntil, until);
            bool flyerSeekingRest = directive == "roost" && entity.Properties?.Habitat == EnumHabitat.Air
                && entity.GetBehavior<EntityBehaviorAetherFlight>()?.LiesDown != true;
            SyncActivityIfChanged(flyerSeekingRest ? "Looking for a place to rest" : FormatDirectiveLabel(directive));
        }

        /// <summary>
        /// Immediately updates the displayed activity string whenever a flyer transitions between flying,
        /// descending to land, sheltering from wind, or taking off so looking at it never lags up to 2 seconds.
        /// </summary>
        internal void NotifyLandingState(bool sitsOut, bool flees, bool comes, bool lies)
        {
            if (entity.Api?.Side != EnumAppSide.Server || entity.Properties?.Habitat != EnumHabitat.Air) return;
            if (entity.GetBehavior<EntityBehaviorRideable>()?.AnyMounted() == true) return;
            if (sitsOut)
                SyncActivityIfChanged("Waiting for the wind to drop");
            else if (flees)
                SyncActivityIfChanged("Looking for shelter from the wind");
            else if (comes)
                SyncActivityIfChanged("Looking for a place to rest");
            else if (lies)
                SyncActivityIfChanged("Resting");
            else
                tickAccum = 2.0f; // refresh normal activity on the next server tick after takeoff
        }

        /// <summary>Whether what it carries out now was its own idea and not that of a simulation.</summary>
        public bool OnItsOwn { get; private set; }

        /// <summary>How the last order of the simulation went.</summary>
        public AetherOrder Order { get; } = new();

        /// <summary>
        /// Nobody told it where to rest, so it looks round on its way instead of waiting on the spot. Whether it decided itself is
        /// not saved: right after loading, a creature without the simulation counts as well.
        /// </summary>
        public bool RestsWhereItLikes => OnItsOwn || !AetherkinSystem.SimulationDecides(entity.Api);

        /// <summary>These are its hours of rest.</summary>
        public bool InItsRest { get; private set; }

        /// <summary>What it does with its own family, or nothing for those that have none yet.</summary>
        public AetherCompany Company { get; private set; }

        /// <summary>
        /// Where no simulation decides, it does so itself: it eats when it is hungry, goes to its family when it has strayed, lies
        /// down in its hours of rest, and plays when all is well. A flyer flies on until it comes past a place to lie down.
        /// </summary>
        void Decide(bool restHours, bool onLand)
        {
            if (AetherkinSystem.SimulationDecides(entity.Api)) return;
            string what = simSatiety < 0.25f ? "forage" : !IsBonded && Company?.Misses() == true ? "gather" : restHours ? "roost" : simSatiety < 0.5f ? "forage" : Company?.WantsToPlay() == true ? "play" : null;
            if (what == null) return;
            double ground = onLand ? entity.Pos.Y : entity.World.BlockAccessor.GetTerrainMapheightAt(entity.Pos.AsBlockPos) + 1;
            Undertakes(what, entity.Pos.X, ground, entity.Pos.Z, 1.0);
        }

        public bool TryGetActiveDirective(out string directive, out Vec3d target)
        {
            directive = entity.WatchedAttributes.GetString(AttrDirective, "");
            target = null;
            if (string.IsNullOrEmpty(directive)) return false;
            double until = entity.WatchedAttributes.GetDouble(AttrDirectiveUntil, 0.0);
            double now = entity.World.Calendar?.TotalHours ?? 0.0;
            if (now > until)
            {
                entity.WatchedAttributes.SetString(AttrDirective, "");
                return false;
            }
            target = new Vec3d(
                entity.WatchedAttributes.GetDouble(AttrDirectiveX, entity.Pos.X),
                entity.WatchedAttributes.GetDouble(AttrDirectiveY, entity.Pos.Y),
                entity.WatchedAttributes.GetDouble(AttrDirectiveZ, entity.Pos.Z)
            );
            if (Home is { } home)
            {
                double off = Math.Sqrt((target.X - home.X) * (target.X - home.X) + (target.Z - home.Z) * (target.Z - home.Z));
                if (off > Near) { target.X = home.X + (target.X - home.X) * Near / off; target.Z = home.Z + (target.Z - home.Z) * Near / off; }
            }
            return true;
        }

        public Vec3d GetOrFindMountainPeakAnchor()
        {
            // Refresh stale anchor if a dragon relocates far from its old summit!
            if (peakAnchor != null)
            {
                double pdx = entity.Pos.X - peakAnchor.X;
                double pdz = entity.Pos.Z - peakAnchor.Z;
                if (pdx * pdx + pdz * pdz > 160.0 * 160.0) peakAnchor = null;
            }
            if (peakAnchor != null) return peakAnchor;
            var ba = entity.World?.BlockAccessor;
            if (ba == null) return entity.Pos.XYZ;

            // Sample surrounding 64-block radius in 8-block steps to find the tallest local peak to coil around!
            int cx = (int)Math.Floor(entity.Pos.X);
            int cz = (int)Math.Floor(entity.Pos.Z);
            int bestX = cx, bestZ = cz;
            int bestY = ba.GetTerrainMapheightAt(new BlockPos(cx, 0, cz));
            for (int dx = -64; dx <= 64; dx += 8)
            {
                for (int dz = -64; dz <= 64; dz += 8)
                {
                    int h = ba.GetTerrainMapheightAt(new BlockPos(cx + dx, 0, cz + dz));
                    if (h > bestY)
                    {
                        bestY = h;
                        bestX = cx + dx;
                        bestZ = cz + dz;
                    }
                }
            }
            peakAnchor = new Vec3d(bestX + 0.5, bestY + 1.0, bestZ + 0.5);
            return peakAnchor;
        }

        /// <summary>Whether a flyer is where it was sent. It circles there, so nearly there is there.</summary>
        bool Arrived(string dir, Vec3d target)
        {
            if (dir == "roost") return entity.GetBehavior<EntityBehaviorAetherFlight>()?.LiesDown == true;
            // The rings it flies round a place, and ten blocks more
            double ring = dir == "patrol_perimeter" ? 34 : dir == "coil_peak" ? 10 + Math.Max(18, 12 + 3.4 * entity.WatchedAttributes.GetFloat("aetherScale", 1f)) : 24;
            double dx = entity.Pos.X - target.X, dz = entity.Pos.Z - target.Z; bool near = dx * dx + dz * dz < ring * ring;
            return near != (dir == "avoid_village");
        }

        void SyncActivityIfChanged(string next)
        {
            if (string.Equals(next, lastSyncedActivity, StringComparison.Ordinal)) return;
            lastSyncedActivity = next;
            entity.WatchedAttributes.SetString(AttrActivity, next);
        }

        public override void OnGameTick(float dt)
        {
            base.OnGameTick(dt);
            if (!entity.Alive || entity.Api.Side != EnumAppSide.Server || AetherkinSystem.Rests(entity.Api)) return;

            Company?.Step(dt);
            tickAccum += dt;
            if (tickAccum < 2.0f) return;
            float elapsed = tickAccum;
            tickAccum = 0f;

            if (simSatiety < 0f || Math.Abs(Satiety - lastSyncedSat) > 0.001f) { simSatiety = Satiety; lastSyncedSat = simSatiety; }
            if (simEnergy < 0f || Math.Abs(Energy - lastSyncedEng) > 0.001f) { simEnergy = Energy; lastSyncedEng = simEnergy; }

            // 1. Update realistic physiological metabolism (throttled WatchedAttributes sync: only mark dirty on >= 2% delta!)
            simSatiety = GameMath.Clamp(simSatiety - elapsed * 0.00045f, 0f, 1f);
            float hour = ((entity.World.Calendar?.HourOfDay ?? 12f) + (entity.EntityId % 15 - 7) / 10f + 24f) % 24f; // not all at the same minute
            bool restHours = InItsRest = circadian switch
            {
                "diurnal" => hour < 5.5f || hour > 21.0f,
                "nocturnal" => hour > 7.5f && hour < 18.0f,
                "crepuscular" => hour > 10.5f && hour < 15.5f,
                _ => false
            };
            simEnergy = GameMath.Clamp(simEnergy + (restHours ? 0.004f : -0.0008f) * elapsed, 0.1f, 1f);

            // 2. Wild natural grazing when hungry in preferred habitat so wild creatures self-sustain & grow
            if (simSatiety < 0.25f && entity.World.Rand.NextDouble() < 0.08)
            {
                simSatiety = Math.Min(1f, simSatiety + 0.35f);
                entity.GetBehavior<EntityBehaviorAetherGrowth>()?.NotifyFed(0.35f);
            }

            if (Math.Abs(simSatiety - lastSyncedSat) >= 0.02f)
            {
                lastSyncedSat = simSatiety;
                entity.WatchedAttributes.SetFloat(AttrSatiety, simSatiety);
            }
            if (Math.Abs(simEnergy - lastSyncedEng) >= 0.02f)
            {
                lastSyncedEng = simEnergy;
                entity.WatchedAttributes.SetFloat(AttrEnergy, simEnergy);
            }

            // 3. What it does now: its owner comes first, then the simulation of Kin & Craft, then its own needs
            var owner = IsFollowing ? Owner : null;
            bool onLand = entity.Properties.Habitat != EnumHabitat.Air;
            if (owner != null && (owner.Pos.Dimension != entity.Pos.Dimension || entity.Pos.DistanceTo(owner.Pos) >= (onLand ? 48.0 : 64.0))) owner = null;
            bool ridden = entity.GetBehavior<EntityBehaviorRideable>()?.AnyMounted() == true;
            if (owner != null || ridden) { Post(); Order.Breaks(); }
            if (wasRidden && !ridden) entity.WatchedAttributes.SetString(AttrDirective, ""); // that order was for the place where it was mounted
            wasRidden = ridden;
            if (owner == null && !ridden && !TryGetActiveDirective(out _, out _)) Decide(restHours, onLand);
            bool ordered = TryGetActiveDirective(out string dir, out Vec3d dirTarget) && owner == null && !ridden;
            bool social = ordered && Company != null && dir is "gather" or "play";
            if (!ordered) Order.TimeIsUp();
            if (!ordered || social) Errand.Nothing(atOnce: social || owner != null || ridden);
            if (!social) Company?.Ends();
            if (owner != null || ridden) returns = false; else if (!ordered && onLand && Errand.Clip == null) KeepNear(elapsed);
            if (ridden)
            {
                SyncActivityIfChanged("Carrying a rider");
            }
            else if (!onLand && entity.GetBehavior<EntityBehaviorAetherFlight>()?.SitsOutTheWind == true)
            {
                SyncActivityIfChanged("Waiting for the wind to drop");
            }
            else if (!onLand && entity.GetBehavior<EntityBehaviorAetherFlight>()?.FleesTheWind == true)
            {
                SyncActivityIfChanged("Looking for shelter from the wind");
            }
            else if (owner != null && onLand)
            {
                double dist = entity.Pos.DistanceTo(owner.Pos);
                if (dist > 4.2)
                {
                    SteerGroundToward(owner.Pos.XYZ, speed: dist > 12.0 ? 0.062 : 0.042);
                    SyncActivityIfChanged($"Following {OwnerName}");
                }
                else SyncActivityIfChanged(simSatiety < 0.35f ? "Hungry · Seeking food" : "At ease beside bond");
            }
            else if (social)
            {
                SyncActivityIfChanged(FormatDirectiveLabel(dir));
                Order.Carries(true);
                if (dir == "play" ? Company.PlaysOn() : Company.Joins(elapsed)) { Order.Finishes(); entity.WatchedAttributes.SetString(AttrDirective, ""); }
            }
            else if (ordered)
            {
                if (onLand && Errand.Strolls) KeepNear(elapsed);
                bool done = onLand && Errand.Tick(dir, dirTarget, entity.WatchedAttributes.GetDouble(AttrDirectiveUntil), elapsed, dietKeywords, Home, Near, ref simSatiety);
                var flightBeh = onLand ? null : entity.GetBehavior<EntityBehaviorAetherFlight>();
                bool looks = dir == "roost" && !onLand && flightBeh?.LiesDown != true && (RestsWhereItLikes || flightBeh?.ComesDown == true);
                SyncActivityIfChanged(Errand.Clip == "eat" ? "Eating" : looks ? "Looking for a place to rest" : FormatDirectiveLabel(dir));
                Order.Carries(onLand ? Errand.Arrived : Arrived(dir, dirTarget));
                if (done) { Order.Finishes(); entity.WatchedAttributes.SetString(AttrDirective, ""); }
                if (dir == "roost" && !looks) simEnergy = Math.Min(1f, simEnergy + elapsed * 0.018f);
                if (dir == "visit_village_hearth" && Errand.Clip == "sit") simEnergy = Math.Min(1f, simEnergy + elapsed * 0.008f);
                if (dir == "forage" && !onLand && simSatiety < 1f && Math.Abs(entity.Pos.X - dirTarget.X) < 24.0 && Math.Abs(entity.Pos.Z - dirTarget.Z) < 24.0)
                {
                    // A flyer picks its food out of the air and off the tops of plants while it circles there
                    float gain = Math.Min(1f - simSatiety, elapsed * 0.022f);
                    simSatiety += gain;
                    entity.GetBehavior<EntityBehaviorAetherGrowth>()?.NotifyFed(gain);
                }
                if (dir == "forage" && !onLand && simSatiety >= 0.995f) Order.Finishes();

                if (Math.Abs(simSatiety - lastSyncedSat) >= 0.02f)
                {
                    lastSyncedSat = simSatiety;
                    entity.WatchedAttributes.SetFloat(AttrSatiety, simSatiety);
                }
                if (Math.Abs(simEnergy - lastSyncedEng) >= 0.02f)
                {
                    lastSyncedEng = simEnergy;
                    entity.WatchedAttributes.SetFloat(AttrEnergy, simEnergy);
                }
            }
            else if (mountainCoiler && !IsBonded)
            {
                SyncActivityIfChanged("Coiling around mountain summit");
            }
            else if (simSatiety < 0.35f)
            {
                SyncActivityIfChanged($"Foraging ({dietDisplay})");
            }
            else if (restHours && onLand) // a flyer that rests lies on the ground, and says so above
            {
                SyncActivityIfChanged("Resting");
            }
            else
            {
                SyncActivityIfChanged(entity.Properties.Habitat == EnumHabitat.Air ? "Riding thermals" : "Roaming territory");
            }
        }

        void SteerGroundToward(Vec3d target, double speed)
        {
            if (target == null || entity.Properties.Habitat == EnumHabitat.Air) return;
            var loco = entity.GetBehavior<EntityBehaviorAetherLocomotion>();
            if (loco != null)
            {
                // Convert legacy per-tick motion target (~0.035..0.062) to blocks/sec and let Newtonian locomotion
                // integrate real turn inertia, acceleration ramps, traction, and smooth PlantStop arrival!
                loco.SetAutonomousTarget(target, speed * 60.0, holdSeconds: 2.6);
                return;
            }
            double dx = target.X - entity.Pos.X;
            double dz = target.Z - entity.Pos.Z;
            double horiz = Math.Sqrt(dx * dx + dz * dz);
            if (horiz < 2.2) return;
            entity.Pos.Yaw = (float)Math.Atan2(dx, dz);
            entity.Pos.Motion.X = (dx / horiz) * speed;
            entity.Pos.Motion.Z = (dz / horiz) * speed;
            if (entity.CollidedHorizontally && entity.OnGround)
            {
                entity.Pos.Motion.Y = 0.24;
            }
        }

        public override void OnInteract(EntityAgent byEntity, ItemSlot slot, Vec3d hitPosition, EnumInteractMode mode, ref EnumHandling handled)
        {
            if (mode != EnumInteractMode.Interact || !entity.Alive || AetherkinSystem.Rests(entity.Api)) return;
            var iPlayer = (byEntity as EntityPlayer)?.Player;
            if (iPlayer == null) return;

            var stack = slot?.Itemstack;
            string itemCode = stack?.Collectible?.Code?.ToString() ?? "";
            bool isRideable = entity.GetBehavior<EntityBehaviorRideable>() != null;
            var cfg = AetherkinConfig.Current;

            // Mirror mount/interaction gating on client BEFORE EntityBehaviorSeatable runs to avoid local client mount desync!
            if (entity.Api.Side != EnumAppSide.Server)
            {
                if (itemCode.StartsWith("aetherkin:resonanceprism-", StringComparison.Ordinal) ||
                    (isJuvenile && !string.IsNullOrEmpty(ascendsTo) && stack != null && itemCode == ascendCatalyst) ||
                    (stack != null && MatchesDiet(stack)) ||
                    (isRideable && IsBonded && OwnerUid == iPlayer.PlayerUID && stack == null && byEntity.Controls.Sneak))
                {
                    handled = EnumHandling.PreventDefault;
                    return;
                }
                if (isRideable)
                {
                    if (byEntity.MountedOn?.Entity == entity) return;
                    if (itemCode is "fangforge:snare-rope" or "fangforge:bait-sedative") return;
                    if (!cfg.CanRideSpecies(entity.Code?.Path, out _) || !cfg.IsWithinMountDistance(byEntity, entity, out _))
                    {
                        handled = EnumHandling.PreventDefault;
                        return;
                    }
                    if (cfg.RequireBondToRide && !IsBonded)
                    {
                        handled = EnumHandling.PreventDefault;
                        return;
                    }
                    if (IsBonded && OwnerUid != iPlayer.PlayerUID)
                    {
                        handled = EnumHandling.PreventDefault;
                        return;
                    }
                }
                return;
            }

            var player = iPlayer as IServerPlayer;
            if (player == null) return;

            // 1. Resonance Prism Bonding FIRST when unbonded (prevents Brass Prism soft-lock on juveniles!)
            if (!IsBonded && itemCode.StartsWith("aetherkin:resonanceprism-", StringComparison.Ordinal))
            {
                HandlePrismInteract(player, itemCode);
                handled = EnumHandling.PreventDefault;
                return;
            }

            // 2. Live Stage I -> Stage II Ascension (requires Bond + Owner + exact species Ascension catalyst, consumed cleanly!)
            if (isJuvenile && !string.IsNullOrEmpty(ascendsTo) && stack != null &&
                (itemCode == ascendCatalyst || itemCode == "aetherkin:resonanceprism-brass"))
            {
                if (!IsBonded)
                {
                    player.SendMessage(0, $"[Aetherkin] Bond with this {entity.GetName()} using a Resonance Prism before Ascension.", EnumChatType.Notification);
                    handled = EnumHandling.PreventDefault;
                    return;
                }
                if (OwnerUid != player.PlayerUID)
                {
                    player.SendMessage(0, $"[Aetherkin] Only {OwnerName} can guide this bonded {entity.GetName()} through Ascension.", EnumChatType.Notification);
                    handled = EnumHandling.PreventDefault;
                    return;
                }
                if (itemCode != ascendCatalyst)
                {
                    player.SendMessage(0, $"[Aetherkin] {entity.GetName()} is bonded! Offer its Ascension catalyst ({FormatCatalystName(ascendCatalyst)}) to trigger Ascension.", EnumChatType.Notification);
                    handled = EnumHandling.PreventDefault;
                    return;
                }
                if (TryAscend(player, slot))
                {
                    handled = EnumHandling.PreventDefault;
                    return;
                }
            }

            // 3. Resonance Prism Status Hum on already-bonded companions
            if (IsBonded && itemCode.StartsWith("aetherkin:resonanceprism-", StringComparison.Ordinal))
            {
                HandlePrismInteract(player, itemCode);
                handled = EnumHandling.PreventDefault;
                return;
            }

            // 4. Diet-Aware Hand-Feeding (builds Trust, restores Satiety, accelerates dynamic Growth!)
            if (stack != null && MatchesDiet(stack))
            {
                HandleFeed(player, slot);
                handled = EnumHandling.PreventDefault;
                return;
            }

            // 5. Wild & Foreign Rideable Mount Gate + Config Riding Toggles + Strict Mount Reach Distance:
            if (isRideable)
            {
                // Never block interactions/dismount when already seated on this mount
                if (byEntity.MountedOn?.Entity == entity) return;

                // Allow Fang & Forge capture gear to pass through untouched on weakened wild beasts
                if (!IsBonded && itemCode is "fangforge:snare-rope" or "fangforge:bait-sedative") return;

                if (stack == null && IsBonded && OwnerUid == player.PlayerUID && byEntity.Controls.Sneak)
                {
                    if (Satiety < GiftSatiety || !TryGrantEthicalPerk(player, byEntity)) // a hungry one has no gift, but it still listens
                    {
                        bool nextFollow = !IsFollowing;
                        Follow(nextFollow);
                        player.SendMessage(0, $"[Aetherkin] {entity.GetName()} is now {(nextFollow ? "following you" : "staying here")}.", EnumChatType.Notification);
                    }
                    handled = EnumHandling.PreventDefault;
                    return;
                }

                if (!cfg.CanRideSpecies(entity.Code?.Path, out string disabledReason))
                {
                    player.SendMessage(0, $"[Aetherkin] {disabledReason}", EnumChatType.Notification);
                    handled = EnumHandling.PreventDefault;
                    return;
                }

                if (!cfg.IsWithinMountDistance(byEntity, entity, out double surfaceDist))
                {
                    player.SendMessage(0, $"[Aetherkin] Move closer to mount {entity.GetName()} ({surfaceDist:0.0} blocks away; max reach {cfg.MaxMountDistanceBlocks:0.0}).", EnumChatType.Notification);
                    handled = EnumHandling.PreventDefault;
                    return;
                }

                if (cfg.RequireBondToRide && !IsBonded)
                {
                    player.SendMessage(0, $"[Aetherkin] {entity.GetName()} is wild — feed it ({dietDisplay}) to build Trust ({(int)Trust}/{bondTrustNeeded}), then attune a Resonance Prism before riding!", EnumChatType.Notification);
                    handled = EnumHandling.PreventDefault;
                    return;
                }
                if (IsBonded && OwnerUid != player.PlayerUID)
                {
                    player.SendMessage(0, $"[Aetherkin] {entity.GetName()} is bonded to {OwnerName} and refuses other riders.", EnumChatType.Notification);
                    handled = EnumHandling.PreventDefault;
                    return;
                }

                // Plain right-click within reach falls through cleanly to EntityBehaviorAetherRide!
                return;
            }

            // 6. Empty-Hand Interaction on Non-Rideable Bonded Companions:
            //    Sneak toggles Follow/Stay; plain Right-click harvests daily ethical shed!
            if (stack == null && IsBonded && OwnerUid == player.PlayerUID)
            {
                if (byEntity.Controls.Sneak)
                {
                    bool nextFollow = !IsFollowing;
                    Follow(nextFollow);
                    player.SendMessage(0, $"[Aetherkin] {entity.GetName()} is now {(nextFollow ? "following you" : "staying here")}.", EnumChatType.Notification);
                    handled = EnumHandling.PreventDefault;
                    return;
                }
                if (TryGrantEthicalPerk(player, byEntity))
                {
                    handled = EnumHandling.PreventDefault;
                    return;
                }
            }
        }

        /// <summary>Whether it eats this.</summary>
        public bool Eats(ItemStack stack) => stack != null && MatchesDiet(stack);

        bool MatchesDiet(ItemStack stack)
        {
            if (stack?.Collectible == null) return false;
            string full = stack.Collectible.Code?.ToString()?.ToLowerInvariant() ?? "";
            if (full.StartsWith("aetherkin:botanical-", StringComparison.Ordinal)) return true;
            string code = stack.Collectible.Code?.Path?.ToLowerInvariant() ?? "";
            var nut = stack.Collectible.NutritionProps;
            for (int i = 0; i < dietKeywords.Length; i++)
            {
                string kw = dietKeywords[i];
                if (code.Contains(kw, StringComparison.Ordinal)) return true;
                if (nut != null)
                {
                    if (kw == "meat" && nut.FoodCategory == EnumFoodCategory.Protein) return true;
                    if (kw == "fruit" && nut.FoodCategory == EnumFoodCategory.Fruit) return true;
                    if (kw == "berry" && code.Contains("currant", StringComparison.Ordinal)) return true;
                    if (kw == "vegetable" && nut.FoodCategory == EnumFoodCategory.Vegetable) return true;
                    if (kw == "grain" && nut.FoodCategory == EnumFoodCategory.Grain) return true;
                }
            }
            return false;
        }

        void HandleFeed(IServerPlayer player, ItemSlot slot)
        {
            bool isSymbioticFlora = slot?.Itemstack?.Collectible?.Code?.ToString()
                ?.StartsWith("aetherkin:botanical-", StringComparison.OrdinalIgnoreCase) == true;
            slot.TakeOut(1);
            slot.MarkDirty();

            float newSat = Math.Min(1.0f, Satiety + (isSymbioticFlora ? 0.50f : 0.38f));
            float trustGain = (isSymbioticFlora ? 32f : 22f) * AetherkinConfig.Current.TrustGainMultiplier;
            float newTrust = Math.Min(100f, Trust + trustGain);
            simSatiety = newSat;
            lastSyncedSat = newSat;
            entity.WatchedAttributes.SetFloat(AttrSatiety, newSat);
            entity.WatchedAttributes.SetFloat(AttrTrust, newTrust);
            entity.GetBehavior<EntityBehaviorAetherGrowth>()?.NotifyFed(isSymbioticFlora ? 1.35f : 1.0f);

            SpawnBurst(ColorUtil.ToRgba(220, 128, 250, 232), isSymbioticFlora ? 20 : 14);
            entity.World.PlaySoundAt(new AssetLocation("game:sounds/player/eat"), entity, null, true, 12f);
            AetherVocalizer.EmitCall(entity, AetherVocalMood.Happy, allowFamilyResponse: true, minCooldownSec: 3.0);

            string floraNote = isSymbioticFlora ? " (Symbiotic Flora resonance +32 Trust!)" : "";
            string bondHint = IsBonded
                ? $"Satiety {(int)(newSat * 100)}% — growing stronger!{floraNote}"
                : newTrust >= bondTrustNeeded
                    ? $"Trust {(int)newTrust}/100 — ready to bond with a Resonance Prism!{floraNote}"
                    : $"Trust {(int)newTrust}/{bondTrustNeeded} (favorite diet: {dietDisplay}).{floraNote}";
            player.SendMessage(0, $"[Aetherkin] Fed {entity.GetName()}. {bondHint}", EnumChatType.Notification);

            if (IsBonded && !isJuvenile && newSat >= 0.78f)
            {
                AetherBreeding.TryCourtshipAndLayEgg(entity, player, out _);
            }
        }

        void HandlePrismInteract(IServerPlayer player, string prismCode)
        {
            bool isBrass = prismCode.EndsWith("-brass", StringComparison.Ordinal);
            if (!isJuvenile && !isBrass && bondTrustNeeded >= 80)
            {
                player.SendMessage(0, $"[Aetherkin] {entity.GetName()} needs a Brass Resonance Prism to hold its full adult resonance.", EnumChatType.Notification);
                return;
            }
            if (IsBonded && OwnerUid == player.PlayerUID)
            {
                player.SendMessage(0, $"[Aetherkin] Your prism hums warmly in tune with {entity.GetName()} ({Activity}).", EnumChatType.Notification);
                SpawnBurst(ColorUtil.ToRgba(220, 96, 244, 255), 12);
                return;
            }
            if (IsBonded) // it stays with whom it chose, however much it trusts others
            {
                player.SendMessage(0, $"[Aetherkin] {entity.GetName()} is bonded to {OwnerName}.", EnumChatType.Notification);
                return;
            }
            if (Trust < bondTrustNeeded)
            {
                player.SendMessage(0, $"[Aetherkin] {entity.GetName()} isn't ready to bond yet (Trust {(int)Trust}/{bondTrustNeeded}). Offer: {dietDisplay}.", EnumChatType.Notification);
                return;
            }

            entity.WatchedAttributes.SetString(AttrOwnerUid, player.PlayerUID);
            entity.WatchedAttributes.SetString(AttrOwnerName, player.PlayerName);
            entity.WatchedAttributes.SetBool(AttrFollow, true);
            entity.WatchedAttributes.SetInt("generation", Math.Max(2, entity.WatchedAttributes.GetInt("generation", 0)));
            entity.Attributes.SetBool("tamed", true);

            SpawnBurst(ColorUtil.ToRgba(240, 86, 252, 248), 28);
            entity.World.PlaySoundAt(new AssetLocation("aetherkin:sounds/effect/prism-bond"), entity, null, true, 20f);
            AetherVocalizer.EmitCall(entity, AetherVocalMood.Happy, allowFamilyResponse: true, minCooldownSec: 2.0);

            string tip = entity.GetBehavior<EntityBehaviorRideable>() != null
                ? "Right-click it with an empty hand to get on. " + (entity.Properties.Habitat == EnumHabitat.Air ? "It flies where you look, and Space climbs." : "W A S D steers, and Sprint runs.") + " Shift gets you off. Sneak and right-click for its daily gift, or to tell it to follow or stay."
                : "Right-click it with an empty hand for its daily gift. Sneak and right-click to tell it to follow or stay.";
            player.SendMessage(0, $"[Aetherkin] Resonance Bond formed with {entity.GetName()}! {tip}", EnumChatType.Notification);
        }

        bool TryAscend(IServerPlayer player, ItemSlot slot)
        {
            var adultType = entity.World.GetEntityType(new AssetLocation(ascendsTo));
            if (adultType == null) return false;

            var adult = entity.World.ClassRegistry.CreateEntity(adultType);
            adult.Pos.SetFrom(entity.Pos);
            adult.WatchedAttributes.SetString(AttrOwnerUid, OwnerUid);
            adult.WatchedAttributes.SetString(AttrOwnerName, OwnerName);
            adult.WatchedAttributes.SetFloat(AttrTrust, 100f);
            adult.WatchedAttributes.SetFloat(AttrSatiety, 1.0f);
            adult.WatchedAttributes.SetInt("generation", Math.Max(2, entity.WatchedAttributes.GetInt("generation", 0)));
            string morph = entity.WatchedAttributes.GetString(AetherBreeding.AttrMorph, "standard");
            adult.WatchedAttributes.SetString(AetherBreeding.AttrMorph, morph);
            adult.Attributes.SetBool("tamed", true);

            // Always consume 1 Ascension catalyst cleanly!
            slot.TakeOut(1);
            slot.MarkDirty();

            SpawnBurst(ColorUtil.ToRgba(255, 164, 255, 246), 42);
            entity.World.PlaySoundAt(new AssetLocation("aetherkin:sounds/effect/prism-bond"), entity, null, true, 24f);
            entity.Die(EnumDespawnReason.Removed, null);
            entity.World.SpawnEntity(adult);
            AetherVocalizer.EmitCall(adult, AetherVocalMood.Happy, allowFamilyResponse: true, minCooldownSec: 2.0);
            player.SendMessage(0, $"[Aetherkin] Ascension complete! Your companion has matured into {adult.GetName()}!", EnumChatType.Notification);
            return true;
        }

        const float GiftSatiety = 0.40f; // below this it keeps its gift to itself

        bool TryGrantEthicalPerk(IServerPlayer player, EntityAgent byEntity)
        {
            if (perkKind == "none" || !AetherkinConfig.Current.EnableEthicalPerks) return false;
            double nowDay = entity.World.Calendar?.TotalDays ?? 0.0;
            double lastDay = entity.WatchedAttributes.GetDouble(AttrLastHarvestDay, -99.0);
            if (nowDay - lastDay < 0.85) return false;
            if (Satiety < GiftSatiety)
            {
                player.SendMessage(0, $"[Aetherkin] {entity.GetName()} is too hungry ({dietDisplay}) to share a gift right now.", EnumChatType.Notification);
                return true;
            }

            bool granted = false;
            string giftText = null;
            switch (perkKind)
            {
                case "rift_calm":
                {
                    double stab = byEntity.WatchedAttributes.GetDouble("temporalStability", 1.0);
                    byEntity.WatchedAttributes.SetDouble("temporalStability", Math.Min(1.0, stab + 0.12));
                    GiveItem(player, "aetherkin:fox-phasetuft", 1);
                    giftText = "calmed the temporal air (+12% stability) and shed a Phase-Tuft Fur";
                    granted = true;
                    break;
                }
                case "garden_mushrooms":
                    granted = GiveItem(player, "aetherkin:moss-sporecap", 2) || GiveItem(player, "game:mushroom-bolete-normal", 2);
                    giftText = "shared 2 luminous Spore-Cap Clusters from its living carapace";
                    break;
                case "forge_warmth":
                    granted = GiveItem(player, "aetherkin:kiln-embercoal", 2) || GiveItem(player, "game:charcoal", 2);
                    giftText = "warmed your hands and shed 2 glowing Ember-Core Coals";
                    break;
                case "luminous_silk":
                    granted = GiveItem(player, "aetherkin:moth-silk", 2) || GiveItem(player, "game:flaxfibers", 2);
                    giftText = "shed 2 bundles of Luminous Moth-Silk";
                    break;
                case "quartz_shed":
                {
                    string sp = entity.Code?.Path ?? "";
                    string mat = sp == "sovereignwyrm"
                        ? "aetherkin:lung-jadescale"
                        : sp is "quartzback" or "geodekit"
                            ? "aetherkin:qback-plate"
                            : "aetherkin:prism-shard";
                    granted = GiveItem(player, mat, 2) || GiveItem(player, "game:clearquartz", 1);
                    giftText = sp == "sovereignwyrm"
                        ? "shed 2 resonant Royal Jade Scales"
                        : sp is "quartzback" or "geodekit"
                            ? "shed 2 crystalline Quartzback Shingle-Plates"
                            : "shed 2 luminous Amethyst Prism Shards";
                    break;
                }
                case "wind_gift":
                {
                    string sp = entity.Code?.Path ?? "";
                    string mat = sp is "tidehound" or "kelppup"
                        ? "aetherkin:tide-coralfrill"
                        : sp is "galewingmanta" or "driftray"
                            ? "aetherkin:manta-spur"
                            : sp is "glacierstrigid" or "rimeowlet"
                                ? "aetherkin:strigid-plume"
                                : "aetherkin:lung-jadescale";
                    granted = GiveItem(player, mat, 2) || GiveItem(player, "game:feather", 2);
                    giftText = "shared 2 resonant molted materials with you";
                    break;
                }
                case "frost_shed":
                    granted = GiveItem(player, "aetherkin:boreal-frostscale", 2) || GiveItem(player, "game:clearquartz", 1);
                    giftText = "shed 2 crystalline Boreal Frost-Scales";
                    break;
                case "sun_shed":
                    granted = GiveItem(player, "aetherkin:sirocco-sunscale", 2) || GiveItem(player, "game:clearquartz", 1);
                    giftText = "shed 2 warm gilded Sirocco Sun-Scales";
                    break;
                case "brine_shed":
                    granted = GiveItem(player, "aetherkin:tempest-seascale", 2) || GiveItem(player, "game:salt", 2);
                    giftText = "shed 2 iridescent Tempest Sea-Scales";
                    break;
                case "mire_shed":
                    granted = GiveItem(player, "aetherkin:bog-lanternsac", 2) || GiveItem(player, "game:mushroom-bolete-normal", 2);
                    giftText = "shared 2 luminous Marsh-Lantern Sacs";
                    break;
                case "pyro_shed":
                    granted = GiveItem(player, "aetherkin:pyro-basaltscale", 2) || GiveItem(player, "game:charcoal", 2);
                    giftText = "shed 2 heat-tempered Pyroclast Basalt-Scales";
                    break;
                case "canopy_shed":
                    granted = GiveItem(player, "aetherkin:canopy-barkscale", 2) || GiveItem(player, "game:resin", 1);
                    giftText = "shed 2 resin-sealed Redwood Bark-Scales";
                    break;
            }

            if (granted)
            {
                entity.WatchedAttributes.SetDouble(AttrLastHarvestDay, nowDay);
                SpawnBurst(ColorUtil.ToRgba(235, 248, 232, 134), 18);
                AetherVocalizer.EmitCall(entity, AetherVocalMood.Happy, allowFamilyResponse: true, minCooldownSec: 3.0);
                player.SendMessage(0, $"[Aetherkin] {entity.GetName()} {giftText}.", EnumChatType.Notification);
                return true;
            }
            return false;
        }

        bool GiveItem(IServerPlayer player, string code, int qty)
        {
            var obj = (CollectibleObject)entity.World.GetItem(new AssetLocation(code)) ?? entity.World.GetBlock(new AssetLocation(code));
            if (obj == null) return false;
            var stack = new ItemStack(obj, qty);
            if (!player.InventoryManager.TryGiveItemstack(stack, true))
            {
                entity.World.SpawnItemEntity(stack, entity.Pos.XYZ.Add(0, 0.6, 0));
            }
            return true;
        }

        void SpawnBurst(int rgba, int count)
        {
            var p = new SimpleParticleProperties(
                count, count + 4, rgba,
                entity.Pos.XYZ.Add(-0.5, 0.3, -0.5),
                entity.Pos.XYZ.Add(0.5, 1.1, 0.5),
                new Vec3f(-0.4f, 0.3f, -0.4f),
                new Vec3f(0.4f, 1.1f, 0.4f),
                0.95f, -0.05f, 0.18f, 0.36f, EnumParticleModel.Quad
            );
            p.VertexFlags = 225;
            p.SelfPropelled = true;
            entity.World.SpawnParticles(p);
        }

        static string FormatCatalystName(string code) => code switch
        {
            "aetherkin:temporalcollar" => "Temporal Collar",
            "aetherkin:skyharness" => "Sky Harness",
            "aetherkin:resonanceprism-brass" => "Brass Resonance Prism",
            _ => code
        };

        static string FormatDirectiveLabel(string dir) => dir switch
        {
            "coil_peak" => "Circling a mountain top",
            "visit_village_hearth" => "Visiting the village",
            "forage" => "Looking for food",
            "patrol_perimeter" => "Circling its territory",
            "avoid_village" => "Keeping clear of the village",
            "roost" => "Resting",
            "gather" => "Keeping to its family",
            "play" => "Playing",
            "roam" => "Roaming territory",
            _ => string.IsNullOrEmpty(dir) ? "Exploring" : dir
        };

        public override void GetInfoText(StringBuilder infotext)
        {
            base.GetInfoText(infotext);
            string morph = entity.WatchedAttributes.GetString(AetherBreeding.AttrMorph, "standard");
            if (!string.IsNullOrEmpty(morph) && !string.Equals(morph, "standard", StringComparison.OrdinalIgnoreCase))
            {
                infotext.AppendLine($"Coat Morph: {AetherBreeding.FormatMorphLabel(morph)}");
            }
            infotext.AppendLine($"Diet: {dietDisplay} · Satiety {(int)(Satiety * 100)}%");
            if (IsBonded)
            {
                string mode = entity.Properties.Habitat == EnumHabitat.Air ? "Bonded Mount" : (IsFollowing ? "Following" : "Staying");
                infotext.AppendLine($"Bonded to {OwnerName} ({mode}) · {Activity}");
            }
            else
            {
                infotext.AppendLine($"Wild · Trust {(int)Trust}/{bondTrustNeeded} · {Activity}");
            }
        }
    }
}
