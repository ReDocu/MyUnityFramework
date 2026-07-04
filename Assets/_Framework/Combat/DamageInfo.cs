using UnityEngine;

namespace Framework.Combat
{
    /// <summary>
    /// Immutable description of a single hit, passed to <see cref="IDamageable.TakeDamage"/> and
    /// <see cref="IHittable.TakeHit"/>. Consolidates the loose parameters the example corpus
    /// scattered across signatures (game-feel's <c>dir/amount/thrust</c>, RPG's <c>instigator/damage</c>)
    /// so new fields (damage type, crit…) can be added without breaking every dealer.
    /// </summary>
    public readonly struct DamageInfo
    {
        /// <summary>How much health to remove.</summary>
        public readonly float Amount;

        /// <summary>The GameObject that caused the damage (attacker / projectile owner), if any.</summary>
        public readonly GameObject Source;

        /// <summary>World-space contact point.</summary>
        public readonly Vector3 HitPoint;

        /// <summary>Normalized direction the hit pushes the victim.</summary>
        public readonly Vector3 HitDirection;

        /// <summary>Optional knockback magnitude for feedback systems to consume.</summary>
        public readonly float KnockbackForce;

        public DamageInfo(float amount, GameObject source = null, Vector3 hitPoint = default,
            Vector3 hitDirection = default, float knockbackForce = 0f)
        {
            Amount = amount;
            Source = source;
            HitPoint = hitPoint;
            HitDirection = hitDirection;
            KnockbackForce = knockbackForce;
        }

        /// <summary>
        /// Normalized <paramref name="from"/>→<paramref name="to"/>, or <paramref name="fallback"/>
        /// when the points coincide — the one knockback-direction rule shared by dealers and effects.
        /// </summary>
        public static Vector3 Direction(Vector3 from, Vector3 to, Vector3 fallback)
        {
            Vector3 delta = to - from;
            return delta.sqrMagnitude > 1e-6f ? delta.normalized : fallback;
        }

        /// <summary>
        /// Build a hit at <paramref name="hitPoint"/> whose direction points from
        /// <paramref name="origin"/> toward the hit point (see <see cref="Direction"/>).
        /// </summary>
        public static DamageInfo FromTo(float amount, GameObject source, Vector3 origin,
            Vector3 hitPoint, Vector3 fallbackDirection, float knockbackForce = 0f)
            => new(amount, source, hitPoint, Direction(origin, hitPoint, fallbackDirection), knockbackForce);
    }
}
