namespace Framework.ProcGen.Dungeon
{
    /// <summary>
    /// Read-only tile occupancy consumed by <see cref="MarchingSquares"/>. Out-of-bounds
    /// queries must report blocked so level borders close themselves. Lifted from
    /// unity-procedural-level-generation's <c>ILevel</c>; the texture-backed implementation
    /// was replaced by the grid-backed <see cref="GridBackedLevel"/>.
    /// </summary>
    public interface ILevel
    {
        int Width { get; }
        int Length { get; }

        bool IsBlocked(int x, int y);

        /// <summary>Floor height at the given tile (reserved for multi-height tilesets; 0 today).</summary>
        int Floor(int x, int y);
    }
}
