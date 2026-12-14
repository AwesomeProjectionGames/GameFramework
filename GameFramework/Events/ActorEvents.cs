#nullable enable

using UnityEngine;

namespace GameFramework.Events
{
    /// <summary>
    /// Events on the local actor bus should inherit from this class.
    /// Should be used for high-frequency or volatile intra-entity signals.
    /// </summary>
    public abstract class ActorEvent : EntityEvent
    {
        public IActor Actor { get; }

        protected ActorEvent(IActor actor) : base(actor)
        {
            Actor = actor;
        }
    }

    /// <summary>
    /// Fired when an actor requests an ownership transfer back to the server.
    /// </summary>
    public sealed class OnActorWantsToGiveBackOwnershipEvent : ActorEvent
    {
        public OnActorWantsToGiveBackOwnershipEvent(IActor actor) : base(actor) { }
    }
    
    /// <summary>
    /// Fired when an actor successfully gains an owner.
    /// </summary>
    public sealed class OnActorOwnedEvent : ActorEvent
    {
        public OnActorOwnedEvent(IActor actor) : base(actor) { }
    }

    /// <summary>
    /// Fired when an actor loses its current owner (becomes neutral or destroyed).
    /// </summary>
    public sealed class OnActorUnownedEvent : ActorEvent
    {
        public OnActorUnownedEvent(IActor actor) : base(actor) { }
    }

    /// <summary>
    /// Fired when an actor is killed (life reaches 0 or instant kill).
    /// </summary>
    public sealed class OnActorKilledEvent : ActorEvent
    {
        public int DamageType { get; }
        public IActor? DamageCauser { get; }
        public IEntity? Instigator { get; }

        public OnActorKilledEvent(IActor actor, int damageType, IActor? damageCauser = null, IEntity? instigator = null)
            : base(actor)
        {
            DamageType = damageType;
            DamageCauser = damageCauser;
            Instigator = instigator;
        }
    }

    /// <summary>
    /// Fired when an actor's life value changes (damage, heal, reset, or sync/restore).
    /// </summary>
    public sealed class OnLifeChangedEvent : ActorEvent
    {
        public int PreviousLife { get; }
        public int NewLife { get; }
        public int MaxLife { get; }
        public int Delta => NewLife - PreviousLife;
        public IActor? Causer { get; }
        public IEntity? Instigator { get; }

        public OnLifeChangedEvent(
            IActor actor,
            int previousLife,
            int newLife,
            int maxLife,
            IActor? causer = null,
            IEntity? instigator = null)
            : base(actor)
        {
            PreviousLife = previousLife;
            NewLife = newLife;
            MaxLife = maxLife;
            Causer = causer;
            Instigator = instigator;
        }
    }

    /// <summary>
    /// Generic event fired when an actor receives damage (allows UI and listeners to react to <see cref="IDamageable"/>).
    /// </summary>
    public class OnActorDamagedEvent : ActorEvent
    {
        public int Damage { get; }
        public int DamageType { get; }
        public IActor? DamageCauser { get; }
        public IEntity? Instigator { get; }

        public OnActorDamagedEvent(
            IActor actor,
            int damage,
            int damageType,
            IActor? damageCauser = null,
            IEntity? instigator = null)
            : base(actor)
        {
            Damage = damage;
            DamageType = damageType;
            DamageCauser = damageCauser;
            Instigator = instigator;
        }
    }

    /// <summary>
    /// Fired when an actor receives point damage at a specific world location.
    /// </summary>
    public sealed class OnActorPointDamagedEvent : OnActorDamagedEvent
    {
        public Vector3 HitLocation { get; }
        public Vector3 HitNormal { get; }
        public Vector3 ShotFromDirection { get; }
        public float Speed { get; }

        public OnActorPointDamagedEvent(
            IActor actor,
            int damage,
            int damageType,
            Vector3 hitLocation,
            Vector3 hitNormal,
            Vector3 shotFromDirection,
            float speed,
            IActor? damageCauser = null,
            IEntity? instigator = null)
            : base(actor, damage, damageType, damageCauser, instigator)
        {
            HitLocation = hitLocation;
            HitNormal = hitNormal;
            ShotFromDirection = shotFromDirection;
            Speed = speed;
        }
    }

    /// <summary>
    /// Fired when an actor receives radial damage from an origin.
    /// </summary>
    public sealed class OnActorRadialDamagedEvent : OnActorDamagedEvent
    {
        public Vector3 Origin { get; }
        public float MinimumDamageDistance { get; }
        public float MaximumDamageDistance { get; }
        public float Speed { get; }

        public OnActorRadialDamagedEvent(
            IActor actor,
            int damage,
            int damageType,
            Vector3 origin,
            float minimumDamageDistance,
            float maximumDamageDistance,
            float speed,
            IActor? damageCauser = null,
            IEntity? instigator = null)
            : base(actor, damage, damageType, damageCauser, instigator)
        {
            Origin = origin;
            MinimumDamageDistance = minimumDamageDistance;
            MaximumDamageDistance = maximumDamageDistance;
            Speed = speed;
        }
    }
}