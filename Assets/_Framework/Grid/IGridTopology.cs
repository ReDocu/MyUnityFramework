using System.Collections.Generic;
using UnityEngine;

namespace Framework.Grid
{
    /// <summary>
    /// Pluggable grid shape: neighbour layout, step cost, heuristic, and world↔grid conversion.
    /// Swapping the topology turns one <see cref="GridSystem{T}"/> + one A* into square, hex, or
    /// custom grids — the generalization the corpus achieved only by forking whole projects
    /// (square / hex / multi-floor variants of the Turn-Based-Strategy course).
    /// </summary>
    public interface IGridTopology
    {
        /// <summary>Adjacent cells (may be out of bounds; the caller filters with the grid's IsValid).</summary>
        IEnumerable<GridPosition> GetNeighbours(GridPosition position);

        /// <summary>Movement cost between two adjacent cells (integer, e.g. 10 straight / 14 diagonal).</summary>
        int GetCost(GridPosition a, GridPosition b);

        /// <summary>Admissible A* heuristic between two cells.</summary>
        int Heuristic(GridPosition a, GridPosition b);

        Vector3 GridToWorld(GridPosition position, float cellSize, Vector3 origin);
        GridPosition WorldToGrid(Vector3 world, float cellSize, Vector3 origin);
    }
}
