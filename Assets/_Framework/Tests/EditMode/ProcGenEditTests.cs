using System.Collections.Generic;
using System.Linq;
using Framework.ProcGen;
using Framework.ProcGen.Dungeon;
using NUnit.Framework;
using UnityEngine;
using Random = System.Random;

namespace Framework.Tests.EditMode
{
    public class Array2DWrapperTests
    {
        [Test]
        public void Indexer_RoundTrips_RowMajor()
        {
            var array = new Array2DWrapper<int>(3, 4);
            array[1, 2] = 42;
            array[2, 3] = 7;

            Assert.AreEqual(3, array.Width);
            Assert.AreEqual(4, array.Height);
            Assert.AreEqual(12, array.Length);
            Assert.AreEqual(42, array[1, 2]);
            Assert.AreEqual(7, array[2, 3]);
            Assert.AreEqual(0, array[0, 0]);
        }
    }

    public class RectIntExtensionsTests
    {
        [Test]
        public void Contains_FullyInside_IsTrue()
        {
            var container = new RectInt(1, 1, 10, 10);
            Assert.IsTrue(container.Contains(new RectInt(2, 2, 3, 3)));
        }

        [Test]
        public void Contains_FlushWithEdges_IsTrue()
        {
            // The original corpus version wrongly rejected rects flush with the max edge.
            var container = new RectInt(1, 1, 10, 10);
            Assert.IsTrue(container.Contains(new RectInt(1, 1, 10, 10)));
            Assert.IsTrue(container.Contains(new RectInt(8, 8, 3, 3)));
        }

        [Test]
        public void Contains_Overhanging_IsFalse()
        {
            var container = new RectInt(1, 1, 10, 10);
            Assert.IsFalse(container.Contains(new RectInt(0, 2, 3, 3)));
            Assert.IsFalse(container.Contains(new RectInt(9, 9, 3, 3)));
        }
    }

    public class HallwayDirectionTests
    {
        [Test]
        public void OppositeDirection_Maps()
        {
            Assert.AreEqual(HallwayDirection.Right, HallwayDirection.Left.GetOppositeDirection());
            Assert.AreEqual(HallwayDirection.Left, HallwayDirection.Right.GetOppositeDirection());
            Assert.AreEqual(HallwayDirection.Bottom, HallwayDirection.Top.GetOppositeDirection());
            Assert.AreEqual(HallwayDirection.Top, HallwayDirection.Bottom.GetOppositeDirection());
            Assert.AreEqual(HallwayDirection.Undefined, HallwayDirection.Undefined.GetOppositeDirection());
        }
    }

    public class HallwayTests
    {
        [Test]
        public void Area_HorizontalHallway_IsInsetOneTileThickStrip()
        {
            var startRoom = new Room(new RectInt(0, 0, 5, 5));
            var endRoom = new Room(new RectInt(10, 0, 5, 5));
            var hallway = new Hallway(HallwayDirection.Right, new Vector2Int(4, 2), startRoom)
            {
                EndRoom = endRoom,
                EndPosition = new Vector2Int(0, 2)
            };

            // Absolute endpoints (4,2) → (10,2): strip excludes the doorway tiles' column.
            Assert.AreEqual(new RectInt(5, 2, 5, 1), hallway.Area);
        }

        [Test]
        public void Area_VerticalHallway_IsInsetOneTileThickStrip()
        {
            var startRoom = new Room(new RectInt(0, 0, 5, 5));
            var endRoom = new Room(new RectInt(0, 9, 5, 5));
            var hallway = new Hallway(HallwayDirection.Top, new Vector2Int(2, 4), startRoom)
            {
                EndRoom = endRoom,
                EndPosition = new Vector2Int(2, 0)
            };

            Assert.AreEqual(new RectInt(2, 5, 1, 4), hallway.Area);
        }
    }

