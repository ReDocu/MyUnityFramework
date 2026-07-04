using System.Collections.Generic;
using System.Reflection;
using Framework.BuildingPlacement;
using Framework.Economy;
using NUnit.Framework;
using UnityEngine;

namespace Framework.Tests.EditMode
{
    // ---- PlacementMath -----------------------------------------------------

    public class PlacementMathTests
    {
        [Test]
        public void SnapToCell_RoundsToNearestCellCenter()
        {
            Vector3 snapped = PlacementMath.SnapToCell(new Vector3(1.2f, 0f, 2.9f), 1f, Vector3.zero);

            Assert.AreEqual(1f, snapped.x, 1e-4f);
            Assert.AreEqual(0f, snapped.y, 1e-4f);
            Assert.AreEqual(3f, snapped.z, 1e-4f);
        }

        [Test]
        public void SnapToCell_RespectsOriginAndCellSize()
        {
            // origin (10,0,-4), cellSize 2: x 13.3 -> round(1.65)=2 -> 4 -> +10 = 14;
            // z 1.1 -> round(2.55)=3 -> 6 -> -4 = 2; y preserved from the world point.
            Vector3 snapped = PlacementMath.SnapToCell(
                new Vector3(13.3f, 5f, 1.1f), 2f, new Vector3(10f, 0f, -4f));

            Assert.AreEqual(14f, snapped.x, 1e-4f);
            Assert.AreEqual(5f, snapped.y, 1e-4f, "Y must be preserved from the world point.");
            Assert.AreEqual(2f, snapped.z, 1e-4f);
        }

        [Test]
        public void HalfExtents_HalvesFullSize()
        {
            Vector3 half = PlacementMath.HalfExtents(new Vector3(4f, 6f, 8f));

            Assert.AreEqual(new Vector3(2f, 3f, 4f), half);
        }

        [Test]
        public void SnapToCell_AgreesWithSquareGridTopologyRoundTrip()
        {
            // Drift guard: SnapToCell deliberately mirrors Framework.Grid's square rounding
            // (WorldToGrid → GridToWorld) without a module dependency. If either side changes
            // its convention, this must fail.
            var topology = new Framework.Grid.SquareGridTopology();
            float[] cellSizes = { 0.5f, 1f, 2f };
            Vector3[] origins = { Vector3.zero, new(10f, 0f, -4f) };
            Vector3[] points = { new(1.2f, 3f, 2.9f), new(-7.6f, 0f, 5.49f), new(13.3f, 5f, 1.1f) };

            foreach (float cellSize in cellSizes)
            foreach (Vector3 origin in origins)
            foreach (Vector3 world in points)
            {
                Vector3 snapped = PlacementMath.SnapToCell(world, cellSize, origin);
                Framework.Grid.GridPosition cell = topology.WorldToGrid(world, cellSize, origin);
                Vector3 viaGrid = topology.GridToWorld(cell, cellSize, origin);

                Assert.AreEqual(viaGrid.x, snapped.x, 1e-4f, $"x drift at {world}, cell {cellSize}, origin {origin}");
                Assert.AreEqual(viaGrid.z, snapped.z, 1e-4f, $"z drift at {world}, cell {cellSize}, origin {origin}");
            }
        }
    }

    // ---- Placement rules ---------------------------------------------------

    public class AffordabilityRuleTests
    {
        private readonly List<Object> _created = new();

        private ResourceType NewType(string name)
        {
            var type = ScriptableObject.CreateInstance<ResourceType>();
            type.name = name;
            _created.Add(type);
            return type;
        }

        private BuildingDefinitionSO NewDefinition(ResourceCost cost)
        {
            var def = ScriptableObject.CreateInstance<BuildingDefinitionSO>();
            typeof(BuildingDefinitionSO)
                .GetField("<Cost>k__BackingField", BindingFlags.Instance | BindingFlags.NonPublic)
                .SetValue(def, cost);
            _created.Add(def);
            return def;
        }

        [TearDown]
        public void TearDown()
        {
            foreach (var obj in _created)
                if (obj != null) Object.DestroyImmediate(obj);
            _created.Clear();
        }

        [Test]
        public void AffordabilityRule_MirrorsStoreCanAfford()
        {
            var minerals = NewType("minerals");
            var cost = new ResourceCost(new[] { new ResourceAmount(minerals, 50) });
            var def = NewDefinition(cost);
            var rule = new AffordabilityRule();

            var rich = new ResourceStore(new[] { new ResourceAmount(minerals, 100) });
            var poor = new ResourceStore(new[] { new ResourceAmount(minerals, 10) });

            Assert.IsTrue(rule.IsSatisfied(new PlacementContext(Vector3.zero, def, rich)));
            Assert.AreEqual(rich.CanAfford(cost),
                rule.IsSatisfied(new PlacementContext(Vector3.zero, def, rich)));

            Assert.IsFalse(rule.IsSatisfied(new PlacementContext(Vector3.zero, def, poor)));
            Assert.AreEqual(poor.CanAfford(cost),
                rule.IsSatisfied(new PlacementContext(Vector3.zero, def, poor)));
        }

        [Test]
        public void AffordabilityRule_IsSatisfied_WhenNoStore()
        {
            var minerals = NewType("minerals");
            var def = NewDefinition(new ResourceCost(new[] { new ResourceAmount(minerals, 999) }));
            var rule = new AffordabilityRule();

            // No economy wired up ⇒ unconstrained (mirrors empty-rules ⇒ placeable).
            Assert.IsTrue(rule.IsSatisfied(new PlacementContext(Vector3.zero, def, null)));
        }
    }
}
