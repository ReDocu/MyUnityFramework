using UnityEngine;

namespace Framework.Combat
{
    /// <summary>
    /// Anything that can lose health and die. Merges urts' queryable property set
    /// (Max/Current/Transform) with the third-person/RPG death model. Damage dealers interact
    /// only through this interface, never a concrete <see cref="Health"/>, so any entity type
    /// (destructibles, shields, vehicles) can be damaged uniformly.
    /// </summary>
    public interface IDamageable
    {
        float MaxHealth { get; }
        float CurrentHealth { get; }
        bool IsDead { get; }

        /// <summary>Cached transform, so callers avoid a GetComponent round-trip.</summary>
        Transform Transform { get; }

        void TakeDamage(in DamageInfo info);
    }
}
