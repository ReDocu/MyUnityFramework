using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Framework.Abilities
{
    /// <summary>
    /// Mutable per-cast context threaded through the whole ability pipeline (caster, targeted point,
    /// resolved targets, cancellation, coroutine host). Modernized from RPG-master's <c>AbilityData</c>
    /// (AbilityData.cs): the Get/Set method pairs become properties, <c>RPG.Core.IAction</c> is dropped
    /// (cancellation now lives on <see cref="AbilityUser"/>), and <see cref="StartCoroutine"/> routes
    /// through the known <see cref="AbilityUser"/> MonoBehaviour instead of an arbitrary
    /// <c>user.GetComponent&lt;MonoBehaviour&gt;()</c> (AbilityData.cs:46).
    /// </summary>
    public class AbilityData
    {
        public AbilityData(AbilityUser caster)
        {
            Caster = caster;
        }

        /// <summary>The character casting the ability.</summary>
        public AbilityUser Caster { get; }

        /// <summary>Convenience accessor for the caster GameObject.</summary>
        public GameObject User => Caster.gameObject;

        /// <summary>World point the ability is aimed at (written by the targeting stage).</summary>
        public Vector3 TargetedPoint { get; set; }

        /// <summary>Resolved target set (written by targeting, narrowed by filters, read by effects).</summary>
        public IEnumerable<GameObject> Targets { get; set; }

        /// <summary>True once this cast has been cancelled; every async boundary must re-check it.</summary>
        public bool IsCancelled { get; private set; }

        /// <summary>Cancel this cast (called by <see cref="AbilityUser.CancelCurrent"/> or on a new cast).</summary>
        public void Cancel() => IsCancelled = true;

        /// <summary>Run a targeting/effect coroutine on the caster (ScriptableObjects cannot host coroutines).</summary>
        public Coroutine StartCoroutine(IEnumerator routine) => Caster.StartCoroutine(routine);
    }
}
