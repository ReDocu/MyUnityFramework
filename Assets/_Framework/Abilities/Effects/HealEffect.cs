using System;
using Framework.Combat;
using UnityEngine;

namespace Framework.Abilities
{
    /// <summary>
    /// Restores health to every target through Framework.Combat's <see cref="IHealable"/> seam —
    /// the heal-side mirror of <see cref="DamageEffect"/>'s <see cref="IDamageable"/> lookup, split
    /// off rather than sign-branching like RPG-master's single <c>HealthEffect</c>
    /// (HealthEffect.cs:25-27).
    /// </summary>
    [CreateAssetMenu(fileName = "HealEffect", menuName = "Framework/Abilities/Effects/Heal")]
    public class HealEffect : EffectStrategy
    {
        [SerializeField] private float _healthChange = 20f;

        public override void StartEffect(AbilityData data, Action onFinished)
        {
            if (data.Targets != null)
            {
                foreach (GameObject target in data.Targets)
                {
                    if (target == null) continue;
                    if (target.TryGetComponent(out IHealable healable)) healable.Heal(_healthChange);
                }
            }

            onFinished?.Invoke();
        }
    }
}
