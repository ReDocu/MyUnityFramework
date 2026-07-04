using Framework.Commands;
using Framework.Grid;
using UnityEngine;

namespace Framework.Samples
{
    /// <summary>
    /// The Tactics demo's actor: a side id, a lazily-created <see cref="ActionPointPool"/>, its current
    /// <see cref="GridPosition"/>, and its cached <see cref="MoveAction"/>. Plays the <c>TActor</c> role in
    /// <see cref="CommandContext{TActor}"/> / <see cref="ICommand{TActor}"/>. Modernized from the
    /// Turn-Based-Strategy corpus' <c>Unit</c>: de-singletoned, AP is the reusable
    /// <see cref="ActionPointPool"/>, and the pool is lazy-initialized because editor-added components do
    /// not run reference-type field initializers.
    /// </summary>
    public sealed class TacticsUnit : MonoBehaviour
    {
        [SerializeField, Tooltip("0 = player side, 1 = enemy side.")] private int _side;
        [SerializeField, Min(0)] private int _maxActionPoints = 5;
        [SerializeField, Tooltip("Starting cell; x maps to GridPosition.X, y maps to GridPosition.Z.")] private Vector2Int _startCell;
        [SerializeField] private float _heightOffset = 0.5f;
        [SerializeField] private string _displayName = "Unit";

        private ActionPointPool _pool;

        /// <summary>Which side this unit belongs to (matches <see cref="Framework.Commands.TurnSystem.ActiveSide"/>).</summary>
        public int Side => _side;

        /// <summary>Designer-facing name, handy for logs and verification.</summary>
        public string DisplayName => _displayName;

        /// <summary>Authored starting cell (as a <see cref="Vector2Int"/>; converted to <see cref="GridPosition"/> at init).</summary>
        public Vector2Int StartCell => _startCell;

        /// <summary>The unit's current grid cell.</summary>
        public GridPosition Cell { get; private set; }

        /// <summary>
        /// The unit's action-point budget, created on first access. Lazy because reference-type field
        /// initializers are unreliable for editor-added components (see conventions §6).
        /// </summary>
        public ActionPointPool ActionPoints => _pool ??= new ActionPointPool(_maxActionPoints);

        /// <summary>Cached concrete move action (resolved via <c>GetComponent&lt;MoveAction&gt;()</c>).</summary>
        public MoveAction Move { get; private set; }

        /// <summary>
        /// Cache the move action and snap the unit to its starting cell. Uses the concrete
        /// <c>GetComponent&lt;MoveAction&gt;()</c> (interface lookups are unreliable in edit mode).
        /// </summary>
        public void Init(GridPosition cell, Vector3 world)
        {
            Move = GetComponent<MoveAction>();
            SetCell(cell, world);
        }

        /// <summary>Record the new cell and move the transform to <paramref name="world"/> plus the height offset.</summary>
        public void SetCell(GridPosition cell, Vector3 world)
        {
            Cell = cell;
            transform.position = world + Vector3.up * _heightOffset;
        }
    }
}
