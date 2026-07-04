using System.Collections.Generic;
using UnityEngine;

namespace Framework.Combat
{
    /// <summary>
    /// Base for anything that applies damage to targets — melee weapons, projectiles, hazards.
    /// Deduplicates hits per activation (so one swing hits each target once) and routes damage
    /// through <see cref="IHittable"/>/<see cref="IDamageable"/> rather than concrete types.
    /// Generalized from third-person's <c>WeaponDamage</c> (dedupe) and game-feel's <c>Bullet</c>
    /// (interface-driven lookup). Subclasses decide how targets are detected (triggers, raycasts).
    /// </summary>
    public abstract class DamageDealer : MonoBehaviour
    {
        [SerializeField] protected float _damage = 10f;
        [SerializeField] protected float _knockbackForce;

        // Lazily created — reference-type field initializers are unreliable for components
        // added in the editor (the managed constructor may not run).
        private HashSet<GameObject> _alreadyHit;
        private HashSet<GameObject> AlreadyHit => _alreadyHit ??= new HashSet<GameObject>();

        /// <summary>Set the damage and knockback for the next activation (e.g. from weapon stats).</summary>
        public void SetAttack(float damage, float knockbackForce = 0f)
        {
            _damage = damage;
            _knockbackForce = knockbackForce;
        }

        /// <summary>Clear the per-activation hit list; call when a new swing/activation begins.</summary>
        public void ResetHits() => AlreadyHit.Clear();

        protected virtual void OnEnable() => ResetHits();

        /// <summary>
        /// Apply this dealer's damage to <paramref name="target"/> at most once per activation.
        /// Returns true if the target had an <see cref="IHittable"/> or <see cref="IDamageable"/>.
        /// </summary>
        protected bool ApplyDamage(GameObject target, Vector3 hitPoint)
        {
            if (target == null || !AlreadyHit.Add(target)) return false;

            Vector3 direction = DamageInfo.Direction(transform.position, target.transform.position, transform.forward);
            var info = new DamageInfo(_damage, gameObject, hitPoint, direction, _knockbackForce);

            bool landed = false;
            if (target.TryGetComponent(out IHittable hittable))
            {
                hittable.TakeHit(info);
                landed = true;
            }
            if (target.TryGetComponent(out IDamageable damageable))
            {
                damageable.TakeDamage(info);
                landed = true;
            }
            return landed;
        }
    }
}
