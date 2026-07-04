using System.Collections.Generic;
using UnityEngine;

namespace Framework.Abilities
{
    /// <summary>
    /// Abstract ScriptableObject base that narrows a target set (the middle pipeline stage, chained over
    /// <see cref="AbilityData.Targets"/>). Lifted from RPG-master's <c>FilterStrategy</c>
    /// (FilterStrategy.cs); implementations typically <c>yield return</c> so filtering stays lazy.
    /// </summary>
    public abstract class FilterStrategy : ScriptableObject
    {
        /// <summary>Return the subset of <paramref name="objectsToFilter"/> that passes this filter.</summary>
        public abstract IEnumerable<GameObject> Filter(IEnumerable<GameObject> objectsToFilter);
    }
}
