using System.Collections.Generic;

namespace Framework.ProcGen.Dungeon
{
    /// <summary>
    /// The generated layout graph: rooms plus the hallways connecting them, inside a
    /// width×length tile canvas. Pure C# result object of <see cref="RoomLayoutGenerator"/>;
    /// rasterize it with <see cref="LevelRasterizer"/> to get tile occupancy. Lifted from
    /// unity-procedural-level-generation's <c>Level</c>.
    /// </summary>
    public class Level
    {
        private readonly List<Room> rooms = new List<Room>();
        private readonly List<Hallway> hallways = new List<Hallway>();

        public int Width { get; }
        public int Length { get; }

        public IReadOnlyList<Room> Rooms => rooms;
        public IReadOnlyList<Hallway> Hallways => hallways;

        /// <summary>The room assigned <see cref="RoomType.Start"/>, if any.</summary>
        public Room PlayerStartRoom { get; set; }

        public Level(int width, int length)
        {
            Width = width;
            Length = length;
        }

        public void AddRoom(Room room) => rooms.Add(room);
        public void AddHallway(Hallway hallway) => hallways.Add(hallway);
    }
}
