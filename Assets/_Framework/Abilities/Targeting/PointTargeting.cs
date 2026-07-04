using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Framework.Abilities
{
    /// <summary>
    /// Mouse-point / delayed-click area targeting: shows a reticle, follows the aim ray, waits for a
    /// confirm press, then gathers every collider in a radius. Modernized from RPG-master's
    /// <c>DelayedClickTargeting</c> (DelayedClickTargeting.cs): drops the <c>PlayerController</c>
    /// enable-toggling and legacy <c>Input.GetMouseButton</c> in favour of the
    /// <see cref="IAbilityAimProvider"/> seam (AimRay / ConfirmPressed / CancelPressed), and runs its
    /// coroutine on the caster via <see cref="AbilityData.StartCoroutine"/> since ScriptableObjects
    /// cannot host coroutines. Honours <see cref="AbilityData.IsCancelled"/> and <c>aim.CancelPressed</c>.
    /// </summary>
    [CreateAssetMenu(fileName = "PointTargeting", menuName = "Framework/Abilities/Targeting/Point")]
    public class PointTargeting : TargetingStrategy
    {
        [SerializeField] private Texture2D _cursorTexture;
        [SerializeField] private Vector2 _cursorHotspot;
        [SerializeField] private LayerMask _layerMask;
        [SerializeField] private float _areaAffectRadius = 1f;
        [SerializeField] private Transform _reticlePrefab;

        // Runtime-only instance reused across casts. Shared-SO caveat: distinct casters share one
        // reticle asset; a game needing simultaneous reticles should author one strategy per caster.
        private Transform _reticleInstance;

        public override void StartTargeting(AbilityData data, Action onFinished)
        {
            var aim = data.Caster.GetComponent<IAbilityAimProvider>();
            if (aim == null)
            {
                Debug.LogWarning(
                    $"[PointTargeting] No {nameof(IAbilityAimProvider)} on caster " +
                    $"'{data.User.name}'; targeting skipped.", data.User);
                onFinished?.Invoke();
                return;
            }

            data.StartCoroutine(Targeting(data, aim, onFinished));
        }

        private IEnumerator Targeting(AbilityData data, IAbilityAimProvider aim, Action onFinished)
        {
            ShowReticle();
            if (_cursorTexture != null)
                Cursor.SetCursor(_cursorTexture, _cursorHotspot, CursorMode.Auto);

            while (!data.IsCancelled)
            {
                if (aim.CancelPressed)
                {
                    data.Cancel();
                    break;
                }

                if (Physics.Raycast(aim.AimRay, out RaycastHit hit, 1000f, _layerMask))
                {
                    if (_reticleInstance != null)
                        _reticleInstance.position = hit.point;

                    if (aim.ConfirmPressed)
                    {
                        data.TargetedPoint = hit.point;
                        data.Targets = GetGameObjectsInRadius(hit.point);
                        break;
                    }
                }

                yield return null;
            }

            HideReticle();
            if (_cursorTexture != null)
                Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);

            onFinished?.Invoke();
        }

        private void ShowReticle()
        {
            if (_reticlePrefab == null) return;

            if (_reticleInstance == null)
                _reticleInstance = Instantiate(_reticlePrefab);
            else
                _reticleInstance.gameObject.SetActive(true);

            _reticleInstance.localScale = new Vector3(_areaAffectRadius * 2f, 1f, _areaAffectRadius * 2f);
        }

        private void HideReticle()
        {
            if (_reticleInstance != null)
                _reticleInstance.gameObject.SetActive(false);
        }

        private IEnumerable<GameObject> GetGameObjectsInRadius(Vector3 point)
        {
            Collider[] overlaps = Physics.OverlapSphere(point, _areaAffectRadius);
            foreach (Collider overlap in overlaps)
                yield return overlap.gameObject;
        }
    }
}
