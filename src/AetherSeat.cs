using Vintagestory.API.Common;
using Vintagestory.API.Common.Entities;
using Vintagestory.GameContent;

namespace Aetherkin
{
    /// <summary>Who steers a creature.</summary>
    public static class AetherSeat
    {
        /// <summary>
        /// The seat that steers, when somebody sits in it. The game leaves a player whose connection breaks in the seat. Here the
        /// seat is free from then on, so that the creature looks after itself. The player still knows where they sat, and sits
        /// there again when they come back.
        /// </summary>
        public static IMountableSeat Steered(Entity mount)
        {
            if (mount.GetBehavior<EntityBehaviorRideable>()?.Seats is not { } seats) return null;
            IMountableSeat steers = null;
            foreach (var seat in seats)
            {
                if (seat?.Passenger is not { } rider) continue;
                if (rider.State == EnumEntityState.Despawned) Frees(mount, seat, rider as EntityAgent);
                else if (steers == null && seat.CanControl) steers = seat;
            }
            return steers;
        }

        static void Frees(Entity mount, IMountableSeat seat, EntityAgent gone)
        {
            if (mount.Api?.Side != EnumAppSide.Server || gone == null) return;
            bool sets = seat.DoTeleportOnUnmount;
            seat.DoTeleportOnUnmount = false; // nobody is there to be set down
            try { seat.DidUnmount(gone); }
            finally { seat.DoTeleportOnUnmount = sets; }
            seat.Controls?.StopAllMovement(); // the keys that were pressed last
            mount.GetBehavior<EntityBehaviorSeatable>()?.ToBytes(true);
            mount.WatchedAttributes.MarkPathDirty("seatdata");
            if (AetherLanding.Aboard(mount)) return; // Atlas Core knows their place on deck
            // They sit here again only if the creature is loaded when they come back. If not, they would fall from up here
            double ground = AetherGround.Below(mount.World.BlockAccessor, gone.Pos.X, gone.Pos.Y, gone.Pos.Z, 255, gone.Pos.Dimension);
            if (!double.IsNaN(ground)) Puts(gone, gone.Pos.X, ground, gone.Pos.Z);
        }

        /// <summary>
        /// The creature has lain down. An absent rider comes back beside it from now on, so that it is loaded together with them.
        /// Only at that moment: the place of somebody absent must not travel along with the creature.
        /// </summary>
        public static void LiesDown(Entity mount, EntityPlayer rider)
        {
            if (rider is { State: EnumEntityState.Despawned } && rider.MountedOn?.Entity == mount && rider.Pos.Dimension == mount.Pos.Dimension)
                Puts(rider, mount.Pos.X, mount.Pos.Y, mount.Pos.Z);
        }

        static void Puts(EntityAgent gone, double x, double y, double z)
        {
            gone.Pos.SetPos(x, y + 0.01, z);
            gone.Pos.Motion.Set(0, 0, 0);
        }
    }
}
