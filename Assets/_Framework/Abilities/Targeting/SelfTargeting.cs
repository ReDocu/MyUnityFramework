using System;
using UnityEngine;

namespace Framework.Abilities
{
    /// <summary>
    /// Targets the caster itself (single-target buffs/heals). Lifted from RPG-master's
    /// <c>SelfTargeting</c> (SelfTargeting.cs); synchronous — resolves and calls
    /// <paramref name="onFinished"/> immediately, making it edit-mode unit-testable.
    /// </summary>
    [CreateAssetMenu(fileName = "SelfTargeting", menuName = "Framework/Abilities/Targeting/Self")]
    public class SelfTargeting : TargetingStrategy
    {
        public override void StartTargeting(AbilityData data, Action onFinished)
        {
            data.Targets = new[] { data.User };
            data.TargetedPoint = data.User.transform.position;
            onFinished?.Invoke();
        }
    }
}
