using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = System.Random;

namespace Framework.ProcGen.Dungeon
{
    /// <summary>
    /// Grows a dungeon layout graph: place a start room near the center, then repeatedly pick
    /// an open doorway, roll a room template, and attach the new room through a straight
    /// hallway if it fits (bounds + padded overlap checks); finally assign gameplay roles
    /// (<see cref="RoomType"/>) from connectivity. The crown jewel of
    /// unity-procedural-level-generation's <c>LayoutGeneratorRooms</c>, de-MonoBehaviour'd:
    /// the <c>SharedLevelData</c> singleton became an injected <see cref="Random"/> (same
    /// seed → same level), and the debug texture drawing moved to <see cref="LevelRasterizer"/>.
    /// </summary>
    public sealed class RoomLayoutGenerator
    {
        private DungeonLayoutConfig config;
        private Random random;
        private Level level;
        private Dictionary<RoomTemplate, int> availableRooms;
        private List<Hallway> openDoorways;

        /// <summary>Generate a layout; all randomness comes from <paramref name="random"/>.</summary>
        public Level Generate(DungeonLayoutConfig config, Random random)
        {
            this.config = config ?? throw new ArgumentNullException(nameof(config));
            this.random = random ?? throw new ArgumentNullException(nameof(random));

            level = new Level(config.Width, config.Length);
            availableRooms = config.GetAvailableRooms();
            openDoorways = new List<Hallway>();
            if (availableRooms.Count == 0) return level;

            RoomTemplate startTemplate = availableRooms.Keys.ElementAt(random.Next(0, availableRooms.Count));
            RectInt startRect = GetStartRoomRect(startTemplate);
            Room startRoom = CreateNewRoom(startRect, startTemplate);
            List<Hallway> startDoorways = startRoom.CalculateAllPossibleDoorways(config.DoorDistanceFromEdge);
            startDoorways.ForEach(h => h.StartRoom = startRoom);
            openDoorways.AddRange(startDoorways);
            level.AddRoom(startRoom);

            AddRooms();
            AddHallwaysToRooms();
            AssignRoomTypes();

            return level;
        }

        /// <summary>Roll the start room's rect inside the middle half of the canvas.</summary>
        private RectInt GetStartRoomRect(RoomTemplate template)
        {
            RectInt roomSize = template.GenerateRoomCandidateRect(random);

            int availableWidthX = Math.Max(1, level.Width / 2 - roomSize.width);
            int roomX = random.Next(0, availableWidthX) + level.Width / 4;

            int availableLengthY = Math.Max(1, level.Length / 2 - roomSize.height);
            int roomY = random.Next(0, availableLengthY) + level.Length / 4;

            return new RectInt(roomX, roomY, roomSize.width, roomSize.height);
        }

        private void AddRooms()
        {
            while (openDoorways.Count > 0 && level.Rooms.Count < config.MaxRoomCount && availableRooms.Count > 0)
            {
                Hallway selectedEntryway = openDoorways[random.Next(0, openDoorways.Count)];
                Room newRoom = ConstructAdjacentRoom(selectedEntryway);

                if (newRoom == null)
                {
                    openDoorways.Remove(selectedEntryway);
                    continue;
                }

                level.AddRoom(newRoom);
                level.AddHallway(selectedEntryway);

                List<Hallway> newOpenDoorways = newRoom.CalculateAllPossibleDoorways(config.DoorDistanceFromEdge);
                newOpenDoorways.ForEach(h => h.StartRoom = newRoom);

                openDoorways.Remove(selectedEntryway);
                openDoorways.AddRange(newOpenDoorways);
            }
        }

        private Room ConstructAdjacentRoom(Hallway entryway)
        {
            RoomTemplate template = availableRooms.Keys.ElementAt(random.Next(0, availableRooms.Count));
            RectInt candidateRect = template.GenerateRoomCandidateRect(random);

            Hallway selectedExit = SelectHallwayCandidate(candidateRect, entryway);
            if (selectedExit == null) return null;

            int distance = random.Next(config.MinHallwayLength, config.MaxHallwayLength + 1);
            candidateRect.position = CalculateRoomPosition(
                entryway, candidateRect.width, candidateRect.height, distance, selectedExit.StartPosition);

            if (!IsRoomCandidateValid(candidateRect)) return null;

            Room newRoom = CreateNewRoom(candidateRect, template);
            entryway.EndRoom = newRoom;
            entryway.EndPosition = selectedExit.StartPosition;
            return newRoom;
        }

        /// <summary>Pick a doorway on the candidate room facing back at the entryway.</summary>
        private Hallway SelectHallwayCandidate(RectInt candidateRect, Hallway entryway)
        {
            var candidateRoom = new Room(candidateRect);
            List<Hallway> candidates = candidateRoom.CalculateAllPossibleDoorways(config.DoorDistanceFromEdge);
            HallwayDirection requiredDirection = entryway.StartDirection.GetOppositeDirection();
            List<Hallway> filtered = candidates.Where(c => c.StartDirection == requiredDirection).ToList();
            return filtered.Count > 0 ? filtered[random.Next(0, filtered.Count)] : null;
        }

