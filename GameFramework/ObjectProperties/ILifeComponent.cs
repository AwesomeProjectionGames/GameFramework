#nullable enable

using GameFramework.Dependencies;

namespace GameFramework
{
    /// <summary>
    /// Entity component interface inheriting from <see cref="IDamageable"/> to manage
    /// an actor's life pool (HP) and living lifecycle (<see cref="IsLiving"/>, <see cref="Kill"/>).
    /// </summary>
    public interface ILifeComponent : IDamageable, IEntityComponent
    {
        /// <summary>
        /// Current life (HP) of the entity. Clamped between 0 and <see cref="MaxLife"/>.
        /// </summary>
        int Life { get; }

        /// <summary>
        /// Maximum life (HP) of the entity.
        /// </summary>
        int MaxLife { get; }

        /// <summary>
        /// Normalized life ratio in [0, 1].
        /// </summary>
        float LifePercentage { get; }

        /// <summary>
        /// True when <see cref="Life"/> is greater than 0.
        /// </summary>
        bool IsLiving { get; }

        /// <summary>
        /// Instantly kills the entity (reduces <see cref="Life"/> to 0 and fires kill lifecycle events).
        /// </summary>
        /// <param name="damageType">Damage type identifier (cast from game-specific enum).</param>
        /// <param name="damageCauser">Optional actor that directly caused the death.</param>
        /// <param name="instigator">Optional entity (pawn, controller, etc.) that initiated the action.</param>
        void Kill(int damageType, IActor? damageCauser = null, IEntity? instigator = null);

        /// <summary>
        /// Restores life up to <see cref="MaxLife"/>.
        /// </summary>
        /// <param name="amount">Positive amount of life to restore.</param>
        /// <param name="healer">Optional actor performing the heal.</param>
        /// <param name="instigator">Optional entity that initiated the heal.</param>
        void Heal(int amount, IActor? healer = null, IEntity? instigator = null);

        /// <summary>
        /// Resets <see cref="Life"/> back to <see cref="MaxLife"/>.
        /// </summary>
        void ResetLife();
    }
}
