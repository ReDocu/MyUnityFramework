using Framework.Pooling;
using UnityEngine;

namespace Framework.Samples
{
    /// <summary>
    /// Sample pooled object: moves forward and returns itself to the pool after a lifetime via
    /// <see cref="PoolManager.Despawn(GameObject,float)"/> (which uses the Core CoroutineRunner).
    /// Demonstrates the Pooling module's <see cref="IPoolable"/> lifecycle — state is reset in
    /// <see cref="OnSpawned"/> rather than a constructor/OnEnable, because instances are reused.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class PooledProjectile : MonoBehaviour, IPoolable
    {
        [SerializeField] private float _speed = 6f;
        [SerializeField] private float _lifetime = 1.5f;

        public void OnSpawned() => PoolManager.Despawn(gameObject, _lifetime);

        public void OnDespawned() { }

        private void Update() => transform.position += Vector3.right * (_speed * Time.deltaTime);
    }
}
