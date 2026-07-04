using UnityEngine;

namespace Framework.Camera
{
    /// <summary>
    /// Transform-based screen shake using Perlin noise — smooth, decaying, and dependency-free.
    /// The corpus only ever shook via Cinemachine Impulse (not installed here), so this is the
    /// canonical package-free shake: it perturbs a target transform's local pose and restores it
    /// exactly when done. Runs on unscaled time by default so shakes play through hit-stop/pause.
    /// Put it on a dedicated pivot between the follow rig and the Camera so it never fights panning.
    /// </summary>
    [AddComponentMenu("Framework/Camera/Screen Shake")]
    public sealed class ScreenShake : MonoBehaviour, IScreenShake
    {
        [Tooltip("Transform to shake. Defaults to this component's transform.")]
        [SerializeField] private Transform _target;

        [SerializeField] private float _defaultAmplitude = 0.5f;
        [SerializeField] private float _defaultFrequency = 25f;
        [SerializeField, Min(0f)] private float _defaultDuration = 0.3f;

        [Tooltip("Degrees of roll shake per unit amplitude. 0 = positional only.")]
        [SerializeField] private float _rotationScale;

        [SerializeField] private bool _useUnscaledTime = true;
        [SerializeField] private AnimationCurve _falloff = AnimationCurve.Linear(0f, 1f, 1f, 0f);

        private float _amplitude, _frequency, _duration, _elapsed, _seed;
        private Vector3 _restLocalPos;
        private Quaternion _restLocalRot;

        public bool IsShaking { get; private set; }

        private Transform Target => _target != null ? _target : transform;

        /// <summary>Shake using the serialized default parameters.</summary>
        public void Shake() => Shake(_defaultAmplitude, _defaultFrequency, _defaultDuration);

        public void Shake(float amplitude, float frequency, float duration)
        {
            if (duration <= 0f) return;

            if (!IsShaking)
            {
                _restLocalPos = Target.localPosition;
                _restLocalRot = Target.localRotation;
            }

            _amplitude = amplitude;
            _frequency = frequency;
            _duration = duration;
            _elapsed = 0f;
            _seed = Random.value * 100f;
            IsShaking = true;
        }

        public void StopShake()
        {
            if (!IsShaking) return;
            Target.localPosition = _restLocalPos;
            Target.localRotation = _restLocalRot;
            IsShaking = false;
        }

        private void LateUpdate()
        {
            if (!IsShaking) return;

            _elapsed += _useUnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime;
            if (_elapsed >= _duration)
            {
                StopShake();
                return;
            }

            float damper = _falloff.Evaluate(_elapsed / _duration);
            float amp = _amplitude * damper;
            float t = _elapsed * _frequency;

            var offset = new Vector3(
                Mathf.PerlinNoise(_seed, t) * 2f - 1f,
                Mathf.PerlinNoise(_seed + 10f, t) * 2f - 1f,
                0f) * amp;
            Target.localPosition = _restLocalPos + offset;

            if (_rotationScale > 0f)
            {
                float roll = (Mathf.PerlinNoise(_seed + 20f, t) * 2f - 1f) * amp * _rotationScale;
                Target.localRotation = _restLocalRot * Quaternion.Euler(0f, 0f, roll);
            }
        }
    }
}
