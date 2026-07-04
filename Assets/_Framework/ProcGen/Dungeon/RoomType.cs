using System;

namespace Framework.ProcGen.Dungeon
{
    /// <summary>
    /// Flags describing a room's gameplay role; assigned by
    /// <see cref="RoomLayoutGenerator"/> after the layout graph is grown (Start/Exit on
    /// dead-end rooms, Boss on the biggest connected room, and so on). Lifted from
    /// unity-procedural-level-generation's <c>RoomType</c>.
    /// </summary>
    [Flags]
    public enum RoomType
    {
        Default = 1,
        Start = 1 << 1,
        Exit = 1 << 2,
        Boss = 1 << 3,
        Treasure = 1 << 4,
        Prison = 1 << 5,
        Library = 1 << 6,
        Kitchen = 1 << 7
    }
}
