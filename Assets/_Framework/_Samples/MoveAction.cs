using System;
using System.Collections.Generic;
using Framework.Commands;
using Framework.Grid;
using Framework.Pathfinding;
using UnityEngine;

namespace Framework.Samples
{
    /// <summary>
    /// Concrete <see cref="ITurnAction{TPosition}"/> that walks its owner along an A* path one tile at a
    /// time, spending one action point per tile. Derives from
    /// <see cref="TurnActionBehaviour{TActor,TPosition}"/> to reuse the ActionStart/ActionComplete
    /// lifecycle and the Started/Completed events. Modernized from the Turn-Based-Strategy corpus'
    /// <c>MoveAction</c>: A* comes from the static <see cref="AStar.FindPath{TNode}"/> over an injected
    /// <see cref="GridPathGraph"/> (no <c>Pathfinding.Instance</c>), movement range from
    /// <see cref="BreadthFirst.GetReachable{TNode}"/>, and stepping is exposed as a synchronous
    /// <see cref="StepForward"/> / <see cref="CompleteImmediately"/> so it verifies without the play loop.
    /// </summary>
    public sealed class MoveAction : TurnActionBehaviour<TacticsUnit, GridPosition>
    {
        [SerializeField, Tooltip("Update pacing for the focused human demo only; ignored by the synchronous path.")]
        private float _stepInterval = 0.12f;

        [SerializeField, Min(1), Tooltip("AP spent per tile. CRITICAL: must be authored via SerializedObject — an edit-mode default of 0 makes ActionPointPool.TrySpend(0) a no-op so AP never drains.")]
        private int _pointCostPerStep = 1;

        private GridSystem<TacticsCell> _grid;
        private IPathGraph<GridPosition> _graph;
        private List<GridPosition> _path;
        private int _index;
        private float _timer;

        public override string ActionName => "Move";
        public override int PointCost => _pointCostPerStep;

        /// <summary>The most recently planned path (start .. goal), or <c>null</c> before the first move.</summary>
        public IReadOnlyList<GridPosition> Path => _path;

        /// <summary>Inject the grid and its path graph (called once by the driver's Initialize).</summary>
        public void Bind(GridSystem<TacticsCell> grid, IPathGraph<GridPosition> graph)
        {
            _grid = grid;
            _graph = graph;
        }

        /// <summary>Cells reachable within the owner's current AP (as step count), excluding the owner's own cell.</summary>
        public override IReadOnlyList<GridPosition> GetValidPositions()
        {
            var result = new List<GridPosition>();
            if (_graph == null || Owner == null) return result;

            foreach (GridPosition cell in BreadthFirst.GetReachable(_graph, Owner.Cell, Owner.ActionPoints.Current))
                if (cell != Owner.Cell) result.Add(cell);
            return result;
        }

        public override bool IsValidPosition(GridPosition position)
        {
            if (_graph == null || Owner == null || position == Owner.Cell) return false;
            return BreadthFirst.GetReachable(_graph, Owner.Cell, Owner.ActionPoints.Current).Contains(position);
        }

        /// <summary>Plan an A* path to <paramref name="target"/> and begin the (possibly multi-step) walk.</summary>
        public override void Take(GridPosition target, Action onComplete)
        {
            _path = _graph != null ? AStar.FindPath(_graph, Owner.Cell, target, out _) : null;
            _index = 0;
            _timer = 0f;
            ActionStart(onComplete);
        }

        /// <summary>
        /// Advance the owner one tile along the planned path, spending <see cref="PointCost"/> AP. Returns
        /// <c>true</c> while more tiles remain (still active); on the final tile it completes the action and
        /// returns <c>false</c>. The authoritative, play-loop-free movement primitive.
        /// </summary>
        public bool StepForward()
        {
            if (_grid == null || _path == null || _index >= _path.Count - 1)
            {
                if (IsActive) ActionComplete();
                return false;
            }

            GridPosition from = _path[_index];
            GridPosition to = _path[++_index];

            TacticsCell fromCell = _grid.GetGridObject(from);
            if (fromCell.Occupant == Owner) fromCell.Occupant = null;

            Owner.SetCell(to, _grid.GridToWorld(to));
            _grid.GetGridObject(to).Occupant = Owner;

            Owner.ActionPoints.TrySpend(PointCost);

            if (_index >= _path.Count - 1)
            {
                ActionComplete();
                return false;
            }
            return true;
        }

        /// <summary>Walk the entire remaining path synchronously — the verification / unfocused-editor path.</summary>
        public void CompleteImmediately()
        {
            while (StepForward()) { }
        }

        private void Update()
        {
            if (!IsActive) return;

            _timer += Time.deltaTime;
            if (_timer < _stepInterval) return;
            _timer = 0f;
            StepForward();
        }
    }
}
