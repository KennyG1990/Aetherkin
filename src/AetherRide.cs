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
    /// Rideable seat enforcing config riding toggles and strict mount reach on every mount attempt
    /// (including direct TryMount calls outside OnInteract).
    /// </summary>
    public sealed class AetherRideableSeat : EntityRideableSeat
    {
        public AetherRideableSeat(IMountable mountablesupplier, string seatId, SeatConfig config)
            : base(mountablesupplier, seatId, config) { }

        public override bool CanMount(EntityAgent entityAgent)
        {
            if (entityAgent == null || Entity == null) return false;
            bool restoringPassenger = PassengerEntityIdForInit == entityAgent.EntityId || entityAgent.MountedOn?.Entity == Entity;
            var cfg = AetherkinConfig.Current;

            if (!cfg.CanRideSpecies(Entity.Code?.Path, out string reason))
            {
                if (Entity.Api is ICoreClientAPI clientApi)
                    clientApi.TriggerIngameError(this, "cantride", reason);
                return false;
            }

            if (!restoringPassenger && !cfg.IsWithinMountDistance(entityAgent, Entity, out double dist))
            {
                if (Entity.Api is ICoreClientAPI clientApi)
                    clientApi.TriggerIngameError(this, "cantride", $"Too far to mount ({dist:0.0} blocks away; max reach {cfg.MaxMountDistanceBlocks:0.0}).");
                return false;
            }

            if (!restoringPassenger && entityAgent is EntityPlayer ep && Entity.SidedProperties != null)
            {
                var eco = Entity.GetBehavior<EntityBehaviorAetherEcology>();
                if (eco != null)
                {
                    if (cfg.RequireBondToRide && !eco.IsBonded)
                    {
                        if (Entity.Api is ICoreClientAPI clientApi)
                            clientApi.TriggerIngameError(this, "cantride", "Creature is wild and must be bonded with a Resonance Prism before riding.");
                        return false;
                    }
                    if (eco.IsBonded && !string.Equals(eco.OwnerUid, ep.PlayerUID, StringComparison.Ordinal))
                    {
                        if (Entity.Api is ICoreClientAPI clientApi)
                            clientApi.TriggerIngameError(this, "cantride", $"Bonded to {eco.OwnerName} and refuses other riders.");
                        return false;
                    }
                }
            }

            return base.CanMount(entityAgent);
        }
    }

    /// <summary>
    /// Riding as the game has it, without its jump, plus config-driven riding toggles, strict mount reach enforcement
    /// (preventing remote mounting from afar), and configurable ridden speed scaling.
    /// </summary>
    public class EntityBehaviorAetherRide : EntityBehaviorRideable
    {
        const string SpeedStatKey = "aetherkin-mountspeed";
        bool speedStatApplied;

        public EntityBehaviorAetherRide(Entity entity) : base(entity) { }

        protected override IMountableSeat CreateSeat(string seatId, SeatConfig config)
        {
            return new AetherRideableSeat(this, seatId, config);
        }

        public override void Initialize(EntityProperties properties, Vintagestory.API.Datastructures.JsonObject attributes)
        {
            base.Initialize(properties, attributes);
            CanSit += CheckCanSit;
        }

        bool CheckCanSit(EntityAgent eagent, out string errorMessage)
        {
            errorMessage = null;
            if (eagent != null && eagent.MountedOn?.Entity != entity)
            {
                var cfg = AetherkinConfig.Current;
                if (!cfg.CanRideSpecies(entity.Code?.Path, out string reason))
                {
                    if (entity.Api is ICoreClientAPI clientApi)
                        clientApi.TriggerIngameError(this, "cantride", reason);
                    return false;
                }
                if (!cfg.IsWithinMountDistance(eagent, entity, out double dist))
                {
                    if (entity.Api is ICoreClientAPI clientApi)
                        clientApi.TriggerIngameError(this, "cantride", $"Too far to mount ({dist:0.0} blocks away; max reach {cfg.MaxMountDistanceBlocks:0.0}).");
                    return false;
                }
            }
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
                        else if (entity.Api is ICoreClientAPI clientApi)
                            clientApi.TriggerIngameError(this, "cantride", reason);
                        handled = EnumHandling.PreventDefault;
                        return;
                    }
                    if (!cfg.IsWithinMountDistance(byEntity, entity, out double dist))
                    {
                        if (entity.Api?.Side == EnumAppSide.Server && (byEntity as EntityPlayer)?.Player is IServerPlayer sp)
                            sp.SendMessage(0, $"[Aetherkin] Move closer to mount {entity.GetName()} ({dist:0.0} blocks away; max reach {cfg.MaxMountDistanceBlocks:0.0}).", EnumChatType.Notification);
                        else if (entity.Api is ICoreClientAPI clientApi)
                            clientApi.TriggerIngameError(this, "cantride", $"Move closer to mount {entity.GetName()} ({dist:0.0} blocks away; max reach {cfg.MaxMountDistanceBlocks:0.0}).");
                        handled = EnumHandling.PreventDefault;
                        return;
                    }
                }
            }
            if (itemslot == null) return;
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
            bool usesAetherLoco = entity.SidedProperties != null && entity.GetBehavior<EntityBehaviorAetherLocomotion>() != null;
            float delta = AetherkinConfig.Current.MountSpeedMultiplier - 1f;
            if (mounted && !usesAetherLoco && Math.Abs(delta) > 0.005f)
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
