using System.Collections.Generic;
using UnityEngine;

namespace Framework.Grid
{
    /// <summary>
    /// Offset-coordinate hex grid: 6 parity-dependent neighbours, uniform step cost, and
    /// odd-row-shifted world placement. Generalized from the hex variant of the Turn-Based-Strategy
    /// course so the same <see cref="GridSystem{T}"/>/pathfinding serve hex maps by swapping topology.
    /// </summary>
    public sealed class HexGridTopology : IGridTopology
    {
        public const int StepCost = 10;
        private const float RowSpacing = 0.75f;

        public IEnumerable<GridPosition> GetNeighbours(GridPosition position)
        {
            bool oddRow = (position.Z & 1) == 1;
            int diagX = oddRow ? 1 : -1;
            yield return position + new GridPosition(-1, 0);
            yield return position + new GridPosition(1, 0);
            yield return position + new GridPosition(0, 1);
            yield return position + new GridPosition(0, -1);
            yield return position + new GridPosition(diagX, 1);
            yield return position + new GridPosition(diagX, -1);
        }

        public int GetCost(GridPosition a, GridPosition b) => StepCost;

        public int Heuristic(GridPosition a, GridPosition b)
        {
            // Euclidean distance between cell centres in cell units — admissible for uniform step cost.
            Vector3 wa = GridToWorld(a, 1f, Vector3.zero);
            Vector3 wb = GridToWorld(b, 1f, Vector3.zero);
            return Mathf.RoundToInt(StepCost * Vector3.Distance(wa, wb));
        }

        public Vector3 GridToWorld(GridPosition position, float cellSize, Vector3 origin)
        {
            bool oddRow = (position.Z & 1) == 1;
            float x = (position.X + (oddRow ? 0.5f : 0f)) * cellSize;
            float z = position.Z * RowSpacing * cellSize;
            return origin + new Vector3(x, 0f, z);
        }

        public GridPosition WorldToGrid(Vector3 world, float cellSize, Vector3 origin)
        {
            Vector3 local = world - origin;
            int roughZ = Mathf.RoundToInt(local.z / (RowSpacing * cellSize));
            bool oddRow = (roughZ & 1) == 1;
            int roughX = Mathf.RoundToInt(local.x / cellSize - (oddRow ? 0.5f : 0f));
            var rough = new GridPosition(roughX, roughZ);

            // Refine: the true cell is the rough guess or whichever neighbour centre is closest.
            GridPosition best = rough;
            float bestDist = Vector3.Distance(local, GridToWorld(rough, cellSize, Vector3.zero));
            foreach (GridPosition neighbour in GetNeighbours(rough))
            {
                float dist = Vector3.Distance(local, GridToWorld(neighbour, cellSize, Vector3.zero));
                if (dist < bestDist) { bestDist = dist; best = neighbour; }
            }
            return best;
        }
    }
}
