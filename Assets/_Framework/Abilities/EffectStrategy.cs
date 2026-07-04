using System;
using UnityEngine;

namespace Framework.Abilities
{
    /// <summary>
    /// Abstract ScriptableObject base for an ability's consequence (the final pipeline stage), invoking a
    /// completion callback so effects can be sequenced or delayed. Lifted from RPG-master's
    /// <c>EffectStrategy</c> (EffectStrategy.cs).
    /// </summary>
    public abstract class EffectStrategy : ScriptableObject
    {
        /// <summary>Apply the effect using <paramref name="data"/>, calling <paramref name="onFinished"/> when done.</summary>
        public abstract void StartEffect(AbilityData data, Action onFinished);
    }
}
