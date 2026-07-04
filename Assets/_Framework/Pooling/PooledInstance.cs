using UnityEngine;

namespace Framework.Pooling
{
    /// <summary>
    /// Auto-attached tag that links a spawned instance back to its <see cref="PrefabPool"/>
    /// and caches the instance's <see cref="IPoolable"/> components. Lets any code return an
    /// object to the pool without knowing which pool it came from — call <see cref="Despawn"/>.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class PooledInstance : MonoBehaviour
    {
        private IPoolable[] _poolables;

        /// <summary>The pool this instance belongs to (set by the pool on creation).</summary>
        public PrefabPool Pool { get; internal set; }

        private IPoolable[] Poolables => _poolables ??= GetComponentsInChildren<IPoolable>(true);

        /// <summary>Return this instance to its pool (or destroy it if it has no pool).</summary>
        public void Despawn()
        {
            if (Pool != null) Pool.Release(gameObject);
            else Destroy(gameObject);
        }

        internal void InvokeSpawned()
        {
            var list = Poolables;
            for (int i = 0; i < list.Length; i++) list[i].OnSpawned();
        }

        internal void InvokeDespawned()
        {
            var list = Poolables;
            for (int i = 0; i < list.Length; i++) list[i].OnDespawned();
        }
    }
}