    public class RoomTests
    {
        [Test]
        public void DoorwayCandidates_RectangularRoom_CoversAllSidesAwayFromCorners()
        {
            var room = new Room(new RectInt(10, 20, 4, 3));
            List<Hallway> candidates = room.CalculateAllPossibleDoorways(1);

            // x = 1..2 on bottom/top, y = 1 on left/right.
            Assert.AreEqual(6, candidates.Count);
            Assert.IsTrue(candidates.Any(h => h.StartDirection == HallwayDirection.Bottom && h.StartPosition == new Vector2Int(1, 0)));
            Assert.IsTrue(candidates.Any(h => h.StartDirection == HallwayDirection.Top && h.StartPosition == new Vector2Int(2, 2)));
            Assert.IsTrue(candidates.Any(h => h.StartDirection == HallwayDirection.Left && h.StartPosition == new Vector2Int(0, 1)));
            Assert.IsTrue(candidates.Any(h => h.StartDirection == HallwayDirection.Right && h.StartPosition == new Vector2Int(3, 1)));
        }

        [Test]
        public void Connectedness_CountsAddedHallways()
        {
            var room = new Room(new RectInt(0, 0, 3, 3));
            Assert.AreEqual(0, room.Connectedness);
            room.AddHallway(new Hallway(HallwayDirection.Left, Vector2Int.zero, room));
            room.AddHallway(new Hallway(HallwayDirection.Right, Vector2Int.zero, room));
            Assert.AreEqual(2, room.Connectedness);
        }
    }

    public class RoomTemplateTests
    {
        [Test]
        public void GenerateRoomCandidateRect_BoundsAreInclusive()
        {
            var fixedTemplate = new RoomTemplate("fixed", 1, 4, 4, 6, 6);
            RectInt rect = fixedTemplate.GenerateRoomCandidateRect(new Random(1));
            Assert.AreEqual(4, rect.width);
            Assert.AreEqual(6, rect.height);

            var ranged = new RoomTemplate("ranged", 1, 3, 4, 3, 4);
            var random = new Random(7);
            var widths = new HashSet<int>();
            for (int i = 0; i < 200; i++)
            {
                RectInt r = ranged.GenerateRoomCandidateRect(random);
                widths.Add(r.width);
                Assert.That(r.width, Is.InRange(3, 4));
                Assert.That(r.height, Is.InRange(3, 4));
            }
            Assert.IsTrue(widths.Contains(3) && widths.Contains(4), "inclusive max should be reachable");
        }
    }

    public class DungeonLayoutConfigTests
    {
        [Test]
        public void GetAvailableRooms_SkipsNullAndZeroBudgetTemplates()
        {
            var config = new DungeonLayoutConfig
            {
                RoomTemplates = new List<RoomTemplate>
                {
                    new RoomTemplate("a", 2, 3, 5, 3, 5),
                    new RoomTemplate("none", 0, 3, 5, 3, 5),
                    null
                }
            };

            Dictionary<RoomTemplate, int> available = config.GetAvailableRooms();
            Assert.AreEqual(1, available.Count);
            Assert.AreEqual(2, available.Values.Single());
        }
    }

    public class TileGridTests
    {
        [Test]
        public void Indexer_ReadsAndWrites_WithFillDefault()
        {
            var tiles = new TileGrid(4, 3);
            Assert.AreEqual(TileType.Wall, tiles[0, 0]);

            tiles[2, 1] = TileType.Floor;
            Assert.AreEqual(TileType.Floor, tiles[2, 1]);
            Assert.IsTrue(tiles.InBounds(3, 2));
            Assert.IsFalse(tiles.InBounds(4, 0));
            Assert.IsFalse(tiles.InBounds(0, -1));
        }
    }

    public class GridBackedLevelTests
    {
        [Test]
        public void IsBlocked_WallsAndOutOfBounds_Block()
        {
            var tiles = new TileGrid(3, 3);
            tiles[1, 1] = TileType.Floor;
            var level = new GridBackedLevel(tiles);

            Assert.AreEqual(3, level.Width);
            Assert.AreEqual(3, level.Length);
            Assert.IsFalse(level.IsBlocked(1, 1));
            Assert.IsTrue(level.IsBlocked(0, 0));
            Assert.IsTrue(level.IsBlocked(-1, 0));
            Assert.IsTrue(level.IsBlocked(3, 1));
            Assert.AreEqual(0, level.Floor(1, 1));
        }
    }

    public class MarchingSquaresTests
    {
        private sealed class FakeLevel : ILevel
        {
            private readonly bool[,] blocked;

            public FakeLevel(bool[,] blocked) => this.blocked = blocked;

            public int Width => blocked.GetLength(0);
            public int Length => blocked.GetLength(1);

