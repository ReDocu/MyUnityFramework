namespace Framework.ProcGen.Dungeon
{
    /// <summary>
    /// Presentation seam for <see cref="MarchingSquares.Tile"/>: receives one call per grid
    /// cell with the marching-squares corner index and decides what (if anything) to place.
    /// Lets the tiling sweep run in EditMode tests with a recording fake; the scene
    /// implementation is <see cref="TilesetTileSpawner"/>.
    /// </summary>
    public interface ITileSpawner
    {
        void SpawnTile(int x, int y, int tileIndex);
    }
}
