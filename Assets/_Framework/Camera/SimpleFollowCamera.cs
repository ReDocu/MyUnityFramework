using UnityEngine;

namespace Framework.Camera
{
    /// <summary>
    /// Follows a target at a fixed offset with optional smoothing, in <c>LateUpdate</c> to avoid
    /// jitter — a Cinemachine-free follow camera, filling the gap the corpus solved with
    /// Cinemachine prefabs. Generalized from RPG-master's <c>FollowCamera</c>.
    /// </summary>
    [AddComponentMenu("Framework/Camera/Simple Follow Camera")]
    public sealed class SimpleFollowCamera : MonoBehaviour
    {
        [SerializeField] private Transform _target;
        [SerializeField] private Vector3 _offset = new(0f, 5f, -10f);
        [Tooltip("Seconds to catch up to the target. 0 = snap instantly.")]
        [SerializeField, Min(0f)] private float _smoothTime = 0.2f;
        [SerializeField] private bool _lookAtTarget = true;

        private Vector3 _velocity;

        public Transform Target { get => _target; set => _target = value; }

        private void LateUpdate()
        {
            if (_target == null) return;

            Vector3 desired = _target.position + _offset;
            transform.position = _smoothTime > 0f
                ? Vector3.SmoothDamp(transform.position, desired, ref _velocity, _smoothTime)
                : desired;

            if (_lookAtTarget) transform.LookAt(_target);
        }
    }
}
