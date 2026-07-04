using System.Collections;
using Framework.Pooling;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Framework.Tests.PlayMode
{
    // Counts pool lifecycle callbacks so we can prove IPoolable wiring fires.
    public class SpawnCounter : MonoBehaviour, IPoolable
    {
        public int Spawned;
        public int Despawned;
        public void OnSpawned() => Spawned++;
        public void OnDespawned() => Despawned++;
    }

    public class PoolingTests
    {
        private GameObject _prefab;

        [SetUp]
        public void SetUp()
        {
            _prefab = new GameObject("PoolPrefab");
            _prefab.AddComponent<SpawnCounter>();
        }

        [TearDown]
        public void TearDown()
        {
            if (PoolManager.HasInstance)
                UnityEngine.Object.DestroyImmediate(PoolManager.Instance.gameObject);
            if (_prefab != null)
                UnityEngine.Object.DestroyImmediate(_prefab);
        }

        [UnityTest]
        public IEnumerator Spawn_Despawn_ReusesInstance_AndFiresCallbacks()
        {
            GameObject a = PoolManager.Spawn(_prefab, Vector3.one, Quaternion.identity);
            Assert.IsNotNull(a);
            Assert.IsTrue(a.activeSelf);

            var counter = a.GetComponent<SpawnCounter>();
            Assert.AreEqual(1, counter.Spawned, "OnSpawned should fire on first spawn.");

            PoolManager.Despawn(a);
            yield return null;

            Assert.IsFalse(a.activeSelf, "Despawned instance should be deactivated, not destroyed.");
            Assert.AreEqual(1, counter.Despawned, "OnDespawned should fire on despawn.");

            GameObject b = PoolManager.Spawn(_prefab);
            Assert.AreSame(a, b, "Pool should reuse the released instance.");
            Assert.AreEqual(2, counter.Spawned, "OnSpawned should fire again on reuse.");
            yield return null;
        }

        [UnityTest]
        public IEnumerator Prewarm_ThenSpawn_Succeeds()
        {
            PoolManager.Prewarm(_prefab, 3);
            yield return null;

            GameObject a = PoolManager.Spawn(_prefab);
            Assert.IsNotNull(a);
            Assert.IsTrue(a.activeSelf);
            yield return null;
        }
    }
}
