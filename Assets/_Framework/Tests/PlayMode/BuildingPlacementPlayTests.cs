using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using Framework.BuildingPlacement;
using Framework.Core;
using Framework.Economy;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Framework.Tests.PlayMode
{
    public class BuildingPlacerTests
    {
        // A dedicated user layer so the overlap query never trips over other test colliders.
        private const int BlockingLayerIndex = 6;

        private readonly List<Object> _created = new();

        [TearDown]
        public void TearDown()
        {
            ServiceLocator.Clear();
            EventBusRegistry.ClearAllBuses();
            foreach (var obj in _created)
                if (obj != null) Object.DestroyImmediate(obj);
            _created.Clear();
        }

        // ---- helpers -------------------------------------------------------

        private T Track<T>(T obj) where T : Object
        {
            _created.Add(obj);
            return obj;
        }

        private static void SetField(object target, string field, object value)
            => target.GetType().GetField(field, BindingFlags.Instance | BindingFlags.NonPublic)
                .SetValue(target, value);

        private BuildingPlacer NewPlacer()
        {
            var go = Track(new GameObject("placer"));
            var placer = go.AddComponent<BuildingPlacer>();
            LayerMask mask = 1 << BlockingLayerIndex;
            SetField(placer, "_blockingLayers", mask);
            return placer;
        }

        private GameObject NewGhostPrefab()
        {
            // A cube gives us a Renderer for the ghost; its collider is disabled by BeginPlacement.
            return Track(GameObject.CreatePrimitive(PrimitiveType.Cube));
        }

        private GameObject NewBuildingPrefab() => Track(new GameObject("building"));

        private ResourceType NewType(string name)
        {
            var type = ScriptableObject.CreateInstance<ResourceType>();
            type.name = name;
            return Track(type);
        }

        private BuildingDefinitionSO NewDefinition(GameObject ghost, GameObject prefab, ResourceCost cost)
        {
            var def = ScriptableObject.CreateInstance<BuildingDefinitionSO>();
            SetField(def, "<GhostPrefab>k__BackingField", ghost);
            SetField(def, "<Prefab>k__BackingField", prefab);
            SetField(def, "<Cost>k__BackingField", cost);
            SetField(def, "<OverlapExtents>k__BackingField", Vector3.one); // 2x2x2 footprint
            return Track(def);
        }

        private GameObject SpawnBlocker(Vector3 position)
        {
            var blocker = Track(new GameObject("blocker"));
            blocker.layer = BlockingLayerIndex;
            blocker.transform.position = position;
            var box = blocker.AddComponent<BoxCollider>();
            box.size = Vector3.one;
            Physics.SyncTransforms();
            return blocker;
        }

        private static void AssertTintIs(BuildingPlacer placer, string colorFieldName)
        {
            var expected = (Color)typeof(BuildingPlacer)
                .GetField(colorFieldName, BindingFlags.Instance | BindingFlags.NonPublic)
                .GetValue(placer);
            Assert.AreEqual(expected, placer.CurrentTint);
        }

        // ---- tests ---------------------------------------------------------

        [UnityTest]
        public IEnumerator BeginPlacement_InstantiatesGhost()
        {
            var placer = NewPlacer();
            var def = NewDefinition(NewGhostPrefab(), NewBuildingPrefab(), default);
            yield return null; // OnEnable

            placer.BeginPlacement(def);
            yield return null;

            Assert.IsNotNull(placer.Ghost, "A ghost should exist after BeginPlacement.");
            Assert.IsNotNull(placer.Ghost.GetComponentInChildren<Renderer>(),
                "Ghost should carry a Renderer (from the GhostPrefab).");
        }

        [UnityTest]
        public IEnumerator CanPlace_ReturnsFalse_WhenOverlappingBlocker()
        {
            var placer = NewPlacer();
            var def = NewDefinition(NewGhostPrefab(), NewBuildingPrefab(), default);
            yield return null;

            placer.BeginPlacement(def);
            yield return null;

            Vector3 point = new Vector3(100f, 0f, 100f);
            SpawnBlocker(point);

            Assert.IsFalse(placer.CanPlace(point), "Overlapping a blocker must be non-placeable.");
            AssertTintIs(placer, "_invalidColor");
        }

        [UnityTest]
        public IEnumerator CanPlace_ReturnsTrue_OnClearGround()
        {
            var placer = NewPlacer();
            var def = NewDefinition(NewGhostPrefab(), NewBuildingPrefab(), default);
            yield return null;

            placer.BeginPlacement(def);
            yield return null;

            Assert.IsTrue(placer.CanPlace(new Vector3(50f, 0f, 50f)), "Clear ground must be placeable.");
            AssertTintIs(placer, "_validColor");
        }

        [UnityTest]
        public IEnumerator Commit_SpendsCost_InstantiatesBuilding_RaisesBuildingPlacedEvent()
        {
            var placer = NewPlacer();
            var minerals = NewType("minerals");
            var cost = new ResourceCost(new[] { new ResourceAmount(minerals, 50) });
            var def = NewDefinition(NewGhostPrefab(), NewBuildingPrefab(), cost);

            var store = new ResourceStore(new[] { new ResourceAmount(minerals, 100) });
            ServiceLocator.Register(store);

            int fired = 0;
            BuildingPlacedEvent captured = default;
            EventBus<BuildingPlacedEvent>.Subscribe(e => { fired++; captured = e; });

            yield return null;
            placer.BeginPlacement(def);
            yield return null;

            Vector3 point = new Vector3(50f, 0f, 50f);
            GameObject instance = placer.Commit(point);

            Assert.IsNotNull(instance, "Commit on a valid, affordable point returns the instance.");
            Track(instance);
            Assert.AreEqual(50, store.GetBalance(minerals), "Cost should be spent.");
            Assert.AreEqual(1, fired, "Exactly one BuildingPlacedEvent should fire.");
            Assert.AreSame(def, captured.Definition);
            Assert.AreSame(instance, captured.Instance);
            Assert.IsNull(placer.Ghost, "Ghost should be cleared after commit.");
        }

        [UnityTest]
        public IEnumerator Commit_Rejected_WhenUnaffordable()
        {
            var placer = NewPlacer();
            var minerals = NewType("minerals");
            var cost = new ResourceCost(new[] { new ResourceAmount(minerals, 50) });
            var def = NewDefinition(NewGhostPrefab(), NewBuildingPrefab(), cost);

            var store = new ResourceStore(new[] { new ResourceAmount(minerals, 10) }); // short
            ServiceLocator.Register(store);

            int fired = 0;
            EventBus<BuildingPlacedEvent>.Subscribe(_ => fired++);

            yield return null;
            placer.BeginPlacement(def);
            yield return null;

            GameObject instance = placer.Commit(new Vector3(50f, 0f, 50f));

            Assert.IsNull(instance, "An unaffordable commit is rejected.");
            Assert.AreEqual(10, store.GetBalance(minerals), "No currency should be spent on a rejected commit.");
            Assert.AreEqual(0, fired, "No event on a rejected commit.");
        }

        [UnityTest]
        public IEnumerator Commit_Rejected_WhenOverlappingBlocker()
        {
            var placer = NewPlacer();
            var minerals = NewType("minerals");
            var cost = new ResourceCost(new[] { new ResourceAmount(minerals, 50) });
            var def = NewDefinition(NewGhostPrefab(), NewBuildingPrefab(), cost);

            var store = new ResourceStore(new[] { new ResourceAmount(minerals, 100) }); // affordable
            ServiceLocator.Register(store);

            int fired = 0;
            EventBus<BuildingPlacedEvent>.Subscribe(_ => fired++);

            yield return null;
            placer.BeginPlacement(def);
            yield return null;

            Vector3 point = new Vector3(100f, 0f, 100f);
            SpawnBlocker(point);

            GameObject instance = placer.Commit(point);

            Assert.IsNull(instance, "An overlapping commit is rejected even when affordable.");
            Assert.AreEqual(100, store.GetBalance(minerals), "No spend when the point is invalid.");
            Assert.AreEqual(0, fired, "No event when the point is invalid.");
        }

        [UnityTest]
        public IEnumerator Cancel_DestroysGhost()
        {
            var placer = NewPlacer();
            var def = NewDefinition(NewGhostPrefab(), NewBuildingPrefab(), default);
            yield return null;

            placer.BeginPlacement(def);
            yield return null;
            Assert.IsNotNull(placer.Ghost);

            placer.Cancel();
            Assert.IsTrue(placer.Ghost == null, "Ghost reference should clear immediately on cancel.");

            yield return null; // let the Destroy complete

            Assert.IsFalse(placer.CanPlace(new Vector3(50f, 0f, 50f)),
                "CanPlace should no-op once placement is cancelled.");
            Assert.DoesNotThrow(() => placer.Cancel(), "Double-cancel must be safe.");
        }
    }
}
