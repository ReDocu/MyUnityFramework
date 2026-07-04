using UnityEngine;

namespace Framework.Combat
{
    /// <summary>
    /// Switches a rigged character between animated and physics-driven (ragdoll) states by
    /// toggling child rigidbodies/colliders and disabling the animator + movement components.
    /// Generalized from third-person-combat's <c>Ragdoll</c> (the corpus' only one): the hard
    /// <c>CharacterController</c> reference becomes a serialized <see cref="Behaviour"/> list, and
    /// bone selection by tag is optional (empty tag = every child body).
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class Ragdoll : MonoBehaviour
    {
        [SerializeField] private Animator _animator;

        [Tooltip("Behaviours to disable while ragdolled (movement controller, AI, etc.).")]
        [SerializeField] private Behaviour[] _componentsToDisable;

        [Tooltip("Only bodies/colliders with this tag are toggled. Leave empty to toggle all children.")]
        [SerializeField] private string _boneTag = "";

        private Collider[] _colliders;
        private Rigidbody[] _bodies;
        private bool _cached;

        private void Start() => ToggleRagdoll(false);

        private void EnsureCache()
        {
            if (_cached) return;
            _colliders = GetComponentsInChildren<Collider>(true);
            _bodies = GetComponentsInChildren<Rigidbody>(true);
            _cached = true;
        }

        /// <summary>Enable (true) or disable (false) the ragdoll physics state.</summary>
        public void ToggleRagdoll(bool enabled)
        {
            EnsureCache();
            bool useTag = !string.IsNullOrEmpty(_boneTag);

            foreach (Collider col in _colliders)
                if (!useTag || col.CompareTag(_boneTag))
                    col.enabled = enabled;

            foreach (Rigidbody body in _bodies)
                if (!useTag || body.CompareTag(_boneTag))
                {
                    body.isKinematic = !enabled;
                    body.useGravity = enabled;
                }

            if (_animator != null) _animator.enabled = !enabled;

            if (_componentsToDisable != null)
                foreach (Behaviour behaviour in _componentsToDisable)
                    if (behaviour != null) behaviour.enabled = !enabled;
        }
    }
}