            public bool IsBlocked(int x, int y)
            {
                if (x < 0 || y < 0 || x >= Width || y >= Length) return true;
                return blocked[x, y];
            }

            public int Floor(int x, int y) => 0;
        }

        private sealed class RecordingTileSpawner : ITileSpawner
        {
            public readonly List<(int x, int y, int index)> Calls = new List<(int, int, int)>();
            public void SpawnTile(int x, int y, int tileIndex) => Calls.Add((x, y, tileIndex));
        }

        [Test]
        public void CalculateTileIndex_EncodesCorners_TL1_TR2_BL4_BR8()
        {
            // 2x2 sub-blocks probed at (0,0): corners are (0,1)=TL (1,1)=TR (0,0)=BL (1,0)=BR.
            Assert.AreEqual(0, MarchingSquares.CalculateTileIndex(new FakeLevel(new bool[2, 2]), 0, 0));

            var tl = new bool[2, 2]; tl[0, 1] = true;
            Assert.AreEqual(1, MarchingSquares.CalculateTileIndex(new FakeLevel(tl), 0, 0));

            var tr = new bool[2, 2]; tr[1, 1] = true;
            Assert.AreEqual(2, MarchingSquares.CalculateTileIndex(new FakeLevel(tr), 0, 0));

            var bl = new bool[2, 2]; bl[0, 0] = true;
            Assert.AreEqual(4, MarchingSquares.CalculateTileIndex(new FakeLevel(bl), 0, 0));

            var br = new bool[2, 2]; br[1, 0] = true;
            Assert.AreEqual(8, MarchingSquares.CalculateTileIndex(new FakeLevel(br), 0, 0));

            var all = new bool[2, 2] { { true, true }, { true, true } };
            Assert.AreEqual(15, MarchingSquares.CalculateTileIndex(new FakeLevel(all), 0, 0));
        }

        [Test]
        public void CalculateTileIndex_OutOfBounds_CountsAsBlocked()
        {
            var level = new FakeLevel(new bool[2, 2]);
            // Probing at (1,1): TR/BR/TL corners fall outside the 2x2 level.
            Assert.AreEqual(1 + 2 + 8, MarchingSquares.CalculateTileIndex(level, 1, 1));
        }

        [Test]
        public void Tile_SweepsEveryInteriorCornerOnce()
        {
            var spawner = new RecordingTileSpawner();
            MarchingSquares.Tile(new FakeLevel(new bool[4, 3]), spawner);

            Assert.AreEqual((4 - 1) * (3 - 1), spawner.Calls.Count);
            Assert.IsTrue(spawner.Calls.All(c => c.index == 0));
            Assert.AreEqual((0, 0, 0), spawner.Calls[0]);
            Assert.AreEqual((2, 1, 0), spawner.Calls[^1]);
        }
    }

    public class LevelRasterizerTests
    {
        [Test]
        public void Rasterize_StampsRoomsAndHallwayFloors()
        {
            var level = new Level(20, 10);
            var roomA = new Room(new RectInt(2, 2, 4, 4));
            var roomB = new Room(new RectInt(12, 2, 4, 4));
            var hallway = new Hallway(HallwayDirection.Right, new Vector2Int(3, 2), roomA)
            {
                EndRoom = roomB,
                EndPosition = new Vector2Int(0, 2)
            };
            level.AddRoom(roomA);
            level.AddRoom(roomB);
            level.AddHallway(hallway);

            TileGrid tiles = LevelRasterizer.Rasterize(level);

            Assert.AreEqual(20, tiles.Width);
            Assert.AreEqual(10, tiles.Height);
            Assert.AreEqual(TileType.Floor, tiles[3, 3], "inside room A");
            Assert.AreEqual(TileType.Floor, tiles[13, 3], "inside room B");
            Assert.AreEqual(TileType.Wall, tiles[0, 0], "canvas border");
            Assert.AreEqual(TileType.Wall, tiles[8, 7], "open space stays wall");
            // Hallway runs (5,4) → (12,4); tiles strictly between the rooms must be carved.
            for (int x = 6; x <= 11; x++)
            {
                Assert.AreEqual(TileType.Floor, tiles[x, 4], $"hallway tile x={x}");
            }
        }

