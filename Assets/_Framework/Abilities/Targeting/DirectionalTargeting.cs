using System;
using UnityEngine;

namespace Framework.Abilities
{
    /// <summary>
    /// Raycasts the caster's aim ray against a ground <see cref="LayerMask"/> and sets the targeted point
    /// with a ground offset. Modernized from RPG-master's <c>DirectionalTargeting</c>
    /// (DirectionalTargeting.cs): <c>PlayerController.GetMouseRay</c> is replaced by the
    /// <see cref="IAbilityAimProvider"/> seam resolved from the caster, keeping the Unity 6-safe
    /// <c>Physics.Raycast</c>. Fails gracefully (skips + finishes) when no aim provider is present.
    /// </summary>
    [CreateAssetMenu(fileName = "DirectionalTargeting", menuName = "Framework/Abilities/Targeting/Directional")]
    public class DirectionalTargeting : TargetingStrategy
    {
        [SerializeField] private LayerMask _layerMask;
        [SerializeField] private float _groundOffset = 1f;

        public override void StartTargeting(AbilityData data, Action onFinished)
        {
            // GetComponent (not TryGetComponent) for a single-provider interface lookup.
            var aim = data.Caster.GetComponent<IAbilityAimProvider>();
            if (aim == null)
            {
                Debug.LogWarning(
                    $"[DirectionalTargeting] No {nameof(IAbilityAimProvider)} on caster " +
                    $"'{data.User.name}'; targeting skipped.", data.User);
                onFinished?.Invoke();
                return;
            }

            Ray ray = aim.AimRay;
            if (Physics.Raycast(ray, out RaycastHit hit, 1000f, _layerMask))
            {
                float denom = Mathf.Approximately(ray.direction.y, 0f) ? 1f : ray.direction.y;
                data.TargetedPoint = hit.point + ray.direction * (_groundOffset / denom);
            }

            onFinished?.Invoke();
        }
    }
}
