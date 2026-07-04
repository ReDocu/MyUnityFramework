using Framework.Combat;
using UnityEngine;

namespace Framework.Abilities
{
    /// <summary>
    /// Launch contract for projectiles spawned by <see cref="SpawnProjectileEffect"/>, replacing
    /// RPG-master's concrete <c>Projectile.SetTarget</c> overloads (Projectile.cs:36-47). The projectile
    /// carries an immutable <see cref="DamageInfo"/> and is expected to apply it through
    /// <see cref="IDamageable"/> exactly like Combat's <c>DamageDealer</c> (DamageDealer.cs:53-56).
    /// </summary>
    public interface IAbilityProjectile
    {
        /// <summary>
        /// Arm the projectile with its damage payload and destination. <paramref name="target"/> may be
        /// null when the ability targets a point rather than a specific <see cref="IDamageable"/>.
        /// </summary>
        void Launch(in DamageInfo info, IDamageable target, Vector3 targetPoint);
    }
}