        [Test]
        public void DrawLine_ClipsOutOfBoundsInsteadOfThrowing()
        {
            var tiles = new TileGrid(4, 4);
            LevelRasterizer.DrawLine(tiles, new Vector2Int(-2, 1), new Vector2Int(6, 1), TileType.Floor);
            for (int x = 0; x < 4; x++)
            {
                Assert.AreEqual(TileType.Floor, tiles[x, 1]);
            }
        }
    }

    public class RoomLayoutGeneratorTests
    {
        private static DungeonLayoutConfig MakeConfig()
        {
            return new DungeonLayoutConfig
            {
                Width = 48,
                Length = 48,
                RoomTemplates = new List<RoomTemplate> { new RoomTemplate("std", 12, 4, 6, 4, 6) },
                DoorDistanceFromEdge = 1,
                MinHallwayLength = 3,
                MaxHallwayLength = 5,
                MaxRoomCount = 8,
                MinRoomDistance = 1
            };
        }

        private static string Fingerprint(Level level)
        {
            string rooms = string.Join("|", level.Rooms.Select(r => $"{r.Area}:{r.Type}"));
            string hallways = string.Join("|", level.Hallways.Select(h => $"{h.StartPositionAbsolute}>{h.EndPositionAbsolute}"));
            return rooms + "#" + hallways;
        }

        [Test]
        public void Generate_SameSeed_ProducesIdenticalLevel()
        {
            var generator = new RoomLayoutGenerator();
            Level first = generator.Generate(MakeConfig(), new Random(12345));
            Level second = generator.Generate(MakeConfig(), new Random(12345));

            Assert.AreEqual(Fingerprint(first), Fingerprint(second));
        }

        [Test]
        public void Generate_GrowsATree_WithinBounds_WithoutOverlap()
        {
            var config = MakeConfig();
            Level level = new RoomLayoutGenerator().Generate(config, new Random(12345));

            Assert.That(level.Rooms.Count, Is.GreaterThanOrEqualTo(3));
            Assert.That(level.Rooms.Count, Is.LessThanOrEqualTo(config.MaxRoomCount));
            // Each attached room brings exactly one hallway → the layout is a tree.
            Assert.AreEqual(level.Rooms.Count - 1, level.Hallways.Count);

            var levelRect = new RectInt(1, 1, config.Width - 2, config.Length - 2);
            foreach (Room room in level.Rooms)
            {
                Assert.IsTrue(levelRect.Contains(room.Area), $"room {room.Area} out of bounds");
            }

            for (int i = 0; i < level.Rooms.Count; i++)
            {
                for (int j = i + 1; j < level.Rooms.Count; j++)
                {
                    Assert.IsFalse(level.Rooms[i].Area.Overlaps(level.Rooms[j].Area),
                        $"rooms {i} and {j} overlap");
                }
            }
        }

        [Test]
        public void Generate_BindsHallwaysToRooms_AndCountsConnectedness()
        {
            Level level = new RoomLayoutGenerator().Generate(MakeConfig(), new Random(12345));

            foreach (Hallway hallway in level.Hallways)
            {
                Assert.IsNotNull(hallway.StartRoom);
                Assert.IsNotNull(hallway.EndRoom);
                CollectionAssert.Contains(level.Rooms.ToList(), hallway.StartRoom);
                CollectionAssert.Contains(level.Rooms.ToList(), hallway.EndRoom);
            }

            int totalConnectedness = level.Rooms.Sum(r => r.Connectedness);
            Assert.AreEqual(level.Hallways.Count * 2, totalConnectedness);
        }

        [Test]
        public void Generate_AssignsStartExitAndBossRoles()
        {
            Level level = new RoomLayoutGenerator().Generate(MakeConfig(), new Random(12345));
            Assert.That(level.Rooms.Count, Is.GreaterThanOrEqualTo(3));

            Assert.IsNotNull(level.PlayerStartRoom);
            Assert.AreEqual(RoomType.Start, level.PlayerStartRoom.Type);
            Assert.AreEqual(1, level.Rooms.Count(r => r.Type == RoomType.Start));
            Assert.AreEqual(1, level.Rooms.Count(r => r.Type == RoomType.Exit));
            Assert.AreEqual(1, level.Rooms.Count(r => r.Type == RoomType.Boss));
            // Start and Exit are dead ends by construction.
            Assert.AreEqual(1, level.PlayerStartRoom.Connectedness);
        }

