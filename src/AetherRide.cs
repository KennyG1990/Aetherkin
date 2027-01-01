using System;
using System.Linq;
using Vintagestory.API.Client;
using Vintagestory.API.Common;
using Vintagestory.API.Common.Entities;
using Vintagestory.API.MathTools;
using Vintagestory.API.Server;
using Vintagestory.GameContent;

namespace Aetherkin
{
    /// <summary>
    /// Riding as the game has it, without its jump, plus config-driven riding toggles, strict mount reach enforcement
    /// (preventing remote mounting from afar), and configurable ridden speed scaling.
    /// </summary>
    public class EntityBehaviorAetherRide : EntityBehaviorRideable
    {
        const string SpeedStatKey = "aetherkin-mountspeed";
        bool speedStatApplied;

        public EntityBehaviorAetherRide(Entity entity) : base(entity) { }

        public override void Initialize(EntityProperties properties, Vintagestory.API.Datastructures.JsonObject attributes)
        {
            base.Initialize(properties, attributes);
            CanSit += CheckCanSit;
        }

        bool CheckCanSit(EntityAgent eagent, out string errorMessage)
        {
            if (eagent != null && eagent.MountedOn?.Entity != entity)
            {
                var cfg = AetherkinConfig.Current;
                if (!cfg.CanRideSpecies(entity.Code?.Path, out string reason))
                {
                    errorMessage = reason;
                    return false;
                }
                if (!cfg.IsWithinMountDistance(eagent, entity, out double dist))
                {
                    errorMessage = $"Too far to mount ({dist:0.0} blocks away; max reach {cfg.MaxMountDistanceBlocks:0.0}).";
                    return false;
                }
            }
            errorMessage = null;
            return true;
        }

        public override void OnInteract(EntityAgent byEntity, ItemSlot itemslot, Vec3d hitPosition, EnumInteractMode mode, ref EnumHandling handled)
        {
            if (mode == EnumInteractMode.Interact && byEntity != null)
            {
                // Never block dismounting if already seated on this creature
                bool alreadySeatedHere = byEntity.MountedOn?.Entity == entity;
                if (!alreadySeatedHere)
                {
                    var cfg = AetherkinConfig.Current;
                    if (!cfg.CanRideSpecies(entity.Code?.Path, out string reason))
                    {
                        if (entity.Api?.Side == EnumAppSide.Server && (byEntity as EntityPlayer)?.Player is IServerPlayer sp)
                            sp.SendMessage(0, $"[Aetherkin] {reason}", EnumChatType.Notification);
                        handled = EnumHandling.PreventDefault;
                        return;
                    }
                    if (!cfg.IsWithinMountDistance(byEntity, entity, out double dist))
                    {
                        if (entity.Api?.Side == EnumAppSide.Server && (byEntity as EntityPlayer)?.Player is IServerPlayer sp)
                            sp.SendMessage(0, $"[Aetherkin] Move closer to mount {entity.GetName()} ({dist:0.0} blocks away; max reach {cfg.MaxMountDistanceBlocks:0.0}).", EnumChatType.Notification);
                        handled = EnumHandling.PreventDefault;
                        return;
                    }
                }
            }
            base.OnInteract(byEntity, itemslot, hitPosition, mode, ref handled);
        }

        public override WorldInteraction[] GetInteractionHelp(IClientWorldAccessor world, EntitySelection es, IClientPlayer player, ref EnumHandling handled)
        {
            var cfg = AetherkinConfig.Current;
            if (!cfg.CanRideSpecies(entity.Code?.Path, out _) ||
                (player?.Entity != null && player.Entity.MountedOn?.Entity != entity && !cfg.IsWithinMountDistance(player.Entity, entity, out _)))
            {
                handled = EnumHandling.PreventDefault;
                return Array.Empty<WorldInteraction>();
            }
            return base.GetInteractionHelp(world, es, player, ref handled);
        }

        protected override void UpdateRidingState()
        {
            if (jumpNow && !(Controls.ContainsKey("jump") && ebg.Gaits.ContainsKey("jump"))) jumpNow = false;
            bool mounted = AnyMounted();
            float delta = AetherkinConfig.Current.MountSpeedMultiplier - 1f;
            if (mounted && Math.Abs(delta) > 0.005f)
            {
                entity.Stats?.Set("walkspeed", SpeedStatKey, delta, false);
                speedStatApplied = true;
            }
            else if (speedStatApplied)
            {
                entity.Stats?.Remove("walkspeed", SpeedStatKey);
                speedStatApplied = false;
            }
            base.UpdateRidingState();
        }
    }

    /// <summary>
    /// The gaits as the game has them. The server says which one a creature is in, and the game looks it up unseen. When a creature
    /// comes without one, or with one that it does not have, it keeps the gait that it is in. In water the game looks for a gait
    /// that goes the same way. None of these creatures swims backwards, so one that backs into water stops first.
    /// </summary>
    public class EntityBehaviorAetherGait : EntityBehaviorGait
    {
        public EntityBehaviorAetherGait(Entity entity) : base(entity) { }

        protected override void OnGaitChanged()
        {
            if (entity.WatchedAttributes.GetString("currentgait") is { } code && Gaits.ContainsKey(code)) base.OnGaitChanged();
        }

        public override void UpdateGaitForEnvironment()
        {
            var here = entity.Swimming ? EnumHabitat.Sea : EnumHabitat.Land;
            if (CurrentGait.Environment != here && !Gaits.Values.Any(g => g.Natural && g.Environment == here && g.Direction == CurrentGait.Direction)) SetIdle();
            base.UpdateGaitForEnvironment();
        }
    }
}
