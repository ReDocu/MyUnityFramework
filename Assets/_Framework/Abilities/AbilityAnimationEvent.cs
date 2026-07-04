using Framework.Core;
using UnityEngine;

namespace Framework.Abilities
{
    /// <summary>
    /// Optional global <see cref="IEvent"/> payload (caster + trigger) for listeners that are not on the
    /// caster GameObject; the primary channel remains the instance <see cref="AbilityUser.OnAnimationTriggered"/>
    /// event. New in the framework: a small <c>struct</c> implementing Framework.Core's
    /// <see cref="IEvent"/> for allocation-free <c>EventBus&lt;AbilityAnimationEvent&gt;</c> dispatch
    /// (IEvent.cs:7). Broadcast is opt-in on <see cref="TriggerAnimationEffect"/>.
    /// </summary>
    public struct AbilityAnimationEvent : IEvent
    {
        /// <summary>The GameObject whose ability requested the animation.</summary>
        public GameObject Caster;

        /// <summary>The animation trigger name requested.</summary>
        public string Trigger;
    }
}
