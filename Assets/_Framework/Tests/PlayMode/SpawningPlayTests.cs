using System.Collections;
using System.Reflection;
using Framework.Pooling;
using Framework.Spawning;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Framework.Tests.PlayMode
{
    public class SpawningPlayTests
    {
        private static void SetField(object obj, string field, object value)
            => obj.GetType().GetField(field, BindingFlags.Instance | BindingFlags.NonPublic).SetValue(obj, value);

        [UnityTest]
        public IEnumerator WaveSpawner_SpawnFrom_PoolsInstance_AndStartsFollower()
        {
            var prefab = new GameObject("EnemyPrefab");
            prefab.AddComponent<WaypointFollower>();

            var wave = ScriptableObject.CreateInstance<WaveConfigSO>();
            SetField(wave, "<Prefabs>k__BackingField", new[] { prefab });
            SetField(wave, "<Count>k__BackingField", 1);
            SetField(wave, "<MoveSpeed>k__BackingField", 3f);
            SetField(wave, "<Waypoints>k__BackingField", new[] { new Vector3(5, 0, 0), new Vector3(10, 0, 0) });

            var spawnerGo = new GameObject("Spawner");
            var spawner = spawnerGo.AddComponent<WaveSpawner>();

            GameObject spawned = null;
            spawner.OnEnemySpawned += (go, w) => spawned = go;

            GameObject instance = spawner.SpawnFrom(wave);
            yield return null;

            Assert.IsNotNull(instance);
            Assert.IsTrue(instance.activeSelf);
            Assert.AreSame(instance, spawned);
            Assert.AreEqual(new Vector3(5, 0, 0), instance.transform.position); // follower moved to waypoint[0]

            if (PoolManager.HasInstance) UnityEngine.Object.DestroyImmediate(PoolManager.Instance.gameObject);
            UnityEngine.Object.DestroyImmediate(spawnerGo);
            UnityEngine.Object.DestroyImmediate(prefab);
            UnityEngine.Object.DestroyImmediate(wave);
        }

        [UnityTest]
        public IEnumerator WaveConfig_ResolvedCount_AndGetPrefab_RoundRobin()
        {
            var a = new GameObject("A");
            var b = new GameObject("B");
            var wave = ScriptableObject.CreateInstance<WaveConfigSO>();
            SetField(wave, "<Prefabs>k__BackingField", new[] { a, b });
            SetField(wave, "<Count>k__BackingField", 5);

            Assert.AreEqual(5, wave.ResolvedCount);
            Assert.AreSame(a, wave.GetPrefab(0));
            Assert.AreSame(b, wave.GetPrefab(1));
            Assert.AreSame(a, wave.GetPrefab(2)); // round-robin
            yield return null;

            UnityEngine.Object.DestroyImmediate(a);
            UnityEngine.Object.DestroyImmediate(b);
            UnityEngine.Object.DestroyImmediate(wave);
        }
    }
}
