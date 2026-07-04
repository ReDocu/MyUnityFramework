using System.Collections.Generic;
using UnityEngine;

namespace Framework.ProcGen.Dungeon
{
    /// <summary>
    /// A rectangular room in the layout graph: its footprint, gameplay <see cref="RoomType"/>
    /// and the hallways bound to it (<see cref="Connectedness"/> drives role assignment —
    /// dead ends become Start/Exit/Treasure). Lifted from
    /// unity-procedural-level-generation's <c>Room</c>; the Texture2D layout-template path
    /// (non-rectangular rooms with color-coded doorway pixels) was dropped with the texture
    /// data-bus, so doorway candidates are computed from the rectangle alone.
    /// </summary>
    public class Room
    {
        private readonly List<Hallway> hallways = new List<Hallway>();

        public RectInt Area { get; }
        public RoomType Type { get; set; } = RoomType.Default;

        /// <summary>Number of hallways connected to this room.</summary>
        public int Connectedness => hallways.Count;

        public Room(RectInt area)
        {
            Area = area;
        }

        public void AddHallway(Hallway hallway) => hallways.Add(hallway);

        /// <summary>
        /// Every wall tile that could host a doorway, as unbound <see cref="Hallway"/>
        /// candidates with room-local positions. Corners are excluded by keeping
        /// <paramref name="minDistanceFromEdge"/> tiles clear on each side.
        /// </summary>
        public List<Hallway> CalculateAllPossibleDoorways(int minDistanceFromEdge)
        {
            var candidates = new List<Hallway>();

            int top = Area.height - 1;
            int minX = minDistanceFromEdge;
            int maxX = Area.width - minDistanceFromEdge;
            for (int x = minX; x < maxX; x++)
            {
                candidates.Add(new Hallway(HallwayDirection.Bottom, new Vector2Int(x, 0)));
                candidates.Add(new Hallway(HallwayDirection.Top, new Vector2Int(x, top)));
            }

            int right = Area.width - 1;
            int minY = minDistanceFromEdge;
            int maxY = Area.height - minDistanceFromEdge;
            for (int y = minY; y < maxY; y++)
            {
                candidates.Add(new Hallway(HallwayDirection.Left, new Vector2Int(0, y)));
                candidates.Add(new Hallway(HallwayDirection.Right, new Vector2Int(right, y)));
            }

            return candidates;
        }
    }
}
