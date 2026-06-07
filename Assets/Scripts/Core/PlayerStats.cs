namespace Veil.Core
{
    /// <summary>
    /// Plain C# data container for an entity's combat-relevant stats. Not a
    /// MonoBehaviour and not serialized by Unity directly — owned and exposed by an
    /// <see cref="IStatsProvider"/>. Locked contract — do not modify field set.
    /// </summary>
    [System.Serializable]
    public class PlayerStats
    {
        public float MaxHealth;
        public float AttackPower;
        public float Defense;
        public float MaxStamina;

        /// <summary>Sensible defaults: 100 HP, 10 ATK, 0 DEF, 100 stamina.</summary>
        public PlayerStats()
        {
            MaxHealth = 100f;
            AttackPower = 10f;
            Defense = 0f;
            MaxStamina = 100f;
        }

        public PlayerStats(float maxHealth, float attackPower, float defense, float maxStamina)
        {
            MaxHealth = maxHealth;
            AttackPower = attackPower;
            Defense = defense;
            MaxStamina = maxStamina;
        }
    }
}
