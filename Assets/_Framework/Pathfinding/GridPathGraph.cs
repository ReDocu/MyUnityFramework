using System;
using System.Collections.Generic;
using Framework.Grid;

namespace Framework.Pathfinding
{
    /// <summary>
    /// Adapts a grid to <see cref="IPathGraph{GridPosition}"/> so A*/BFS can run on it. Neighbours,
    /// cost and heuristic come from the grid's <see cref="IGridTopology"/>; bounds and walkability
    /// are injected as predicates — so this is the ONLY coupling point between Pathfinding and Grid
    /// (Grid itself never references Pathfinding).
    /// </summary>
    public sealed class GridPathGraph : IPathGraph<GridPosition>
    {
        private readonly IGridTopology _topology;
        private readonly Func<GridPosition, bool> _inBounds;
        private readonly Func<GridPosition, bool> _isWalkable;

        public GridPathGraph(IGridTopology topology, Func<GridPosition, bool> inBounds, Func<GridPosition, bool> isWalkable)
        {
            _topology = topology ?? throw new ArgumentNullException(nameof(topology));
            _inBounds = inBounds ?? throw new ArgumentNullException(nameof(inBounds));
            _isWalkable = isWalkable ?? (_ => true);
        }

        /// <summary>Build a graph from an existing <see cref="GridSystem{T}"/> plus a walkability predicate.</summary>
        public static GridPathGraph For<T>(GridSystem<T> grid, Func<GridPosition, bool> isWalkable)
            => new(grid.Topology, grid.IsValid, isWalkable);

        public IEnumerable<GridPosition> GetNeighbours(GridPosition node)
        {
            foreach (GridPosition neighbour in _topology.GetNeighbours(node))
                if (_inBounds(neighbour)) yield return neighbour;
        }

        public int GetCost(GridPosition a, GridPosition b) => _topology.GetCost(a, b);
        public int Heuristic(GridPosition a, GridPosition b) => _topology.Heuristic(a, b);
        public bool IsWalkable(GridPosition node) => _isWalkable(node);
    }
}
