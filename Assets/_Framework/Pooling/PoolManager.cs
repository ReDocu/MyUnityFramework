using System.Collections.Generic;
using Framework.Core;
using UnityEngine;

namespace Framework.Pooling
{
    /// <summary>
    /// Central object-pool service. One <see cref="PrefabPool"/> per prefab, created on
    /// demand. Use <see cref="Spawn"/>/<see cref="Despawn"/> as drop-in replacements for
    /// <c>Instantiate</c>/<c>Destroy</c> — the highest-value net-new system, since no
    /// example project pooled its projectiles, VFX or enemies.
    /// </summary>
    public sealed class PoolManager : PersistentSingleton<PoolManager>
    {
        private readonly Dictionary<GameObject, PrefabPool> _pools = new();

        // ---- Static convenience API -------------------------------------------------

        public static GameObject Spawn(GameObject prefab, Vector3 position, Quaternion rotation, Transform parent = null)
            => Instance.SpawnInternal(prefab, position, rotation, parent);

        public static GameObject Spawn(GameObject prefab, Transform parent = null)
            => Instance.SpawnInternal(prefab, Vector3.zero, Quaternion.identity, parent);

        /// <summary>Return a pooled instance to its pool. Safe on non-pooled objects (destroys them).</summary>
        public static void Despawn(GameObject instance)
        {
            if (instance == null) return;
            if (instance.TryGetComponent(out PooledInstance pi)) pi.Despawn();
            else Destroy(instance);
        }

        /// <summary>Return a pooled instance after <paramref name="delay"/> seconds.</summary>
        public static void Despawn(GameObject instance, float delay)
        {
            if (instance == null) return;
            CoroutineRunner.RunAfterDelay(delay, () => Despawn(instance));
        }

        /// <summary>Ensure a pool exists for <paramref name="prefab"/> and pre-instantiate <paramref name="count"/>.</summary>
        public static void Prewarm(GameObject prefab, int count, int maxSize = 1000)
            => Instance.GetOrCreatePool(prefab, count, maxSize).Prewarm(count);

        // ---- Instance implementation ------------------------------------------------

        private GameObject SpawnInternal(GameObject prefab, Vector3 position, Quaternion rotation, Transform parent)
        {
            if (prefab == null)
            {
                Debug.LogError("[PoolManager] Spawn called with a null prefab.");
                return null;
            }
            return GetOrCreatePool(prefab).Get(position, rotation, parent);
        }

        private PrefabPool GetOrCreatePool(GameObject prefab, int defaultCapacity = 10, int maxSize = 1000)
        {
            if (_pools.TryGetValue(prefab, out PrefabPool pool)) return pool;

            var container = new GameObject($"Pool ({prefab.name})").transform;
            container.SetParent(transform, false);
            pool = new PrefabPool(prefab, container, defaultCapacity, maxSize);
            _pools[prefab] = pool;
            return pool;
        }

        protected override void OnDestroy()
        {
            foreach (var pool in _pools.Values) pool.Clear();
            _pools.Clear();
            base.OnDestroy();
        }
    }
}
