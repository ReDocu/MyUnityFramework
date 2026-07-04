using UnityEngine;

namespace Framework.ProcGen.Dungeon
{
    /// <summary>
    /// A doorway candidate that becomes a corridor once both ends are bound to rooms.
    /// Positions are room-local; the *Absolute properties add the owning room's area offset.
    /// <see cref="Area"/> is the corridor's footprint used for overlap rejection. Pure C#
    /// data lifted from unity-procedural-level-generation's <c>Hallway</c>.
    /// </summary>
    public class Hallway
    {
        public Room StartRoom { get; set; }
        public Room EndRoom { get; set; }

        public Vector2Int StartPosition { get; set; }
        public Vector2Int EndPosition { get; set; }

        public HallwayDirection StartDirection { get; }

        public Vector2Int StartPositionAbsolute => StartPosition + StartRoom.Area.position;
        public Vector2Int EndPositionAbsolute => EndPosition + EndRoom.Area.position;

        public Hallway(HallwayDirection startDirection, Vector2Int startPosition, Room startRoom = null)
        {
            StartDirection = startDirection;
            StartPosition = startPosition;
            StartRoom = startRoom;
        }

        /// <summary>
        /// Corridor footprint between the two absolute endpoints. Straight corridors are
        /// 1 tile thick; the endpoint tiles themselves belong to the rooms, hence the
        /// one-cell inset on the constant axis.
        /// </summary>
        public RectInt Area
        {
            get
            {
                Vector2Int start = StartPositionAbsolute;
                Vector2Int end = EndPositionAbsolute;
                int x = Mathf.Min(start.x, end.x);
                int y = Mathf.Min(start.y, end.y);
                int width = Mathf.Max(1, Mathf.Abs(start.x - end.x));
                int height = Mathf.Max(1, Mathf.Abs(start.y - end.y));
                if (start.x == end.x)
                {
                    y++;
                    height--;
                }
                if (start.y == end.y)
                {
                    x++;
                    width--;
                }
                return new RectInt(x, y, width, height);
            }
        }
    }
}