        [Test]
        public void Generate_EmptyTemplateList_ReturnsEmptyLevel()
        {
            var config = MakeConfig();
            config.RoomTemplates.Clear();
            Level level = new RoomLayoutGenerator().Generate(config, new Random(1));

            Assert.AreEqual(0, level.Rooms.Count);
            Assert.AreEqual(0, level.Hallways.Count);
            Assert.IsNull(level.PlayerStartRoom);
        }
    }

    internal sealed class RecordingDecorationSpawner : IDecorationSpawner
    {
        public readonly List<(GameObject prefab, Vector2 center, float rotation)> Calls =
            new List<(GameObject, Vector2, float)>();

        public void SpawnDecoration(GameObject prefab, Vector2 gridCenter, float yRotation)
            => Calls.Add((prefab, gridCenter, yRotation));
    }

    internal sealed class CountingDecoratorRule : BaseDecoratorRule
    {
        public int ApplyCount;

        public override bool CanBeApplied(TileGrid tiles, Room room) => true;

        public override void Apply(TileGrid tiles, Room room, Random random, IDecorationSpawner spawner)
            => ApplyCount++;
    }

    public class PatternMatchingDecoratorRuleTests
    {
        private static (TileGrid tiles, Room room) MakeCarvedRoom()
        {
            var tiles = new TileGrid(6, 6);
            var room = new Room(new RectInt(1, 1, 4, 4));
            LevelRasterizer.FillRect(tiles, room.Area, TileType.Floor);
            return (tiles, room);
        }

        private static Array2DWrapper<TileType> Pattern(int width, int height, params TileType[] cells)
        {
            var pattern = new Array2DWrapper<TileType>(width, height);
            for (int i = 0; i < cells.Length; i++)
            {
                pattern[i % width, i / width] = cells[i];
            }
            return pattern;
        }

        [Test]
        public void FindOccurrences_SingleFloorCell_MatchesWholeRoom()
        {
            (TileGrid tiles, Room room) = MakeCarvedRoom();
            var rule = ScriptableObject.CreateInstance<PatternMatchingDecoratorRule>();
            rule.Configure(null, Pattern(1, 1, TileType.Floor), Pattern(1, 1, TileType.Noop));

            Assert.AreEqual(16, rule.FindOccurrences(tiles, room).Count);
            Assert.IsTrue(rule.CanBeApplied(tiles, room));
            Object.DestroyImmediate(rule);
        }

        [Test]
        public void FindOccurrences_FloorAgainstTopWall_MatchesWallAdjacentCells()
        {
            (TileGrid tiles, Room room) = MakeCarvedRoom();
            var rule = ScriptableObject.CreateInstance<PatternMatchingDecoratorRule>();
            rule.Configure(null,
                Pattern(1, 2, TileType.Floor, TileType.Wall),
                Pattern(1, 2, TileType.Noop, TileType.Noop));

            IReadOnlyList<Vector2Int> occurrences = rule.FindOccurrences(tiles, room);
            Assert.AreEqual(4, occurrences.Count);
            Assert.IsTrue(occurrences.All(o => o.y == 4), "matches hug the top wall row");
            Object.DestroyImmediate(rule);
        }

        [Test]
        public void Apply_WritesFillSkippingNoop_AndReportsPatternCenter()
        {
            (TileGrid tiles, Room room) = MakeCarvedRoom();
            var rule = ScriptableObject.CreateInstance<PatternMatchingDecoratorRule>();
            rule.Configure(null,
                Pattern(1, 2, TileType.Floor, TileType.Wall),
                Pattern(1, 2, TileType.Item, TileType.Noop),
                prefabRotation: 90f);

            var spawner = new RecordingDecorationSpawner();
            rule.Apply(tiles, room, new Random(3), spawner);

            var itemCells = new List<Vector2Int>();
            for (int y = 0; y < tiles.Height; y++)
            {
                for (int x = 0; x < tiles.Width; x++)
                {
                    if (tiles[x, y] == TileType.Item) itemCells.Add(new Vector2Int(x, y));
                }
            }

            Assert.AreEqual(1, itemCells.Count);
            Vector2Int placed = itemCells[0];
            Assert.AreEqual(4, placed.y);
            Assert.AreEqual(TileType.Wall, tiles[placed.x, 5], "Noop fill must not touch the wall");

            Assert.AreEqual(1, spawner.Calls.Count);
            Assert.AreEqual(new Vector2(placed.x + 0.5f, placed.y + 1f), spawner.Calls[0].center);
            Assert.AreEqual(90f, spawner.Calls[0].rotation);
            Object.DestroyImmediate(rule);
        }
    }

