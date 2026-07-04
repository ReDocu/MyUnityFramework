using System;
using UnityEngine;

namespace Framework.Abilities
{
    /// <summary>
    /// Per-character hub that resolves <see cref="CooldownStore"/> + <see cref="IResourcePool"/>, hosts
    /// cast coroutines, owns current-cast cancellation, and raises instance ability/animation events.
    /// New in the framework: consolidates the roles RPG-master split across <c>ActionStore</c>,
    /// <c>ActionScheduler</c> and scattered <c>GetComponent</c> calls (Ability.cs:20,26,34). Replacing
    /// <c>ActionScheduler.StartAction</c>, <see cref="BeginCast"/> cancels the previous in-flight cast so
    /// starting a second ability aborts the first (ActionScheduler.cs:9-17 semantics).
    /// </summary>
    [DisallowMultipleComponent]
    public class AbilityUser : MonoBehaviour
    {
        private CooldownStore _cooldowns;
        private bool _cooldownsResolved;
        private IResourcePool _resource;
        private bool _resourceResolved;
        private AbilityData _currentCast;

        /// <summary>Raised after an ability successfully commits (resource spent, cooldown started).</summary>
        public event Action<Ability> OnAbilityUsed;

        /// <summary>Raised when an effect requests an animation trigger; an animator bridge consumes it.</summary>
        public event Action<string> OnAnimationTriggered;

        /// <summary>The cooldown store on this GameObject, resolved once via <c>GetComponent</c>.</summary>
        public CooldownStore Cooldowns
        {
            get
            {
                if (!_cooldownsResolved)
                {
                    _cooldowns = GetComponent<CooldownStore>();
                    _cooldownsResolved = true;
                }
                return _cooldowns;
            }
        }

        /// <summary>The resource pool on this GameObject, resolved once via <c>GetComponent</c> (interface).</summary>
        public IResourcePool Resource
        {
            get
            {
                if (!_resourceResolved)
                {
                    // GetComponent (not TryGetComponent) for a cached single-provider interface lookup.
                    _resource = GetComponent<IResourcePool>();
                    _resourceResolved = true;
                }
                return _resource;
            }
        }

        /// <summary>The cast currently in flight, or null when idle (read-only; useful for UI/tests).</summary>
        public AbilityData CurrentCast => _currentCast;

        /// <summary>Attempt to use an ability; returns false if it is null, on cooldown, or unaffordable.</summary>
        public bool TryUse(Ability ability) => ability != null && ability.TryUse(this);

        /// <summary>Register a new cast as current, cancelling any previous in-flight cast first.</summary>
        public void BeginCast(AbilityData data)
        {
            CancelCurrent();
            _currentCast = data;
        }

        /// <summary>Cancel the in-flight cast (call on movement/death/interrupt).</summary>
        public void CancelCurrent()
        {
            _currentCast?.Cancel();
            _currentCast = null;
        }

        /// <summary>Called by the running cast once its effects have committed.</summary>
        internal void NotifyAbilityUsed(Ability ability) => OnAbilityUsed?.Invoke(ability);

        /// <summary>Raise an animation request (invoked by <see cref="TriggerAnimationEffect"/>).</summary>
        internal void RequestAnimation(string trigger) => OnAnimationTriggered?.Invoke(trigger);
    }
}
