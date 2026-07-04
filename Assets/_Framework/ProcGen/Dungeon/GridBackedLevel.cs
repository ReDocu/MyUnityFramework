namespace Framework.ProcGen.Dungeon
{
    /// <summary>
    /// <see cref="ILevel"/> view over a <see cref="TileGrid"/>: a tile is blocked when it is
    /// a wall or out of bounds. Replaces unity-procedural-level-generation's
    /// <c>TextureBasedLevel</c> (black pixel == wall) now that occupancy lives in memory.
    /// </summary>
    public sealed class GridBackedLevel : ILevel
    {
        private readonly TileGrid tiles;

        public GridBackedLevel(TileGrid tiles)
        {
            this.tiles = tiles;
        }

        public int Width => tiles.Width;
        public int Length => tiles.Height;

        public bool IsBlocked(int x, int y)
        {
            if (!tiles.InBounds(x, y)) return true;
            return tiles[x, y] == TileType.Wall;
        }

        public int Floor(int x, int y) => 0;
    }
}
