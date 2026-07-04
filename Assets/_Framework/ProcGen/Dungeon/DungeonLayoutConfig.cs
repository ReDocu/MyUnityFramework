using System.Collections.Generic;
using System.Linq;

namespace Framework.ProcGen.Dungeon
{
    /// <summary>
    /// Plain-C# generation parameters for <see cref="RoomLayoutGenerator"/>. Kept separate
    /// from the <see cref="DungeonLayoutConfigSO"/> asset wrapper so the generator is fully
    /// constructible (and deterministic-testable) without touching the asset database —
    /// unity-procedural-level-generation's <c>RoomLevelLayoutConfiguration</c> split in two.
    /// </summary>
    public sealed class DungeonLayoutConfig
    {
        public int Width { get; set; } = 64;
        public int Length { get; set; } = 64;
        public List<RoomTemplate> RoomTemplates { get; set; } = new List<RoomTemplate>();
        public int DoorDistanceFromEdge { get; set; } = 1;
        public int MinHallwayLength { get; set; } = 3;
        public int MaxHallwayLength { get; set; } = 5;
        public int MaxRoomCount { get; set; } = 10;
        public int MinRoomDistance { get; set; } = 1;

        /// <summary>Remaining spawn budget per template, skipping templates with none.</summary>
        public Dictionary<RoomTemplate, int> GetAvailableRooms()
        {
            return RoomTemplates
                .Where(t => t != null && t.NumberOfRooms > 0)
                .ToDictionary(t => t, t => t.NumberOfRooms);
        }
    }
}
