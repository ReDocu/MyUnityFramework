using UnityEngine;
using UnityEngine.Pool;

namespace Framework.Pooling
{
    /// <summary>
    /// A reuse pool for one prefab, built on Unity's native <see cref="ObjectPool{T}"/>.
    /// Instances are kept inactive between uses; transform is set before activation so
    /// <see cref="IPoolable.OnSpawned"/> observers see the final position.
    /// </summary>
    public sealed class PrefabPool
    {
        private readonly GameObject _prefab;
        private readonly Transform _container;
        private readonly ObjectPool<GameObject> _pool;

        public int CountActive => _pool.CountActive;
        public int CountInactive => _pool.CountInactive;

        public PrefabPool(GameObject prefab, Transform container,
            int defaultCapacity = 10, int maxSize = 1000, bool collectionCheck = false)
        {
            _prefab = prefab;
            _container = container;
            _pool = new ObjectPool<GameObject>(
                createFunc: Create,
                actionOnGet: null,               // activation is handled in Get, after transform is set
                actionOnRelease: OnRelease,
                actionOnDestroy: OnDestroyInstance,
                collectionCheck: collectionCheck,
                defaultCapacity: defaultCapacity,
                maxSize: maxSize);
        }

        /// <summary>Take an instance, place it, activate it and fire OnSpawned.</summary>
        public GameObject Get(Vector3 position, Quaternion rotation, Transform parent = null)
        {
            GameObject go = _pool.Get(); // inactive
            Transform t = go.transform;
            if (parent != null) t.SetParent(parent, worldPositionStays: false);
            t.SetPositionAndRotation(position, rotation);
            go.SetActive(true);
            if (go.TryGetComponent(out PooledInstance instance)) instance.InvokeSpawned();
            return go;
        }

        /// <summary>Fire OnDespawned and return the instance to the pool.</summary>
        public void Release(GameObject instance)
        {
            if (instance == null) return;
            if (instance.TryGetComponent(out PooledInstance pi)) pi.InvokeDespawned();
            _pool.Release(instance);
        }

        /// <summary>Pre-instantiate <paramref name="count"/> instances to avoid first-use hitches.</summary>
        public void Prewarm(int count)
        {
            var buffer = new GameObject[count];
            for (int i = 0; i < count; i++) buffer[i] = _pool.Get();
            for (int i = 0; i < count; i++) _pool.Release(buffer[i]);
        }

        public void Clear() => _pool.Clear();

        private GameObject Create()
        {
            GameObject go = Object.Instantiate(_prefab, _container);
            PooledInstance instance = go.GetComponent<PooledInstance>();
            if (instance == null) instance = go.AddComponent<PooledInstance>();
            instance.Pool = this;
            go.SetActive(false);
            return go;
        }

        private void OnRelease(GameObject go)
        {
            if (go != null) go.SetActive(false);
        }

        private void OnDestroyInstance(GameObject go)
        {
            if (go != null) Object.Destroy(go);
        }
    }
}
