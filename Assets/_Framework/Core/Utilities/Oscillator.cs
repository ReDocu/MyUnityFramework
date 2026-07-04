using UnityEngine;

namespace Framework.Core
{
    /// <summary>
    /// Moves a transform back and forth along a vector using a sine wave — moving
    /// platforms, floating pickups, hazards. Lifted from ProjectBoost's <c>Oscillator</c>
    /// and generalized (local/world space, phase offset).
    /// </summary>
    [AddComponentMenu("Framework/Core/Oscillator")]
    public class Oscillator : MonoBehaviour
    {
        [Tooltip("Full travel offset from the starting position, at the wave's peak.")]
        [SerializeField] private Vector3 _movementVector = new(0f, 3f, 0f);

        [Tooltip("Seconds for one full back-and-forth cycle.")]
        [SerializeField] private float _period = 2f;

        [Tooltip("Phase offset in cycles (0..1), to desync multiple oscillators.")]
        [Range(0f, 1f)] [SerializeField] private float _phaseOffset;

        [SerializeField] private bool _useLocalSpace = true;

        private Vector3 _startPosition;
        private float _timeBase;

        // OnEnable (not Start) so pooled/re-enabled objects re-anchor at their spawn position;
        // OnDisable snaps back to rest so a toggle mid-swing cannot drift the anchor.
        private void OnEnable()
        {
            _startPosition = _useLocalSpace ? transform.localPosition : transform.position;
            _timeBase = Time.time;
        }

        private void OnDisable()
        {
            if (_useLocalSpace) transform.localPosition = _startPosition;
            else transform.position = _startPosition;
        }

        private void Update()
        {
            if (_period <= Mathf.Epsilon) return;

            // 0..1 across a cycle, mapped to -1..1 via sine.
            float cycles = (Time.time - _timeBase) / _period + _phaseOffset;
            float sin = Mathf.Sin(cycles * Mathf.PI * 2f);
            float movementFactor = (sin + 1f) * 0.5f; // 0..1

            Vector3 offset = _movementVector * movementFactor;
            if (_useLocalSpace) transform.localPosition = _startPosition + offset;
            else transform.position = _startPosition + offset;
        }
    }
}
