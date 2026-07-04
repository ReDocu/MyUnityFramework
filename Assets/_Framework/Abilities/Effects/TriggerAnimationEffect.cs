using System;
using Framework.Core;
using UnityEngine;

namespace Framework.Abilities
{
    /// <summary>
    /// Requests an animation on the caster via an event rather than touching the Animator. Modernized from
    /// RPG-master's <c>TriggerAnimationEffect</c> (which called <c>Animator.SetTrigger</c> directly,
    /// TriggerAnimationEffect.cs:14-15): now raises the instance <see cref="AbilityUser.OnAnimationTriggered"/>
    /// event so an animator bridge consumes it, keeping Abilities free of animation specifics. Can
    /// optionally also broadcast a global <see cref="AbilityAnimationEvent"/> for off-object listeners.
    /// </summary>
    [CreateAssetMenu(fileName = "TriggerAnimationEffect", menuName = "Framework/Abilities/Effects/Trigger Animation")]
    public class TriggerAnimationEffect : EffectStrategy
    {
        [SerializeField] private string _animationTrigger;

        [Tooltip("Also raise a global EventBus<AbilityAnimationEvent> for listeners not on the caster.")]
        [SerializeField] private bool _broadcastGlobalEvent = false;

        public override void StartEffect(AbilityData data, Action onFinished)
        {
            data.Caster.RequestAnimation(_animationTrigger);

            if (_broadcastGlobalEvent)
                EventBus<AbilityAnimationEvent>.Raise(new AbilityAnimationEvent
                {
                    Caster = data.User,
                    Trigger = _animationTrigger
                });

            onFinished?.Invoke();
        }
    }
}
