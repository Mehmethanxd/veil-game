namespace Veil.Core
{
    /// <summary>
    /// Source of truth for an entity's current stats. Progression systems mutate the
    /// underlying data and raise <see cref="OnStatsChanged"/>; combat reads
    /// <see cref="CurrentStats"/>. Locked contract — do not modify.
    /// </summary>
    public interface IStatsProvider
    {
        /// <summary>The live stats snapshot. Treat as read-only from the consumer side.</summary>
        PlayerStats CurrentStats { get; }

        /// <summary>Raised whenever any value in <see cref="CurrentStats"/> changes.</summary>
        event System.Action OnStatsChanged;
    }
}
