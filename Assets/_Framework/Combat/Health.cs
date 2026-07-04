using System;
using Framework.Persistence;
using Newtonsoft.Json.Linq;
using UnityEngine;

namespace Framework.Combat
{
    /// <summary>
    /// Tracks a character's hit points and raises events on change — nothing more. Presentation
    /// (death animation, VFX, flash, knockback, XP award) lives in listeners, not here, keeping
    /// combat logic decoupled. Hybrid of the corpus' best health scripts: third-person's instance
    /// C# events + invulnerability, RPG's Heal/GetFraction/float HP, with game-feel's static
    /// death event and self-destruct removed. Current HP persists via <see cref="ISaveable"/>.
    /// </summary>
    [DisallowMultipleComponent]
    public class Health : MonoBehaviour, IDamageable, IHealable, ISaveable
    {
        [Tooltip("Fallback max health, used when no IMaxHealthProvider (e.g. Stats) is present.")]
        [SerializeField] private float _maxHealth = 100f;

        [Tooltip("Start at full health. Turn off for objects whose HP is set by save data or code.")]
        [SerializeField] private bool _startAtFull = true;

        /// <summary>Raised after health drops from damage; carries the hit info.</summary>
        public event Action<DamageInfo> OnDamaged;

        /// <summary>Raised after health is restored; carries the amount healed.</summary>
        public event Action<float> OnHealed;

        /// <summary>Raised on any change, with (current, max) — convenient for UI binding.</summary>
        public event Action<float, float> OnHealthChanged;

        /// <summary>Raised once when health reaches zero; carries the killing hit.</summary>
        public event Action<DamageInfo> OnDied;

        private float _current;
        private bool _initialized;
        private bool _invulnerable;
        private IMaxHealthProvider _maxProvider;
        private bool _maxProviderResolved;

        public Transform Transform => transform;

        public bool IsDead => CurrentHealth <= 0f;

        public float MaxHealth
        {
            get
            {
                if (!_maxProviderResolved)
                {
                    // GetComponent (not TryGetComponent) — the latter is unreliable for interfaces.
                    _maxProvider = GetComponent<IMaxHealthProvider>();
                    _maxProviderResolved = true;
                }
                return _maxProvider != null ? _maxProvider.GetMaxHealth() : _maxHealth;
            }
        }

        public float CurrentHealth
        {
            get
            {
                EnsureInitialized();
                return _current;
            }
        }

        private void Awake() => EnsureInitialized();

        // Lazy init keeps the component usable before Awake (avoids Stats/Health ordering bugs)
        // and lets edit-mode tests exercise it without the play-mode lifecycle.
        private void EnsureInitialized()
        {
            if (_initialized) return;
            if (_startAtFull) _current = MaxHealth;
            _initialized = true;
        }

        public void TakeDamage(in DamageInfo info)
        {
            EnsureInitialized();
            if (IsDead || _invulnerable || info.Amount <= 0f) return;

            _current = Mathf.Max(_current - info.Amount, 0f);
            OnDamaged?.Invoke(info);
            OnHealthChanged?.Invoke(_current, MaxHealth);

            if (_current <= 0f) OnDied?.Invoke(info);
        }

        public void Heal(float amount)
        {
            EnsureInitialized();
            if (IsDead || amount <= 0f) return;

            _current = Mathf.Min(_current + amount, MaxHealth);
            OnHealed?.Invoke(amount);
            OnHealthChanged?.Invoke(_current, MaxHealth);
        }

        public void SetInvulnerable(bool value) => _invulnerable = value;

        /// <summary>Restore to full health (e.g. on respawn or level-up).</summary>
        public void ResetHealth()
        {
            _current = MaxHealth;
            _initialized = true;
            OnHealthChanged?.Invoke(_current, MaxHealth);
        }

        /// <summary>Current health as a 0..1 fraction of max — for health bars.</summary>
        public float GetFraction()
        {
            float max = MaxHealth;
            return max <= 0f ? 0f : CurrentHealth / max;
        }

        public JToken CaptureState()
        {
            EnsureInitialized();
            return new JValue(_current);
        }

        public void RestoreState(JToken state)
        {
            _current = state.ToObject<float>();
            _initialized = true;
            OnHealthChanged?.Invoke(_current, MaxHealth);
        }
    }
}
