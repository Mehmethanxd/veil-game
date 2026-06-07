namespace Veil.Core
{
    /// <summary>
    /// Anything that can receive damage. Implemented by <see cref="HealthComponent"/>.
    /// Locked contract — do not modify.
    /// </summary>
    public interface IDamageable
    {
        /// <summary>Apply a damage instance. Implementations handle mitigation/death.</summary>
        void TakeDamage(in DamageInfo info);

        /// <summary>False once the entity has died.</summary>
        bool IsAlive { get; }
    }
}
