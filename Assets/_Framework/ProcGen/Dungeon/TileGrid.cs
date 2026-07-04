using Framework.Grid;

namespace Framework.ProcGen.Dungeon
{
    /// <summary>
    /// Mutable tile-occupancy grid, the in-memory replacement for the original project's
    /// "render to Texture2D, save as asset, re-read pixels" data-bus. Backed by
    /// <c>Framework.Grid.GridSystem&lt;TileCell&gt;</c>; this adapter also unifies coordinate
    /// conventions — ProcGen's (x, y) maps to GridPosition (X, Z).
    /// </summary>
    public sealed class TileGrid
    {
        /// <summary>Mutable cell wrapper so the enum value can change inside GridSystem's cell array.</summary>
        public sealed class TileCell
        {
            public TileType Type;
            public TileCell(TileType type) => Type = type;
        }

        /// <summary>Underlying grid, exposed for callers that want topology/world conversion.</summary>
        public GridSystem<TileCell> Grid { get; }

        public int Width => Grid.Width;
        public int Height => Grid.Height;

        public TileGrid(int width, int height, TileType fill = TileType.Wall)
        {
            Grid = new GridSystem<TileCell>(width, height, 1f, (_, _) => new TileCell(fill));
        }

        public TileType this[int x, int y]
        {
            get => Grid.GetGridObject(new GridPosition(x, y)).Type;
            set => Grid.GetGridObject(new GridPosition(x, y)).Type = value;
        }

        public bool InBounds(int x, int y) => Grid.IsValid(new GridPosition(x, y));
    }
}
