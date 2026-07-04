using Framework.Combat;
using Framework.UI;
using UnityEngine;

namespace Framework.Samples
{
    /// <summary>
    /// Sample view binding a UI <see cref="ProgressBar"/> to a <see cref="Combat.Health"/> via its
    /// <see cref="Combat.Health.OnHealthChanged"/> event — the UI module driven by the Combat module
    /// through events, with no direct coupling.
    /// </summary>
    public sealed class HealthBarView : MonoBehaviour
    {
        [SerializeField] private Health _health;
        [SerializeField] private ProgressBar _bar;

        private void OnEnable()
        {
            if (_health == null || _bar == null) return;
            _health.OnHealthChanged += HandleHealthChanged;
            HandleHealthChanged(_health.CurrentHealth, _health.MaxHealth);
        }

        private void OnDisable()
        {
            if (_health != null) _health.OnHealthChanged -= HandleHealthChanged;
        }

        private void HandleHealthChanged(float current, float max) => _bar.SetProgress(current, max);
    }
}
