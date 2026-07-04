using System;
using Framework.Core;
using UnityEngine;

namespace Framework.Abilities
{
    /// <summary>
    /// Waits a delay then runs child effects, optionally aborting if the cast was cancelled. Modernized
    /// from RPG-master's <c>DelayCompositeEffect</c> (DelayCompositeEffect.cs): the wait runs via Core's
    /// <see cref="CoroutineRunner.RunAfterDelay"/> (not an SO-hosted coroutine) and re-checks
    /// <see cref="AbilityData.IsCancelled"/> after the delay — the canonical cancellation-propagation case.
    /// </summary>
    [CreateAssetMenu(fileName = "DelayCompositeEffect", menuName = "Framework/Abilities/Effects/Delay Composite")]
    public class DelayCompositeEffect : EffectStrategy
    {
        [SerializeField] private float _delay = 0f;
        [SerializeField] private EffectStrategy[] _delayedEffects;
        [SerializeField] private bool _abortIfCancelled = false;

        public override void StartEffect(AbilityData data, Action onFinished)
        {
            CoroutineRunner.RunAfterDelay(Mathf.Max(_delay, 0f), () => RunDelayed(data, onFinished));
        }

        private void RunDelayed(AbilityData data, Action onFinished)
        {
            if (_abortIfCancelled && data.IsCancelled) return;

            if (_delayedEffects != null)
            {
                foreach (EffectStrategy effect in _delayedEffects)
                    effect?.StartEffect(data, onFinished);
            }
        }
    }
}
