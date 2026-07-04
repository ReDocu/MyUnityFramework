using Framework.Grid;
using UnityEngine;

namespace Framework.Samples
{
    /// <summary>
    /// Draws the Tactics board with Gizmos by reading the driver's read-only state: wire cells for the
    /// whole grid, filled obstacles, the selected unit's reachable set, the current A* path, and the
    /// selected cell. Gizmo-based (renders in the Scene view, and in the Game view with Gizmos on) so no
    /// per-cell GameObjects or play loop are needed. The demo's answer to the Turn-Based-Strategy corpus'
    /// <c>GridSystemVisual</c> mesh grid, reduced to a dependency-free overlay.
    /// </summary>
    public sealed class GridRenderer : MonoBehaviour
    {
        [SerializeField] private TacticsDemoDriver _driver;
        [SerializeField] private Color _gridColor = new Color(1f, 1f, 1f, 0.25f);
        [SerializeField] private Color _obstacleColor = Color.red;
        [SerializeField] private Color _reachableColor = new Color(0f, 1f, 0f, 0.35f);
        [SerializeField] private Color _pathColor = Color.yellow;
        [SerializeField] private Color _selectedColor = Color.cyan;
        [SerializeField] private float _tileInset = 0.1f;

        private void OnDrawGizmos()
        {
            if (_driver == null) return;

            GridSystem<TacticsCell> grid = _driver.Grid;
            if (grid == null) return;

            float cellSize = grid.CellSize;
            var wireSize = new Vector3(cellSize, 0.02f, cellSize);
            var fillSize = new Vector3(cellSize - _tileInset, 0.02f, cellSize - _tileInset);

            foreach (GridPosition position in grid.AllPositions())
            {
                TacticsCell cell = grid.GetGridObject(position);
                Vector3 center = grid.GridToWorld(position);

                if (cell != null && !cell.IsWalkable)
                {
                    Gizmos.color = _obstacleColor;
                    Gizmos.DrawCube(center, fillSize);
                }
                else
                {
                    Gizmos.color = _gridColor;
                    Gizmos.DrawWireCube(center, wireSize);
                }
            }

            if (_driver.ReachableTiles != null)
            {
                Gizmos.color = _reachableColor;
                foreach (GridPosition position in _driver.ReachableTiles)
                    Gizmos.DrawCube(grid.GridToWorld(position), fillSize);
            }

            System.Collections.Generic.IReadOnlyList<GridPosition> path = _driver.CurrentPath;
            if (path != null && path.Count > 1)
            {
                Gizmos.color = _pathColor;
                Vector3 lift = Vector3.up * 0.1f;
                for (int i = 0; i < path.Count - 1; i++)
                    Gizmos.DrawLine(grid.GridToWorld(path[i]) + lift, grid.GridToWorld(path[i + 1]) + lift);
            }

            if (_driver.SelectedUnit != null)
            {
                Gizmos.color = _selectedColor;
                Gizmos.DrawWireCube(grid.GridToWorld(_driver.SelectedUnit.Cell), new Vector3(cellSize, 0.05f, cellSize));
            }
        }
    }
}
