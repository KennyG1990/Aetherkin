using System;
using Vintagestory.API.Common;
using Vintagestory.API.Common.Entities;
using Vintagestory.API.MathTools;

namespace Aetherkin
{
    /// <summary>
    /// Where a flyer goes that nobody rides: from place to place within its range, now and then it stops for a while in the air,
    /// and it comes to a player who holds out its food. It only chooses. How fast it gets there is up to the forces of flight.
    /// </summary>
    public sealed class AetherRange
    {
        const string HomeX = "aetherHomeX", HomeZ = "aetherHomeZ"; // saved with the world, on the server only
        const double Range = 56;     // blocks round the place where it lives
        const double Close = 24;     // blocks round the place where a companion was left
        const double Sees = 24;      // how far it sees food in somebody's hand

        readonly Entity entity;
        double homeX, homeZ, placeX, placeZ, looks, stops, travels;
        double range = Range;
        bool settled;
        EntityPlayer host;

        public AetherRange(Entity entity) => this.entity = entity;

        /// <summary>How far above its usual height it flies to the next place.</summary>
        public double Rise { get; private set; }

        /// <summary>It stays where it is for a while.</summary>
        public bool Stops => stops > 0;

        /// <summary>It lives where it is now: it was ridden here, or carried off.</summary>
        public void Settle() { settled = false; entity.Attributes.RemoveAttribute(HomeX); }

        /// <summary>The heading to the next place in its range.</summary>
        /// <param name="keeps">Where a companion belongs while its owner is away. It keeps closer to that place than a wild one to its own.</param>
        public double Heading(double dt, double speed, Vec3d keeps = null)
        {
            double x = entity.Pos.X, z = entity.Pos.Z;
            if (keeps != null)
            {
                bool other = !settled || Far(homeX - keeps.X, homeZ - keeps.Z) > 1;
                homeX = keeps.X; homeZ = keeps.Z; range = Close; settled = true;
                if (other) { stops = 0; Next(); }
            }
            else if (range != Range) { range = Range; settled = false; }
            if (keeps == null && (!settled || Far(homeX - x, homeZ - z) > 3 * Range))
            {
                homeX = entity.Attributes.GetDouble(HomeX, x); homeZ = entity.Attributes.GetDouble(HomeZ, z);
                if (settled || Far(homeX - x, homeZ - z) > 3 * Range) { homeX = x; homeZ = z; }
                entity.Attributes.SetDouble(HomeX, homeX); entity.Attributes.SetDouble(HomeZ, homeZ);
                settled = true; stops = 0; Next();
            }
            travels += dt;
            if (stops > 0) { stops -= dt; if (stops <= 0) Next(); return entity.Pos.Yaw; }

            // It turns to the next place before it reaches this one, so that it flies in arcs and not in corners
            double left = Far(placeX - x, placeZ - z);
            if (left < Math.Max(5, 1.5 * speed) || travels > 45 || entity.CollidedHorizontally && travels > 2)
            {
                if (left < 12 && entity.World.Rand.NextDouble() < 0.12) stops = 8 + 8 * entity.World.Rand.NextDouble();
                else Next();
            }
            return Math.Atan2(placeX - x, placeZ - z);
        }

        void Next()
        {
            var rand = entity.World.Rand; double x = entity.Pos.X, z = entity.Pos.Z; travels = 0;
            for (int i = 0; i < 8; i++)
            {
                // Rather ahead than behind: a turn of up to 100 degrees to either side
                double way = entity.Pos.Yaw + (rand.NextDouble() - 0.5) * 3.5 * (entity.CollidedHorizontally ? 2 : 1), far = (0.43 + 0.5 * rand.NextDouble()) * range;
                placeX = x + Math.Sin(way) * far; placeZ = z + Math.Cos(way) * far;
                if (Far(placeX - homeX, placeZ - homeZ) <= range) break;
                if (i == 7) { placeX = homeX; placeZ = homeZ; }
            }
            Rise = 7 * rand.NextDouble();
        }

        /// <summary>
        /// The player who holds out food it eats, the nearest one within sight. A creature that is bonded comes only to its owner.
        /// It looks once in a second.
        /// </summary>
        public EntityPlayer Host(double dt, EntityBehaviorAetherEcology ecology)
        {
            looks -= dt;
            if (looks > 0) return host is { Alive: true } ? host : null;
            looks = 1; host = null;
            double nearest = Sees;
            foreach (var player in entity.World.AllOnlinePlayers)
            {
                var e = player?.Entity;
                if (e is not { Alive: true } || e.Pos.Dimension != entity.Pos.Dimension || player.WorldData?.CurrentGameMode == EnumGameMode.Spectator) continue;
                double far = e.Pos.DistanceTo(entity.Pos);
                if (far >= nearest || ecology.IsBonded && ecology.OwnerUid != player.PlayerUID) continue;
                if (!ecology.Eats(e.RightHandItemSlot?.Itemstack) && !ecology.Eats(e.LeftHandItemSlot?.Itemstack)) continue;
                host = e; nearest = far;
            }
            return host;
        }

        static double Far(double x, double z) => Math.Sqrt(x * x + z * z);
    }
}
