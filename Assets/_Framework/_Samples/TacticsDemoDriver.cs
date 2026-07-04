using System;
using System.Collections;
using System.Collections.Generic;
using Framework.Commands;
using Framework.Grid;
using Framework.Pathfinding;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Framework.Samples
{
    /// <summary>
    /// Scene orchestrator that owns the <see cref="GridSystem{TGridObject}"/>, the
    /// <see cref="GridPathGraph"/>, the <see cref="Framework.Commands.TurnSystem"/>, the unit roster and
    /// the selection / move / turn flow. A plain injected MonoBehaviour (no singleton) exposing every
    /// interaction as a public, synchronous method, so the demo is verifiable with the editor unfocused.
    /// Consolidates the Turn-Based-Strategy corpus' <c>LevelGrid</c> + <c>UnitActionSystem</c> +
    /// <c>TurnSystem</c> + <c>EnemyAI</c> into one de-singletoned coordinator over the framework APIs:
    /// static <see cref="AStar"/>, <see cref="BreadthFirst"/> range queries, and a synchronous enemy round.
    /// </summary>
    public sealed class TacticsDemoDriver : MonoBehaviour
    {
        [SerializeField, Min(1)] private int _width = 8;
        [SerializeField, Min(1)] private int _height = 8;
        [SerializeField, Tooltip("CRITICAL: 0 makes WorldToGrid divide by zero.")] private float _cellSize = 1f;
        [SerializeField] private Vector3 _origin = Vector3.zero;
        [SerializeField, Min(1)] private int _sideCount = 2;
        [SerializeField] private bool _allowDiagonals = true;
        [SerializeField, Tooltip("Cells to mark IsWalkable = false (x -> X, y -> Z).")] private Vector2Int[] _obstacles;
        [SerializeField, Tooltip("Unit roster: player side 0, enemy side 1.")] private TacticsUnit[] _units;
        [SerializeField] private GridRenderer _renderer;
        [SerializeField, Tooltip("Pacing for the coroutine enemy turn (focused demo only).")] private float _enemyThinkDelay = 0.4f;

        private IPathGraph<GridPosition> _graph;
        private MoveCommand _moveCommand;

        /// <summary>The board's cell grid; <c>null</c> until <see cref="Initialize"/> runs.</summary>
        public GridSystem<TacticsCell> Grid { get; private set; }

        /// <summary>The turn tracker.</summary>
        public TurnSystem Turns { get; private set; }

        /// <summary>The currently selected active-side unit, or <c>null</c>.</summary>
        public TacticsUnit SelectedUnit { get; private set; }

        /// <summary>Tiles the selected unit can currently reach (excludes its own cell); empty when nothing is selected.</summary>
        public IReadOnlyCollection<GridPosition> ReachableTiles { get; private set; } = Array.Empty<GridPosition>();

        /// <summary>The most recently walked A* path (start .. goal), or <c>null</c>.</summary>
        public IReadOnlyList<GridPosition> CurrentPath { get; private set; }

        /// <summary>Number of <see cref="Framework.Commands.TurnSystem.TurnChanged"/> events observed — a verification counter.</summary>
        public int TurnChangedCount { get; private set; }

        /// <summary>The gizmo renderer wired to this driver (read-only accessor for the sample wiring).</summary>
        public GridRenderer Renderer => _renderer;

        /// <summary>Configured pacing (seconds) for the coroutine enemy turn.</summary>
        public float EnemyThinkDelay => _enemyThinkDelay;

        private void Start() => Initialize();

        /// <summary>
        /// Build the grid, obstacles, path graph, turn system, unit placement and command dispatcher.
        /// Idempotent: a no-op once the grid exists (runtime state is not serialized, so it rebuilds on load).
        /// </summary>
        public void Initialize()
        {
            if (Grid != null) return;

            var topology = new SquareGridTopology(_allowDiagonals);
            Grid = new GridSystem<TacticsCell>(_width, _height, _cellSize, (g, p) => new TacticsCell(p), topology, _origin);

            if (_obstacles != null)
            {
                foreach (Vector2Int obstacle in _obstacles)
                {
                    var cell = new GridPosition(obstacle.x, obstacle.y);
                    if (Grid.IsValid(cell)) Grid.GetGridObject(cell).IsWalkable = false;
                }
            }

            // Built once; the predicate closes over mutable TacticsCell state (occupancy changes as units move).
            _graph = GridPathGraph.For(Grid, IsWalkableCell);

            if (_units != null)
            {
                foreach (TacticsUnit unit in _units)
                {
                    if (unit == null) continue;

                    var cell = new GridPosition(unit.StartCell.x, unit.StartCell.y);
                    unit.Init(cell, Grid.GridToWorld(cell));
                    if (Grid.IsValid(cell)) Grid.GetGridObject(cell).Occupant = unit;

                    if (unit.Move != null)
                    {
                        unit.Move.Init(unit);
                        unit.Move.Bind(Grid, _graph);
                    }
                }
            }

            Turns = new TurnSystem(_sideCount);
            Turns.TurnChanged += OnTurnChanged;

            _moveCommand = new MoveCommand(Grid);
        }

        /// <summary>Select an active-side unit. Rejects null and units whose side is not the active side.</summary>
        public bool SelectUnit(TacticsUnit unit)
        {
            if (unit == null || Turns == null || unit.Side != Turns.ActiveSide) return false;

            SelectedUnit = unit;
            RecomputeReachable();
            return true;
        }

        /// <summary>Select the unit occupying <paramref name="cell"/> (subject to the same active-side gating).</summary>
        public bool SelectAt(GridPosition cell)
        {
            if (Grid == null || !Grid.IsValid(cell)) return false;
            return SelectUnit(Grid.GetGridObject(cell).Occupant);
        }

        /// <summary>Validate and dispatch a move of the selected unit to <paramref name="target"/> via <see cref="MoveCommand"/>.</summary>
        public bool TryMoveSelectedTo(GridPosition target)
        {
            if (SelectedUnit == null || _moveCommand == null) return false;

            var context = new CommandContext<TacticsUnit>(SelectedUnit, Grid.GridToWorld(target));
            if (!_moveCommand.CanExecute(context)) return false;

            _moveCommand.Execute(context);
            CurrentPath = SelectedUnit.Move.Path;
            return true;
        }

        /// <summary>Finish the selected unit's in-progress move synchronously, then refresh the reachable set.</summary>
        public void CompleteActiveMove()
        {
            if (SelectedUnit != null && SelectedUnit.Move != null) SelectedUnit.Move.CompleteImmediately();
            RecomputeReachable();
        }

        /// <summary>
        /// Advance to the enemy side, run its round synchronously, then return to the player side — one
        /// full round per call (so <see cref="TurnChangedCount"/> rises by two and the turn number by one).
        /// </summary>
        public void EndTurn()
        {
            if (Turns == null) return;

            Turns.NextTurn();
            if (!Turns.IsFirstSide) RunEnemyTurn();
            Turns.NextTurn();

            SelectedUnit = null;
            RecomputeReachable();
        }

        /// <summary>
        /// Paced variant of <see cref="EndTurn"/> for the focused human demo: yields
        /// <see cref="_enemyThinkDelay"/> before the enemy round. Correctness is proven by the synchronous
        /// <see cref="EndTurn"/>; this only exists to make the enemy turn watchable.
        /// </summary>
        public IEnumerator EndTurnAnimated()
        {
            if (Turns == null) yield break;

            Turns.NextTurn();
            if (!Turns.IsFirstSide)
            {
                yield return new WaitForSeconds(_enemyThinkDelay);
                RunEnemyTurn();
            }
            Turns.NextTurn();

            SelectedUnit = null;
            RecomputeReachable();
        }

        /// <summary>
        /// Move every active-side unit toward the nearest enemy unit: score reachable empty tiles by
        /// negative heuristic distance and A* to the best one. Never targets an occupied cell (AStar never
        /// enqueues one as a walkable neighbour), so the mover stops on an empty tile adjacent to its target.
        /// </summary>
        public void RunEnemyTurn()
        {
            if (Grid == null || _graph == null || _units == null) return;

            int activeSide = Turns.ActiveSide;
            foreach (TacticsUnit unit in _units)
            {
                if (unit == null || unit.Side != activeSide || unit.Move == null) continue;

                TacticsUnit target = NearestOpponentOf(unit);
                if (target == null) continue;

                GridPosition best = unit.Cell;
                int bestValue = int.MinValue;
                foreach (GridPosition tile in BreadthFirst.GetReachable(_graph, unit.Cell, unit.ActionPoints.Current))
                {
                    if (tile == unit.Cell) continue;

                    int value = -Grid.Topology.Heuristic(tile, target.Cell);
                    if (value > bestValue)
                    {
                        bestValue = value;
                        best = tile;
                    }
                }

                if (best == unit.Cell) continue;

                unit.Move.Take(best, null);
                unit.Move.CompleteImmediately();
            }
        }

        /// <summary>Interactive selection/move via a camera raycast (focused-human path only; not part of verification).</summary>
        public void HandleClick(Vector2 screenPosition)
        {
            if (Grid == null || Turns == null) return;

            UnityEngine.Camera cam = UnityEngine.Camera.main;
            if (cam == null) return;

            Ray ray = cam.ScreenPointToRay(screenPosition);

            // A unit collider under the cursor selects that unit.
            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                TacticsUnit unit = hit.collider.GetComponentInParent<TacticsUnit>();
                if (unit != null && unit.Side == Turns.ActiveSide)
                {
                    SelectUnit(unit);
                    return;
                }
            }

            // Otherwise intersect the grid plane and select/move on that cell.
            var plane = new Plane(Vector3.up, _origin);
            if (!plane.Raycast(ray, out float distance)) return;

            GridPosition cell = Grid.WorldToGrid(ray.GetPoint(distance));
            if (!Grid.IsValid(cell)) return;

            if (SelectedUnit != null && TryMoveSelectedTo(cell)) CompleteActiveMove();
            else SelectAt(cell);
        }

        private void OnTurnChanged(TurnSystem turnSystem)
        {
            TurnChangedCount++;
            if (_units == null) return;

            foreach (TacticsUnit unit in _units)
                if (unit != null && unit.Side == turnSystem.ActiveSide) unit.ActionPoints.Reset();
        }

        private void RecomputeReachable()
        {
            if (SelectedUnit == null || _graph == null)
            {
                ReachableTiles = Array.Empty<GridPosition>();
                return;
            }

            HashSet<GridPosition> reachable = BreadthFirst.GetReachable(_graph, SelectedUnit.Cell, SelectedUnit.ActionPoints.Current);
            reachable.Remove(SelectedUnit.Cell);
            ReachableTiles = reachable;
        }

        private bool IsWalkableCell(GridPosition position)
        {
            if (Grid == null || !Grid.IsValid(position)) return false;

            TacticsCell cell = Grid.GetGridObject(position);
            return cell.IsWalkable && cell.Occupant == null;
        }

        private TacticsUnit NearestOpponentOf(TacticsUnit unit)
        {
            TacticsUnit nearest = null;
            int bestDistance = int.MaxValue;

            foreach (TacticsUnit other in _units)
            {
                if (other == null || other.Side == unit.Side) continue;

                int distance = Grid.Topology.Heuristic(unit.Cell, other.Cell);
                if (distance < bestDistance)
                {
                    bestDistance = distance;
                    nearest = other;
                }
            }
            return nearest;
        }

        private void Update()
        {
            Mouse mouse = Mouse.current;
            if (mouse == null) return;

            if (mouse.leftButton.wasPressedThisFrame) HandleClick(mouse.position.ReadValue());
        }
    }
}
