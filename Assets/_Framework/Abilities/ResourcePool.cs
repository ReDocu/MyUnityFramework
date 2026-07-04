using System;
using UnityEngine;

namespace Framework.Abilities
{
    /// <summary>
    /// Concrete mana/energy pool implementing <see cref="IResourcePool"/> with a serialized max + regen
    /// and an optional <see cref="IMaxResourceProvider"/> seam for stat-driven max. Modernized from
    /// RPG-master's <c>Mana</c> (Mana.cs): the <c>BaseStats</c> coupling (Mana.cs:34,39) moves behind
    /// <see cref="IMaxResourceProvider"/> exactly as Combat's <c>Health</c> uses <c>IMaxHealthProvider</c>,
    /// and <c>ISaveable</c> is dropped so the module stays on Core+Combat only. Lazy init keeps the
    /// component usable before Awake and lets edit-mode tests exercise it without the play lifecycle.
    /// </summary>
    [DisallowMultipleComponent]
    public class ResourcePool : MonoBehaviour, IResourcePool
    {
        [Tooltip("Fallback maximum, used when no IMaxResourceProvider (e.g. Stats) is present.")]
        [SerializeField] private float _maxResource = 100f;

        [Tooltip("Passive regeneration per second. 0 disables regen.")]
        [SerializeField] private float _regenPerSecond = 0f;

        [Tooltip("Start at full. Turn off for pools whose value is set by save data or code.")]
        [SerializeField] private bool _startFull = true;

        /// <summary>Raised on any change, with (current, max) — convenient for UI binding.</summary>
        public event Action<float, float> OnChanged;

        private float _current;
        private bool _initialized;
        private IMaxResourceProvider _maxProvider;
        private bool _maxProviderResolved;

        public float Current
        {
            get
            {
                EnsureInitialized();
                return _current;
            }
        }

        public float Max
        {
            get
            {
                if (!_maxProviderResolved)
                {
                    // GetComponent (not TryGetComponent) — the latter is unreliable for interfaces.
                    _maxProvider = GetComponent<IMaxResourceProvider>();
                    _maxProviderResolved = true;
                }
                return _maxProvider != null ? _maxProvider.GetMaxResource() : _maxResource;
            }
        }

        public bool HasEnough(float amount) => Current >= amount;

        public bool TrySpend(float amount)
        {
            EnsureInitialized();
            if (amount < 0f || _current < amount) return false;
            _current -= amount;
            OnChanged?.Invoke(_current, Max);
            return true;
        }

        /// <summary>Restore the pool to its maximum.</summary>
        public void Refill()
        {
            _current = Max;
            _initialized = true;
            OnChanged?.Invoke(_current, Max);
        }

        private void Awake() => EnsureInitialized();

        private void EnsureInitialized()
        {
            if (_initialized) return;
            if (_startFull) _current = Max;
            _initialized = true;
        }

        private void Update()
        {
            if (_regenPerSecond <= 0f) return;
            EnsureInitialized();

            float max = Max;
            if (_current >= max) return;

            _current = Mathf.Min(_current + _regenPerSecond * Time.deltaTime, max);
            OnChanged?.Invoke(_current, max);
        }
    }
}
