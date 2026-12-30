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
            mount.GetBehavior("seatable")?.ToBytes(true);
            mount.WatchedAttributes.MarkPathDirty("seatdata");
        }
    }
}
