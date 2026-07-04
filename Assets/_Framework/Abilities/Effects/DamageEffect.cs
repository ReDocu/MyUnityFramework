using System;
using Framework.Combat;
using UnityEngine;

namespace Framework.Abilities
{
    /// <summary>
    /// Deals damage to every target through Framework.Combat's <see cref="IDamageable"/> seam. Modernized
    /// from RPG-master's <c>HealthEffect</c> negative-health branch (HealthEffect.cs:20-24) and
    /// <c>SpawnProjectileEffect</c>'s direct damage: builds an immutable <see cref="DamageInfo"/>
    /// (amount, source = caster, hit point, direction, knockback) and calls
    /// <c>TakeDamage(in DamageInfo)</c>, following <c>DamageDealer</c>'s per-target
    /// <c>TryGetComponent(out IDamageable)</c> idiom (DamageDealer.cs:53).
    /// </summary>
    [CreateAssetMenu(fileName = "DamageEffect", menuName = "Framework/Abilities/Effects/Damage")]
    public class DamageEffect : EffectStrategy
    {
        [SerializeField] private float _damage = 10f;
        [SerializeField] private float _knockbackForce;

        public override void StartEffect(AbilityData data, Action onFinished)
        {
            if (data.Targets != null)
            {
                Vector3 casterPos = data.User.transform.position;
                foreach (GameObject target in data.Targets)
                {
                    if (target == null) continue;
                    if (!target.TryGetComponent(out IDamageable damageable)) continue;

                    Vector3 hitPoint = target.transform.position;
                    DamageInfo info = DamageInfo.FromTo(
                        _damage, data.User, casterPos, hitPoint, data.User.transform.forward, _knockbackForce);
                    damageable.TakeDamage(in info);
                }
            }

            onFinished?.Invoke();
        }
    }
}
