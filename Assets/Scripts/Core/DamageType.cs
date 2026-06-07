namespace Veil.Core
{
    /// <summary>
    /// Categorises the nature of incoming damage. Locked contract — do not modify.
    /// Add new entries to the END of this enum only (never reorder/remove) to keep
    /// serialized values stable.
    /// </summary>
    public enum DamageType
    {
        Physical = 0,
    }
}
