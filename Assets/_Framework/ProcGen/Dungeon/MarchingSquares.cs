namespace Framework.ProcGen.Dungeon
{
    /// <summary>
    /// Marching-squares tiling: each 2×2 block of occupancy cells maps to a corner index
    /// 0..15 (TL + TR·2 + BL·4 + BR·8) selecting which wall/floor tile prefab belongs there.
    /// Extracted from unity-procedural-level-generation's <c>MarchingSquares</c> MonoBehaviour
    /// as a pure static kernel; instantiation is behind <see cref="ITileSpawner"/> so the
    /// sweep is testable without a scene.
    /// </summary>
    public static class MarchingSquares
    {
        /// <summary>Corner index of the tile whose corners are (x,y)..(x+1,y+1).</summary>
        public static int CalculateTileIndex(ILevel level, int x, int y)
        {
            int topLeft = level.IsBlocked(x, y + 1) ? 1 : 0;
            int topRight = level.IsBlocked(x + 1, y + 1) ? 1 : 0;
            int bottomLeft = level.IsBlocked(x, y) ? 1 : 0;
            int bottomRight = level.IsBlocked(x + 1, y) ? 1 : 0;
            return topLeft + topRight * 2 + bottomLeft * 4 + bottomRight * 8;
        }

        /// <summary>Sweep the level and emit one spawn call per 2×2 corner block.</summary>
        public static void Tile(ILevel level, ITileSpawner spawner)
        {
            for (int y = 0; y < level.Length - 1; y++)
            {
                for (int x = 0; x < level.Width - 1; x++)
                {
                    spawner.SpawnTile(x, y, CalculateTileIndex(level, x, y));
                }
            }
        }
    }
}
