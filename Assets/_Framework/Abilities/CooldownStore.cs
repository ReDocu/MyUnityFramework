using System;
using System.Collections.Generic;
using UnityEngine;

namespace Framework.Abilities
{
    /// <summary>
    /// Per-character cooldown timers keyed by <see cref="Ability"/>, ticked in <c>Update</c>, with a
    /// fraction-remaining for UI. Modernized from RPG-master's <c>CooldownStore</c> (CooldownStore.cs):
    /// rekeyed <c>InventoryItem -&gt; Ability</c>, the dictionaries are created lazily via a <c>??=</c>
    /// property (the framework flags reference-type field initializers as unreliable for editor-added
    /// components, DamageDealer.cs:19-21), and null-safe instance events were added for UI.
    /// </summary>
    public class CooldownStore : MonoBehaviour
    {
        private Dictionary<Ability, float> _timers;
        private Dictionary<Ability, float> _initialTimes;
        private List<Ability> _tickBuffer;

        private Dictionary<Ability, float> Timers => _timers ??= new Dictionary<Ability, float>();
        private Dictionary<Ability, float> InitialTimes => _initialTimes ??= new Dictionary<Ability, float>();

        /// <summary>Raised when a cooldown begins for an ability.</summary>
        public event Action<Ability> OnCooldownStarted;

        /// <summary>Raised once when an ability's cooldown reaches zero and is removed.</summary>
        public event Action<Ability> OnCooldownEnded;

        /// <summary>Begin (or restart) the cooldown for <paramref name="ability"/>.</summary>
        public void StartCooldown(Ability ability, float cooldownTime)
        {
            if (ability == null || cooldownTime <= 0f) return;
            Timers[ability] = cooldownTime;
            InitialTimes[ability] = cooldownTime;
            OnCooldownStarted?.Invoke(ability);
        }

        /// <summary>Seconds remaining on the ability's cooldown, or 0 if not on cooldown.</summary>
        public float GetTimeRemaining(Ability ability)
        {
            if (ability == null || _timers == null) return 0f;
            return _timers.TryGetValue(ability, out float remaining) ? remaining : 0f;
        }

        /// <summary>Remaining cooldown as a 0..1 fraction of its initial duration — for UI radial fills.</summary>
        public float GetFractionRemaining(Ability ability)
        {
            if (ability == null || _timers == null) return 0f;
            if (!_timers.TryGetValue(ability, out float remaining)) return 0f;
            float initial = _initialTimes != null && _initialTimes.TryGetValue(ability, out float i) ? i : remaining;
            return initial <= 0f ? 0f : remaining / initial;
        }

        private void Update()
        {
            if (_timers == null || _timers.Count == 0) return;

            _tickBuffer ??= new List<Ability>();
            _tickBuffer.Clear();
            _tickBuffer.AddRange(_timers.Keys);

            for (int index = 0; index < _tickBuffer.Count; index++)
            {
                Ability ability = _tickBuffer[index];
                float remaining = _timers[ability] - Time.deltaTime;
                if (remaining <= 0f)
                {
                    _timers.Remove(ability);
                    _initialTimes?.Remove(ability);
                    OnCooldownEnded?.Invoke(ability);
                }
                else
                {
                    _timers[ability] = remaining;
                }
            }
        }
    }
}
