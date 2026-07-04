using System;
using UnityEngine;

namespace Framework.Abilities
{
    /// <summary>
    /// Abstract ScriptableObject base for how an ability picks its targeted point and target set,
    /// invoking a completion callback once done (targeting may be asynchronous). Lifted from
    /// RPG-master's <c>TargetingStrategy</c> (TargetingStrategy.cs); the callback parameter is renamed
    /// <c>onFinished</c> for clarity.
    /// </summary>
    public abstract class TargetingStrategy : ScriptableObject
    {
        /// <summary>
        /// Resolve <see cref="AbilityData.TargetedPoint"/> / <see cref="AbilityData.Targets"/> and call
        /// <paramref name="onFinished"/> when complete (immediately for synchronous strategies).
        /// </summary>
        public abstract void StartTargeting(AbilityData data, Action onFinished);
    }
}