    public class CompositeDecoratorRuleTests
    {
        private static PatternMatchingDecoratorRule MakeRule(TileType match, TileType fillWith)
        {
            var rule = ScriptableObject.CreateInstance<PatternMatchingDecoratorRule>();
            var placement = new Array2DWrapper<TileType>(1, 1);
            placement[0, 0] = match;
            var fill = new Array2DWrapper<TileType>(1, 1);
            fill[0, 0] = fillWith;
            rule.Configure(null, placement, fill);
            return rule;
        }

        [Test]
        public void AndRule_FiresOnlyWhenAllChildrenCan()
        {
            var tiles = new TileGrid(6, 6);
            var room = new Room(new RectInt(1, 1, 4, 4));
            LevelRasterizer.FillRect(tiles, room.Area, TileType.Floor);

            PatternMatchingDecoratorRule possible = MakeRule(TileType.Floor, TileType.Noop);
            PatternMatchingDecoratorRule impossible = MakeRule(TileType.DecoratedWall, TileType.Noop);

            var and = ScriptableObject.CreateInstance<AndDecoratorRule>();
            and.Configure(possible, impossible);
            Assert.IsFalse(and.CanBeApplied(tiles, room));

            and.Configure(possible, possible);
            Assert.IsTrue(and.CanBeApplied(tiles, room));

            Object.DestroyImmediate(and);
            Object.DestroyImmediate(possible);
            Object.DestroyImmediate(impossible);
        }

        [Test]
        public void OrRule_AppliesAnApplicableChild()
        {
            var tiles = new TileGrid(6, 6);
            var room = new Room(new RectInt(1, 1, 4, 4));
            LevelRasterizer.FillRect(tiles, room.Area, TileType.Floor);

            PatternMatchingDecoratorRule possible = MakeRule(TileType.Floor, TileType.Item);
            PatternMatchingDecoratorRule impossible = MakeRule(TileType.DecoratedWall, TileType.Noop);

            var or = ScriptableObject.CreateInstance<OrDecoratorRule>();
            or.Configure(impossible, possible);

            Assert.IsTrue(or.CanBeApplied(tiles, room));
            or.Apply(tiles, room, new Random(5), new RecordingDecorationSpawner());

            bool anyItem = false;
            for (int y = 0; y < tiles.Height; y++)
            {
                for (int x = 0; x < tiles.Width; x++)
                {
                    anyItem |= tiles[x, y] == TileType.Item;
                }
            }
            Assert.IsTrue(anyItem, "the applicable child must have been applied");

            Object.DestroyImmediate(or);
            Object.DestroyImmediate(possible);
            Object.DestroyImmediate(impossible);
        }

        [Test]
        public void RoomTypeGate_DefaultsToAllRoomTypes()
        {
            var rule = ScriptableObject.CreateInstance<CountingDecoratorRule>();
            Assert.IsTrue(rule.RoomTypes.HasFlag(RoomType.Default));
            Assert.IsTrue(rule.RoomTypes.HasFlag(RoomType.Boss));
            Assert.IsTrue(rule.RoomTypes.HasFlag(RoomType.Kitchen));
            Object.DestroyImmediate(rule);
        }
    }

    public class RoomDecoratorTests
    {
        private static Level MakeSingleRoomLevel(out Room room)
        {
            var level = new Level(10, 10);
            room = new Room(new RectInt(2, 2, 3, 3));
            level.AddRoom(room);
            return level;
        }

        [Test]
        public void Decorate_ConsumesRuleAvailability()
        {
            Level level = MakeSingleRoomLevel(out _);
            var tiles = LevelRasterizer.Rasterize(level);
            var rule = ScriptableObject.CreateInstance<CountingDecoratorRule>();

            new RoomDecorator().Decorate(level, tiles,
                new[] { new RuleAvailability(rule, 2) }, new Random(1), null);

            Assert.AreEqual(2, rule.ApplyCount);
            Object.DestroyImmediate(rule);
        }

