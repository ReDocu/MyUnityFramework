using UnityEngine;

namespace Framework.Abilities
{
    /// <summary>
    /// The ability data asset and pipeline orchestrator: resource + cooldown gate -&gt; build an
    /// <see cref="AbilityData"/> context -&gt; targeting -&gt; filters -&gt; effects. Modernized from
    /// RPG-master's <c>Ability</c> (Ability.cs:10-64): reparented off GameDevTV's
    /// <c>ActionItem : InventoryItem</c> to a plain <see cref="ScriptableObject"/> (mirroring
    /// <c>CommandSO</c>), driven by the <see cref="IResourcePool"/> + <see cref="AbilityUser"/> seams
    /// instead of <c>GetComponent&lt;Mana&gt;</c>/<c>ActionScheduler</c>. Resource is spent and cooldown
    /// started only <em>after</em> targeting succeeds, so a cancelled cast never leaks resource
    /// (Ability.cs:21-22,49-53).
    /// </summary>
    [CreateAssetMenu(fileName = "Ability", menuName = "Framework/Abilities/Ability")]
    public class Ability : ScriptableObject
    {
        [field: SerializeField] public string DisplayName { get; private set; } = "Ability";
        [field: SerializeField] public Sprite Icon { get; private set; }
        [field: SerializeField] public float CooldownTime { get; private set; }
        [field: SerializeField] public float ManaCost { get; private set; }

        [SerializeField] private TargetingStrategy _targetingStrategy;
        [SerializeField] private FilterStrategy[] _filterStrategies;
        [SerializeField] private EffectStrategy[] _effectStrategies;

        /// <summary>
        /// Gate on cooldown + affordability, then begin (possibly async) targeting. Returns false without
        /// starting a cast if the ability is on cooldown or the caster cannot afford <see cref="ManaCost"/>.
        /// </summary>
        public bool TryUse(AbilityUser user)
        {
            if (user == null) return false;

            CooldownStore cooldowns = user.Cooldowns;
            if (cooldowns != null && cooldowns.GetTimeRemaining(this) > 0f) return false;

            IResourcePool resource = user.Resource;
            if (resource != null && !resource.HasEnough(ManaCost)) return false;

            var data = new AbilityData(user);
            user.BeginCast(data);

            if (_targetingStrategy != null)
                _targetingStrategy.StartTargeting(data, () => OnTargetAcquired(data));
            else
                OnTargetAcquired(data);

            return true;
        }

        private void OnTargetAcquired(AbilityData data)
        {
            if (data.IsCancelled) return;

            AbilityUser user = data.Caster;

            // Commit cost + cooldown only now that targeting has resolved (avoids resource leak on cancel).
            IResourcePool resource = user.Resource;
            if (resource != null && !resource.TrySpend(ManaCost)) return;

            user.Cooldowns?.StartCooldown(this, CooldownTime);
            user.NotifyAbilityUsed(this);

            ApplyFilters(data);

            if (_effectStrategies != null)
            {
                foreach (EffectStrategy effect in _effectStrategies)
                    effect?.StartEffect(data, EffectFinished);
            }
        }

        private void ApplyFilters(AbilityData data)
        {
            if (data.Targets == null || _filterStrategies == null) return;

            foreach (FilterStrategy filter in _filterStrategies)
            {
                if (filter != null)
                    data.Targets = filter.Filter(data.Targets);
            }
        }

        // Effects fire their own completion; the pipeline currently has no post-effect chaining.
        private void EffectFinished() { }
    }
}
