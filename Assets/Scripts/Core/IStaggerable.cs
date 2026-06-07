namespace Veil.Core
{
    /// <summary>
    /// Anything that can accumulate poise damage and be staggered.
    /// Implemented by <see cref="HealthComponent"/>. Locked contract — do not modify.
    /// </summary>
    public interface IStaggerable
    {
        /// <summary>Add to the stagger/poise meter. Implementations decide when a stagger triggers.</summary>
        void ApplyStagger(float amount);
    }
}