        /// <summary>
        /// Position the candidate room so its chosen doorway lines up with the entryway
        /// across a straight hallway of the given length.
        /// </summary>
        private static Vector2Int CalculateRoomPosition(
            Hallway entryway, int roomWidth, int roomLength, int distance, Vector2Int exitPosition)
        {
            Vector2Int roomPosition = entryway.StartPositionAbsolute;
            switch (entryway.StartDirection)
            {
                case HallwayDirection.Left:
                    roomPosition.x -= distance + roomWidth;
                    roomPosition.y -= exitPosition.y;
                    break;
                case HallwayDirection.Top:
                    roomPosition.x -= exitPosition.x;
                    roomPosition.y += distance + 1;
                    break;
                case HallwayDirection.Right:
                    roomPosition.x += distance + 1;
                    roomPosition.y -= exitPosition.y;
                    break;
                case HallwayDirection.Bottom:
                    roomPosition.x -= exitPosition.x;
                    roomPosition.y -= distance + roomLength;
                    break;
            }
            return roomPosition;
        }

        private bool IsRoomCandidateValid(RectInt candidateRect)
        {
            var levelRect = new RectInt(1, 1, config.Width - 2, config.Length - 2);
            return levelRect.Contains(candidateRect) && !OverlapsExisting(candidateRect);
        }

        private bool OverlapsExisting(RectInt candidateRect)
        {
            var paddedRect = new RectInt(
                candidateRect.x - config.MinRoomDistance,
                candidateRect.y - config.MinRoomDistance,
                candidateRect.width + 2 * config.MinRoomDistance,
                candidateRect.height + 2 * config.MinRoomDistance);

            foreach (Room room in level.Rooms)
            {
                if (paddedRect.Overlaps(room.Area)) return true;
            }
            foreach (Hallway hallway in level.Hallways)
            {
                if (paddedRect.Overlaps(hallway.Area)) return true;
            }
            return false;
        }

        private Room CreateNewRoom(RectInt rect, RoomTemplate template)
        {
            availableRooms[template] -= 1;
            if (availableRooms[template] == 0) availableRooms.Remove(template);
            return new Room(rect);
        }

        private void AddHallwaysToRooms()
        {
            foreach (Room room in level.Rooms)
            {
                foreach (Hallway hallway in level.Hallways)
                {
                    if (hallway.StartRoom == room || hallway.EndRoom == room)
                    {
                        room.AddHallway(hallway);
                    }
                }
            }
        }

        /// <summary>
        /// Assign roles: Start and Exit on the two farthest-apart dead ends, up to three
        /// Treasure dead ends, Boss on the biggest/most-connected/farthest remaining room,
        /// then one each of Prison/Library/Kitchen. The original chained
        /// <c>OrderByDescending</c> calls; this keeps its effective order via ThenBy.
        /// </summary>
        private void AssignRoomTypes()
        {
            List<Room> borderRooms = level.Rooms.Where(r => r.Connectedness == 1).ToList();
            if (borderRooms.Count < 2) return;

            Room startRoom = borderRooms[random.Next(0, borderRooms.Count)];
            level.PlayerStartRoom = startRoom;
            startRoom.Type = RoomType.Start;
            borderRooms.Remove(startRoom);

            Room exitRoom = borderRooms
                .OrderByDescending(r => Vector2.Distance(startRoom.Area.center, r.Area.center))
                .FirstOrDefault();
            if (exitRoom != null)
            {
                exitRoom.Type = RoomType.Exit;
                borderRooms.Remove(exitRoom);
            }

            List<Room> treasureRooms = borderRooms.OrderBy(_ => random.Next()).Take(3).ToList();
            borderRooms.RemoveAll(treasureRooms.Contains);
            treasureRooms.ForEach(r => r.Type = RoomType.Treasure);

            List<Room> emptyRooms = level.Rooms.Where(r => r.Type.HasFlag(RoomType.Default)).ToList();
            Room bossRoom = emptyRooms
                .OrderByDescending(r => r.Area.width * r.Area.height)
                .ThenByDescending(r => r.Connectedness)
                .ThenByDescending(r => Vector2.Distance(startRoom.Area.center, r.Area.center))
                .FirstOrDefault();
            if (bossRoom != null)
            {
                bossRoom.Type = RoomType.Boss;
                emptyRooms.Remove(bossRoom);
            }

            emptyRooms = emptyRooms.OrderBy(_ => random.Next()).ToList();
            RoomType[] typesToAssign = { RoomType.Prison, RoomType.Library, RoomType.Kitchen };
            for (int i = 0; i < emptyRooms.Count && i < typesToAssign.Length; i++)
            {
                emptyRooms[i].Type = typesToAssign[i];
            }
        }
    }
}
