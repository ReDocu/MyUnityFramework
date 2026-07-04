using System.Collections.Generic;
using System.Linq;
using Framework.Grid;
using NUnit.Framework;
using UnityEngine;

namespace Framework.Tests.EditMode
{
    public class GridPositionTests
    {
        [Test]
        public void Equality_And_Operators_Work()
        {
            Assert.AreEqual(new GridPosition(2, 3), new GridPosition(2, 3));
            Assert.AreNotEqual(new GridPosition(2, 3), new GridPosition(3, 2));
            Assert.AreEqual(new GridPosition(3, 5), new GridPosition(1, 2) + new GridPosition(2, 3));
            Assert.AreEqual(new GridPosition(1, 1), new GridPosition(3, 4) - new GridPosition(2, 3));
        }

        [Test]
        public void WorksAsDictionaryKey()
        {
            var map = new Dictionary<GridPosition, int> { [new GridPosition(1, 1)] = 42 };
            Assert.AreEqual(42, map[new GridPosition(1, 1)]);
            Assert.IsFalse(map.ContainsKey(new GridPosition(2, 2)));
        }
    }

    public class GridSystemTests
    {
        [Test]
        public void Factory_Populates_AndAccessorsWork()
        {
            var grid = new GridSystem<string>(3, 4, 1f, (g, p) => $"{p.X},{p.Z}");

            Assert.AreEqual(3, grid.Width);
            Assert.AreEqual(4, grid.Height);
            Assert.AreEqual("2,3", grid.GetGridObject(new GridPosition(2, 3)));
            Assert.AreEqual(12, grid.AllPositions().Count());
        }

        [Test]
        public void IsValid_ChecksBounds()
        {
            var grid = new GridSystem<int>(3, 3, 1f, (g, p) => 0);
            Assert.IsTrue(grid.IsValid(new GridPosition(0, 0)));
            Assert.IsTrue(grid.IsValid(new GridPosition(2, 2)));
            Assert.IsFalse(grid.IsValid(new GridPosition(3, 0)));
            Assert.IsFalse(grid.IsValid(new GridPosition(-1, 0)));
        }

        [Test]
        public void Square_WorldRoundTrip()
        {
            var grid = new GridSystem<int>(5, 5, 2f, (g, p) => 0);
            var gp = new GridPosition(3, 4);
            Vector3 world = grid.GridToWorld(gp);
            Assert.AreEqual(new Vector3(6, 0, 8), world);
            Assert.AreEqual(gp, grid.WorldToGrid(world));
        }
    }

    public class TopologyTests
    {
        [Test]
        public void Square_EightWay_HasEightNeighbours_OctileCost()
        {
            var topo = new SquareGridTopology(allowDiagonals: true);
            Assert.AreEqual(8, topo.GetNeighbours(new GridPosition(5, 5)).Count());
            // (0,0)->(3,3): 3 diagonals = 3*14 = 42
            Assert.AreEqual(42, topo.GetCost(new GridPosition(0, 0), new GridPosition(3, 3)));
        }

        [Test]
        public void Square_FourWay_HasFourNeighbours_ManhattanCost()
        {
            var topo = new SquareGridTopology(allowDiagonals: false);
            Assert.AreEqual(4, topo.GetNeighbours(new GridPosition(5, 5)).Count());
            // (0,0)->(2,1): (2+1)*10 = 30
            Assert.AreEqual(30, topo.GetCost(new GridPosition(0, 0), new GridPosition(2, 1)));
        }

        [Test]
        public void Hex_HasSixNeighbours_AndWorldRoundTrip()
        {
            var topo = new HexGridTopology();
            Assert.AreEqual(6, topo.GetNeighbours(new GridPosition(4, 4)).Count());

            var gp = new GridPosition(3, 5);
            Vector3 world = topo.GridToWorld(gp, 2f, Vector3.zero);
            Assert.AreEqual(gp, topo.WorldToGrid(world, 2f, Vector3.zero));
        }
    }
}
