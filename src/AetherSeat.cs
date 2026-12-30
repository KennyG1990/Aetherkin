using System;
using Vintagestory.API.Common;
using Vintagestory.API.Common.Entities;
using Vintagestory.API.MathTools;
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
            if (AetherLanding.Aboard(mount)) return; // a place on a moving ship is for Atlas Core to keep
            // They sit here again only if the creature is loaded when they come back. If not, they would fall from up here.
            // In the middle of a block, so that no shoulder ends up in the wall beside it. Over lava their place stays as it is
            double x = Math.Floor(gone.Pos.X) + 0.5, z = Math.Floor(gone.Pos.Z) + 0.5;
            var blocks = mount.World.BlockAccessor; double ground = AetherGround.Below(blocks, x, gone.Pos.Y, z, 255, gone.Pos.Dimension);
            if (double.IsNaN(ground)) return;
            var on = blocks.GetBlock(new BlockPos((int)Math.Floor(x), (int)Math.Ceiling(ground) - 1, (int)Math.Floor(z), gone.Pos.Dimension), BlockLayersAccess.Fluid);
            if (on?.BlockMaterial != EnumBlockMaterial.Lava) Puts(gone, x, ground, z);
        }

        /// <summary>
        /// The creature has lain down. An absent rider comes back beside it from now on, so that it is loaded together with them.
        /// Only at that moment: the place of somebody absent must not travel along with the creature.
        /// </summary>
        public static void LiesDown(Entity mount, EntityPlayer rider)
        {
            if (rider is { State: EnumEntityState.Despawned } && rider.MountedOn?.Entity == mount && rider.Pos.Dimension == mount.Pos.Dimension && !AetherLanding.Aboard(mount))
                Puts(rider, mount.Pos.X, mount.Pos.Y, mount.Pos.Z);
        }

        static void Puts(EntityAgent gone, double x, double y, double z)
        {
            gone.Pos.SetPos(x, y + 0.01, z);
            gone.Pos.Motion.Set(0, 0, 0);
        }
    }
}
