using System.Collections.Generic;
using UnityEngine;

namespace Framework.ProcGen.Dungeon
{
    /// <summary>
    /// Asset wrapper over <see cref="DungeonLayoutConfig"/> so layout parameters are authorable
    /// in the project window; call <see cref="ToConfig"/> to feed the generator. Replaces
    /// unity-procedural-level-generation's <c>RoomLevelLayoutConfiguration</c>.
    /// </summary>
    [CreateAssetMenu(menuName = "Framework/ProcGen/Dungeon Layout Config", fileName = "DungeonLayoutConfig")]
    public class DungeonLayoutConfigSO : ScriptableObject
    {
        [SerializeField] private int width = 64;
        [SerializeField] private int length = 64;
        [SerializeField] private RoomTemplate[] roomTemplates;
        [SerializeField] private int doorDistanceFromEdge = 1;
        [SerializeField] private int minHallwayLength = 3;
        [SerializeField] private int maxHallwayLength = 5;
        [SerializeField] private int maxRoomCount = 10;
        [SerializeField] private int minRoomDistance = 1;

        public DungeonLayoutConfig ToConfig()
        {
            return new DungeonLayoutConfig
            {
                Width = width,
                Length = length,
                RoomTemplates = roomTemplates == null
                    ? new List<RoomTemplate>()
                    : new List<RoomTemplate>(roomTemplates),
                DoorDistanceFromEdge = doorDistanceFromEdge,
                MinHallwayLength = minHallwayLength,
                MaxHallwayLength = maxHallwayLength,
                MaxRoomCount = maxRoomCount,
                MinRoomDistance = minRoomDistance
            };
        }
    }
}
