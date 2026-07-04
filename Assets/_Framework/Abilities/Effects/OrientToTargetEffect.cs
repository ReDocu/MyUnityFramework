using System;
using UnityEngine;

namespace Framework.Abilities
{
    /// <summary>
    /// Rotates the caster to face the targeted point (presentation-only). Lifted from RPG-master's
    /// <c>OrientToTargetEffect</c> (OrientToTargetEffect.cs, <c>transform.LookAt</c>), with a guard so a
    /// zero-distance point (e.g. self-targeting) does not trigger a <c>LookAt</c> error.
    /// </summary>
    [CreateAssetMenu(fileName = "OrientToTargetEffect", menuName = "Framework/Abilities/Effects/Orient To Target")]
    public class OrientToTargetEffect : EffectStrategy
    {
        public override void StartEffect(AbilityData data, Action onFinished)
        {
            Transform casterTransform = data.User.transform;
            Vector3 point = data.TargetedPoint;
            if ((point - casterTransform.position).sqrMagnitude > 1e-6f)
                casterTransform.LookAt(point);

            onFinished?.Invoke();
        }
    }
}
