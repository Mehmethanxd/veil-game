using UnityEngine;

namespace Veil.Core
{
    /// <summary>
    /// Immutable payload describing a single instance of damage. Passed by readonly
    /// reference (<c>in</c>) so it can be a struct without copy overhead at call sites.
    /// Locked contract — do not modify field set or order.
    /// </summary>
    public readonly struct DamageInfo
    {
        /// <summary>Raw damage amount before defense mitigation.</summary>
        public readonly float Amount;

        /// <summary>Category of the damage.</summary>
        public readonly DamageType Type;

        /// <summary>World-space point of impact (for VFX / hit reactions).</summary>
        public readonly Vector3 HitPoint;

        /// <summary>The GameObject that originated this damage (attacker, projectile, etc.). May be null.</summary>
        public readonly GameObject Source;

        /// <summary>True for heavy attacks (drive stronger stagger / hit-stop / reactions).</summary>
        public readonly bool IsHeavy;

        public DamageInfo(float amount, DamageType type, Vector3 hitPoint, GameObject source, bool isHeavy)
        {
            Amount = amount;
            Type = type;
            HitPoint = hitPoint;
            Source = source;
            IsHeavy = isHeavy;
        }
    }
}
