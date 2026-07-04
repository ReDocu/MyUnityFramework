using System;
using Random = System.Random;

namespace Framework.ProcGen.Dungeon
{
    /// <summary>
    /// Shared state flowing through a <see cref="LevelPipeline"/> run: the seed-derived RNG,
    /// world scale, and the artifacts stages produce (<see cref="Layout"/>, then
    /// <see cref="Tiles"/>). Replaces both unity-procedural-level-generation's
    /// <c>SharedLevelData</c> singleton and its texture-asset data-bus between stages.
    /// </summary>
    public sealed class LevelContext
    {
        public DungeonLayoutConfig Config { get; }
        public int Seed { get; }
        public Random Random { get; }

        /// <summary>World units per grid cell.</summary>
        public int Scale { get; }

        /// <summary>Room/hallway graph, produced by <see cref="RoomLayoutStage"/>.</summary>
        public Level Layout { get; set; }

        /// <summary>Tile occupancy, produced by <see cref="RasterizeStage"/>.</summary>
        public TileGrid Tiles { get; set; }

        public LevelContext(DungeonLayoutConfig config, int seed, int scale = 1)
        {
            Config = config ?? throw new ArgumentNullException(nameof(config));
            Seed = seed;
            Scale = scale;
            Random = new Random(seed);
        }
    }
}