        [Test]
        public void Decorate_UnlimitedRule_StopsAtRoomBudgetOrTryLimit()
        {
            // 3x3 room: decoration budget (3*3*4 = 36) binds before the 50-try limit.
            Level level = MakeSingleRoomLevel(out Room smallRoom);
            var tiles = LevelRasterizer.Rasterize(level);
            var rule = ScriptableObject.CreateInstance<CountingDecoratorRule>();

            new RoomDecorator().Decorate(level, tiles,
                new[] { new RuleAvailability(rule) }, new Random(1), null);
            Assert.AreEqual(smallRoom.Area.width * smallRoom.Area.height * 4, rule.ApplyCount);

            // 4x4 room: budget (64) exceeds the try limit, so 50 tries bind.
            var bigLevel = new Level(12, 12);
            bigLevel.AddRoom(new Room(new RectInt(2, 2, 4, 4)));
            rule.ApplyCount = 0;
            new RoomDecorator().Decorate(bigLevel, LevelRasterizer.Rasterize(bigLevel),
                new[] { new RuleAvailability(rule) }, new Random(1), null);
            Assert.AreEqual(RoomDecorator.MaxTriesPerRoom, rule.ApplyCount);

            Object.DestroyImmediate(rule);
        }

        [Test]
        public void Decorate_FiltersRulesByRoomType()
        {
            Level level = MakeSingleRoomLevel(out Room room);
            room.Type = RoomType.Default;
            var tiles = LevelRasterizer.Rasterize(level);
            var rule = ScriptableObject.CreateInstance<CountingDecoratorRule>();
            rule.RoomTypes = RoomType.Treasure;

            new RoomDecorator().Decorate(level, tiles,
                new[] { new RuleAvailability(rule, 5) }, new Random(1), null);

            Assert.AreEqual(0, rule.ApplyCount);
            Object.DestroyImmediate(rule);
        }
    }

    public class LevelPipelineTests
    {
        private sealed class RecordingTileSpawner : ITileSpawner
        {
            public int Calls;
            public void SpawnTile(int x, int y, int tileIndex) => Calls++;
        }

        private static DungeonLayoutConfig MakeConfig()
        {
            return new DungeonLayoutConfig
            {
                Width = 32,
                Length = 32,
                RoomTemplates = new List<RoomTemplate> { new RoomTemplate("std", 6, 4, 5, 4, 5) },
                MaxRoomCount = 4
            };
        }

        [Test]
        public void Pipeline_LayoutThenRasterize_PopulatesContext()
        {
            var context = new LevelContext(MakeConfig(), seed: 42);
            new LevelPipeline()
                .Add(new RoomLayoutStage())
                .Add(new RasterizeStage())
                .Run(context);

            Assert.IsNotNull(context.Layout);
            Assert.IsNotNull(context.Tiles);
            Assert.AreEqual(32, context.Tiles.Width);
            Assert.AreEqual(32, context.Tiles.Height);
        }

        [Test]
        public void TileSpawnStage_SweepsWholeGrid()
        {
            var context = new LevelContext(MakeConfig(), seed: 42);
            var spawner = new RecordingTileSpawner();
            new LevelPipeline()
                .Add(new RoomLayoutStage())
                .Add(new RasterizeStage())
                .Add(new TileSpawnStage(spawner))
                .Run(context);

            Assert.AreEqual(31 * 31, spawner.Calls);
        }

        [Test]
        public void Stages_ThrowWhenPrerequisitesMissing()
        {
            Assert.Throws<System.InvalidOperationException>(
                () => new RasterizeStage().Process(new LevelContext(MakeConfig(), 1)));
            Assert.Throws<System.InvalidOperationException>(
                () => new TileSpawnStage(new RecordingTileSpawner()).Process(new LevelContext(MakeConfig(), 1)));
        }

        [Test]
        public void Pipeline_SameSeed_ProducesIdenticalTiles()
        {
            TileGrid Run()
            {
                var context = new LevelContext(MakeConfig(), seed: 777);
                new LevelPipeline().Add(new RoomLayoutStage()).Add(new RasterizeStage()).Run(context);
                return context.Tiles;
            }

            TileGrid first = Run();
            TileGrid second = Run();
            for (int y = 0; y < first.Height; y++)
            {
                for (int x = 0; x < first.Width; x++)
                {
                    Assert.AreEqual(first[x, y], second[x, y], $"tile ({x},{y}) differs");
                }
            }
        }
    }
}
