using Framework.Grid;

namespace Framework.Samples
{
    /// <summary>
    /// Per-cell game data stored in the <see cref="GridSystem{TGridObject}"/> of the Tactics demo:
    /// terrain walkability plus the unit currently standing on the cell. Plain C# created by the
    /// grid's factory delegate. Generalized from the Turn-Based-Strategy corpus' <c>GridObject</c>
    /// (which held a <c>List&lt;Unit&gt;</c>); modernized down to one occupant + a walkable flag —
    /// the minimal mutable state the pathfinding walkability predicate reads by reference.
    /// </summary>
    public sealed class TacticsCell
    {
        /// <summary>The cell's fixed grid coordinate.</summary>
        public GridPosition Position { get; }

        /// <summary>Terrain walkability; obstacle cells are set to <c>false</c> at build time.</summary>
        public bool IsWalkable { get; set; } = true;

        /// <summary>The unit occupying this cell, or <c>null</c> when empty.</summary>
        public TacticsUnit Occupant { get; set; }

        public TacticsCell(GridPosition position) => Position = position;
    }
}
