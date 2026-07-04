using System.Collections.Generic;
using Framework.Combat;
using UnityEngine;

namespace Framework.Abilities
{
    /// <summary>
    /// Keeps only targets that expose Framework.Combat's <see cref="IDamageable"/> — the "by-component"
    /// filter — optionally excluding already-dead targets. New in the framework: realizes the general
    /// component-filter case against the Combat seam so damage/heal effects never touch inert objects
    /// (IDamageable.cs:11-21).
    /// </summary>
    [CreateAssetMenu(fileName = "DamageableFilter", menuName = "Framework/Abilities/Filters/Damageable")]
    public class DamageableFilter : FilterStrategy
    {
        [SerializeField] private bool _excludeDead = true;

        public override IEnumerable<GameObject> Filter(IEnumerable<GameObject> objectsToFilter)
        {
            foreach (GameObject candidate in objectsToFilter)
            {
                if (candidate == null) continue;

                // GetComponent (not TryGetComponent) for reliable interface resolution.
                var damageable = candidate.GetComponent<IDamageable>();
                if (damageable == null) continue;
                if (_excludeDead && damageable.IsDead) continue;

                yield return candidate;
            }
        }
    }
}
