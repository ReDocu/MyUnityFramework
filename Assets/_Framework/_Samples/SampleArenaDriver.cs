using Framework.Combat;
using UnityEngine;

namespace Framework.Samples
{
    /// <summary>
    /// Makes the demo self-run: every <see cref="_interval"/> seconds it deals damage to the target
    /// <see cref="Combat.Health"/> (triggering flash / knockback / screen-shake / hit-stop and the
    /// health bar), and when the target dies it restores it to full — so pressing Play immediately
    /// shows the whole Phase 2 stack working together without any input.
    /// </summary>
    public sealed class SampleArenaDriver : MonoBehaviour
    {
        [SerializeField] private Health _target;
        [SerializeField] private Transform _attacker;
        [SerializeField] private float _interval = 0.6f;
        [SerializeField] private float _damage = 12f;
        [SerializeField] private float _knockbackForce = 6f;

        private float _timer;

        /// <summary>Number of hits dealt — handy for verifying the demo is actually running.</summary>
        public int HitCount { get; private set; }

        private void Update()
        {
            if (_target == null) return;

            _timer += Time.deltaTime;
            if (_timer < _interval) return;
            _timer = 0f;

            DealHit();
        }

        /// <summary>
        /// Deal one hit now, or revive a dead target. Public synchronous entry point so
        /// verification scripts can drive the demo without editor focus. Returns true when
        /// a hit landed (false on revive or missing target).
        /// </summary>
        public bool DealHit()
        {
            if (_target == null) return false;

            if (_target.IsDead)
            {
                _target.ResetHealth();
                return false;
            }

            Vector3 sourcePosition = _attacker != null ? _attacker.position : transform.position;
            GameObject source = _attacker != null ? _attacker.gameObject : gameObject;

            DamageInfo info = DamageInfo.FromTo(
                _damage, source, sourcePosition, _target.Transform.position, transform.forward, _knockbackForce);
            _target.TakeDamage(in info);
            HitCount++;
            return true;
        }
    }
}
