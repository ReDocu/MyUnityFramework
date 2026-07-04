using System.Collections.Generic;
using Framework.Grid;
using Framework.Pathfinding;
using NUnit.Framework;

namespace Framework.Tests.EditMode
{
    public class PathfindingTests
    {
        private static GridPathGraph MakeGraph(int size, HashSet<GridPosition> blocked)
            => new GridPathGraph(
                new SquareGridTopology(),
                p => p.X >= 0 && p.Z >= 0 && p.X < size && p.Z < size,
                p => !blocked.Contains(p));

        [Test]
        public void AStar_FindsDiagonalPath_OnOpenGrid()
        {
            var graph = MakeGraph(5, new HashSet<GridPosition>());
            var path = AStar.FindPath(graph, new GridPosition(0, 0), new GridPosition(4, 4), out int cost);

            Assert.IsNotNull(path);
            Assert.AreEqual(new GridPosition(0, 0), path[0]);
            Assert.AreEqual(new GridPosition(4, 4), path[^1]);
            Assert.AreEqual(5, path.Count);       // 4 diagonal steps -> 5 nodes
            Assert.AreEqual(56, cost);            // 4 * 14
        }

        [Test]
        public void AStar_ReturnsNull_WhenFullyWalled()
        {
            var blocked = new HashSet<GridPosition>();
            for (int z = 0; z < 5; z++) blocked.Add(new GridPosition(2, z)); // solid wall on x=2
            var graph = MakeGraph(5, blocked);

            var path = AStar.FindPath(graph, new GridPosition(0, 0), new GridPosition(4, 4), out int cost);
            Assert.IsNull(path);
            Assert.AreEqual(0, cost);
        }

        [Test]
        public void AStar_RoutesAroundGap_InWall()
        {
            var blocked = new HashSet<GridPosition>();
            for (int z = 0; z < 4; z++) blocked.Add(new GridPosition(2, z)); // gap at (2,4)
            var graph = MakeGraph(5, blocked);

            var path = AStar.FindPath(graph, new GridPosition(0, 0), new GridPosition(4, 0), out _);
            Assert.IsNotNull(path);
            Assert.IsTrue(path.Contains(new GridPosition(2, 4)));
        }

        [Test]
        public void AStar_SameStartAndGoal_ReturnsSingleNode()
        {
            var graph = MakeGraph(5, new HashSet<GridPosition>());
            var path = AStar.FindPath(graph, new GridPosition(1, 1), new GridPosition(1, 1), out int cost);

            Assert.IsNotNull(path);
            Assert.AreEqual(1, path.Count);
            Assert.AreEqual(0, cost);
        }

        [Test]
        public void Bfs_GetReachable_CountsCellsWithinSteps()
        {
            var graph = MakeGraph(5, new HashSet<GridPosition>());
            // From a corner, 1 step (8-way) reaches start + 3 in-bounds neighbours.
            var reachable = BreadthFirst.GetReachable(graph, new GridPosition(0, 0), 1);
            Assert.AreEqual(4, reachable.Count);
        }

        [Test]
        public void GridPathGraph_For_UsesGridBoundsAndPayloadWalkability()
        {
            var grid = new GridSystem<bool>(4, 4, 1f, (g, p) => true); // all cells walkable
            var graph = GridPathGraph.For(grid, p => grid.GetGridObject(p));

            var path = AStar.FindPath(graph, new GridPosition(0, 0), new GridPosition(3, 3), out _);
            Assert.IsNotNull(path);
            Assert.AreEqual(new GridPosition(3, 3), path[^1]);
        }
    }
}
