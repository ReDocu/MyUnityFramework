using System;
using System.Collections;
using UnityEngine;

namespace Framework.Feedback
{
    /// <summary>
    /// Applies a physics impulse to a <see cref="Rigidbody2D"/> for a short window, then zeroes
    /// its velocity. A decoupled feedback primitive: combat (or anything) calls it, it never
    /// references combat. Merges the two corpus knockbacks — the game-feel start/end events with
    /// the 2D-RPG <c>IsKnockedBack</c> state flag — and uses Unity 6's <c>linearVelocity</c>.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    [DisallowMultipleComponent]
    public class Knockback : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float _knockbackTime = 0.2f;
        [Tooltip("Multiply thrust by the rigidbody's mass so heavier bodies move the same distance.")]
        [SerializeField] private bool _scaleByMass = true;

        public bool IsKnockedBack { get; private set; }
        public event Action OnKnockbackStart;
        public event Action OnKnockbackEnd;

        private Rigidbody2D _body;
        private Coroutine _routine;

        private void Awake() => _body = GetComponent<Rigidbody2D>();

        /// <summary>Push the body along <paramref name="direction"/> with the given thrust.</summary>
        public void ApplyKnockback(Vector2 direction, float thrust)
        {
            if (_body == null) _body = GetComponent<Rigidbody2D>();

            Vector2 force = direction.normalized * thrust * (_scaleByMass ? _body.mass : 1f);
            _body.AddForce(force, ForceMode2D.Impulse);

            IsKnockedBack = true;
            OnKnockbackStart?.Invoke();

            if (_routine != null) StopCoroutine(_routine);
            _routine = StartCoroutine(KnockRoutine());
        }

        /// <summary>Push the body away from a world-space source point.</summary>
        public void ApplyKnockbackFrom(Vector2 sourcePosition, float thrust)
            => ApplyKnockback((Vector2)transform.position - sourcePosition, thrust);

        private IEnumerator KnockRoutine()
        {
            yield return new WaitForSeconds(_knockbackTime);
            if (_body != null) _body.linearVelocity = Vector2.zero;
            IsKnockedBack = false;
            OnKnockbackEnd?.Invoke();
            _routine = null;
        }
    }
}
