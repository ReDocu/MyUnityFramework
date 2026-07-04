namespace Framework.ProcGen.Dungeon
{
    /// <summary>
    /// Logical tile classification for dungeon occupancy and decoration pattern matching.
    /// <see cref="Noop"/> is the wildcard used by pattern rules ("match/write nothing here").
    /// Lifted from unity-procedural-level-generation's <c>TileType</c>; the debug
    /// color-mapping extension (texture data-bus era) was dropped.
    /// </summary>
    public enum TileType
    {
        Noop,
        Empty,
        Floor,
        BlockedFloor,
        Wall,
        DecoratedWall,
        Item
    }
}
