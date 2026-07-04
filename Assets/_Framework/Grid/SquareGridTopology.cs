using System.Collections.Generic;
using UnityEngine;

namespace Framework.Grid
{
    /// <summary>
    /// Square grid on the XZ plane: 8-way (or 4-way) neighbours and octile distance costs
    /// (10 straight, 14 diagonal). The default topology, generalized from the Turn-Based-Strategy
    /// A* cost model.
    /// </summary>
    public sealed class SquareGridTopology : IGridTopology
    {
        public const int StraightCost = 10;
        public const int DiagonalCost = 14;

        private static readonly GridPosition[] EightWay =
        {
            new(1, 0), new(-1, 0), new(0, 1), new(0, -1),
            new(1, 1), new(1, -1), new(-1, 1), new(-1, -1)
        };

        private static readonly GridPosition[] FourWay =
        {
            new(1, 0), new(-1, 0), new(0, 1), new(0, -1)
        };

        public bool AllowDiagonals { get; }
        private readonly GridPosition[] _offsets;

        public SquareGridTopology(bool allowDiagonals = true)
        {
            AllowDiagonals = allowDiagonals;
            _offsets = allowDiagonals ? EightWay : FourWay;
        }

        public IEnumerable<GridPosition> GetNeighbours(GridPosition position)
        {
            foreach (GridPosition offset in _offsets) yield return position + offset;
        }

        public int GetCost(GridPosition a, GridPosition b)
        {
            int dx = Mathf.Abs(a.X - b.X);
            int dz = Mathf.Abs(a.Z - b.Z);
            return AllowDiagonals
                ? DiagonalCost * Mathf.Min(dx, dz) + StraightCost * Mathf.Abs(dx - dz)
                : StraightCost * (dx + dz);
        }

        public int Heuristic(GridPosition a, GridPosition b) => GetCost(a, b);

        public Vector3 GridToWorld(GridPosition position, float cellSize, Vector3 origin)
            => origin + new Vector3(position.X, 0f, position.Z) * cellSize;

        public GridPosition WorldToGrid(Vector3 world, float cellSize, Vector3 origin)
        {
            Vector3 local = world - origin;
            return new GridPosition(
                Mathf.RoundToInt(local.x / cellSize),
                Mathf.RoundToInt(local.z / cellSize));
        }
    }
}
