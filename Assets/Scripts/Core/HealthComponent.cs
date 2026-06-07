using System;
using UnityEngine;

namespace Veil.Core
{
    /// <summary>
    /// Functional health + stagger sink shared by the player and the Wardens.
    /// Implements <see cref="IDamageable"/> and <see cref="IStaggerable"/>.
    ///
    /// This is part of the locked contract surface: its public API
    /// (Initialize / TakeDamage / ApplyStagger / CurrentHealth / IsAlive /
    /// OnDeath / OnDamaged) must not change. Internal behaviour (mitigation curves,
    /// stagger thresholds, etc.) may be extended later, but the signatures are frozen.
    /// </summary>
    [DisallowMultipleComponent]
    public class HealthComponent : MonoBehaviour, IDamageable, IStaggerable
    {
        [SerializeField] private float _maxHealth = 100f;

        private float _currentHealth;
        private bool _initialized;

        /// <summary>Current remaining health, clamped to [0, MaxHealth].</summary>
        public float CurrentHealth => _currentHealth;

        /// <summary>Configured maximum health.</summary>
        public float MaxHealth => _maxHealth;

        /// <summary>False once health has reached zero.</summary>
        public bool IsAlive => _currentHealth > 0f;

        /// <summary>Raised exactly once, the moment health first reaches zero.</summary>
        public event Action OnDeath;

        /// <summary>Raised on every non-fatal damage application. Argument is the amount actually dealt.</summary>
        public event Action<float> OnDamaged;

        /// <summary>
        /// (Re)initialise the component to full health with the given maximum.
        /// Call before the entity takes any damage. Resets death/stagger state.
        /// </summary>
        public void Initialize(float maxHealth)
        {
            _maxHealth = Mathf.Max(1f, maxHealth);
            _currentHealth = _maxHealth;
            _initialized = true;
        }

        private void Awake()
        {
            // Allow scene-placed instances to work without an explicit Initialize call.
            if (!_initialized)
            {
                Initialize(_maxHealth);
            }
        }

        public void TakeDamage(in DamageInfo info)
        {
            if (!IsAlive)
            {
                return;
            }

            float dealt = Mathf.Max(0f, info.Amount);
            if (dealt <= 0f)
            {
                return;
            }

            _currentHealth = Mathf.Max(0f, _currentHealth - dealt);

            if (_currentHealth <= 0f)
            {
                OnDeath?.Invoke();
            }
            else
            {
                OnDamaged?.Invoke(dealt);
            }
        }

        public void ApplyStagger(float amount)
        {
            // Skeleton: poise/stagger logic is owned by the Combat agent. The contract
            // simply guarantees this entry point exists and is safe to call.
        }
    }
}
