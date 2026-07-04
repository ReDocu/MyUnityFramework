using Framework.Camera;
using Framework.Combat;
using Framework.Feedback;
using UnityEngine;

namespace Framework.Samples
{
    /// <summary>
    /// Sample "one trigger → many feedbacks" glue: listens to a <see cref="Combat.Health"/>'s
    /// <see cref="Combat.Health.OnDamaged"/> event and fires Flash + Knockback + ScreenShake +
    /// HitStop together. Shows how Combat (logic) and Feedback/Camera (presentation) connect via
    /// events without any module depending on another.
    /// </summary>
    [RequireComponent(typeof(Health))]
    public sealed class HitFeedbackController : MonoBehaviour
    {
        [SerializeField] private Flash _flash;
        [SerializeField] private Knockback _knockback;
        [SerializeField] private ScreenShake _screenShake;

        [SerializeField] private float _knockbackThrust = 6f;
        [SerializeField] private float _shakeAmplitude = 0.4f;
        [SerializeField] private float _shakeFrequency = 25f;
        [SerializeField] private float _shakeDuration = 0.2f;
        [SerializeField] private float _hitStopDuration = 0.05f;

        private Health _health;

        private void Awake() => _health = GetComponent<Health>();
        private void OnEnable() => _health.OnDamaged += HandleDamaged;
        private void OnDisable() => _health.OnDamaged -= HandleDamaged;

        private void HandleDamaged(DamageInfo info)
        {
            if (_flash != null) _flash.StartFlash();

            if (_knockback != null)
            {
                if (info.Source != null)
                    _knockback.ApplyKnockbackFrom(info.Source.transform.position, _knockbackThrust);
                else
                    _knockback.ApplyKnockback(info.HitDirection, _knockbackThrust);
            }

            if (_screenShake != null)
                _screenShake.Shake(_shakeAmplitude, _shakeFrequency, _shakeDuration);

            HitStop.Stop(_hitStopDuration);
        }
    }
}
