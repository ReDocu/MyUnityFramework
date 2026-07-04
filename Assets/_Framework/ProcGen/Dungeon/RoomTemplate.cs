using System;
using UnityEngine;
using Random = System.Random;

namespace Framework.ProcGen.Dungeon
{
    /// <summary>
    /// Inspector-editable recipe for one kind of room: how many may spawn and the size range
    /// candidates are rolled from. Lifted from unity-procedural-level-generation's
    /// <c>RoomTemplate</c>; modernized to an inclusive max (the original's <c>Next(min, max)</c>
    /// silently never produced the configured maximum) and the Texture2D layout path dropped.
    /// </summary>
    [Serializable]
    public class RoomTemplate
    {
        [SerializeField] private string name;
        [SerializeField] private int numberOfRooms = 1;
        [SerializeField] private int roomWidthMin = 3;
        [SerializeField] private int roomWidthMax = 5;
        [SerializeField] private int roomLengthMin = 3;
        [SerializeField] private int roomLengthMax = 5;

        public RoomTemplate()
        {
        }

        public RoomTemplate(string name, int numberOfRooms,
            int roomWidthMin, int roomWidthMax, int roomLengthMin, int roomLengthMax)
        {
            this.name = name;
            this.numberOfRooms = numberOfRooms;
            this.roomWidthMin = roomWidthMin;
            this.roomWidthMax = roomWidthMax;
            this.roomLengthMin = roomLengthMin;
            this.roomLengthMax = roomLengthMax;
        }

        public string Name => name;
        public int NumberOfRooms => numberOfRooms;
        public int RoomWidthMin => roomWidthMin;
        public int RoomWidthMax => roomWidthMax;
        public int RoomLengthMin => roomLengthMin;
        public int RoomLengthMax => roomLengthMax;

        /// <summary>Roll a candidate footprint (position unset; both bounds inclusive).</summary>
        public RectInt GenerateRoomCandidateRect(Random random)
        {
            return new RectInt
            {
                width = random.Next(roomWidthMin, roomWidthMax + 1),
                height = random.Next(roomLengthMin, roomLengthMax + 1)
            };
        }
    }
}
