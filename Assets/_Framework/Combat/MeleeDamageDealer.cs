using UnityEngine;

namespace Framework.Combat
{
    /// <summary>
    /// Trigger-based melee damage: while this collider (set as a trigger) overlaps a target it
    /// deals damage once per activation. Enable/disable the GameObject or collider to bound a
    /// swing; <see cref="DamageDealer.ResetHits"/> runs on enable. 3D variant (OnTriggerEnter);
    /// mirror with <c>OnTriggerEnter2D</c> for 2D. Based on third-person's <c>WeaponDamage</c>.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public sealed class MeleeDamageDealer : DamageDealer
    {
        private void OnTriggerEnter(Collider other)
            => ApplyDamage(other.gameObject, other.ClosestPoint(transform.position));
    }
}
