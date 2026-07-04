using System;
using System.Collections.Generic;

namespace Framework.ProcGen.Dungeon
{
    /// <summary>Grows the room/hallway graph into <see cref="LevelContext.Layout"/>.</summary>
    public sealed class RoomLayoutStage : IGenerationStage
    {
        private readonly RoomLayoutGenerator generator = new RoomLayoutGenerator();

        public void Process(LevelContext context)
        {
            context.Layout = generator.Generate(context.Config, context.Random);
        }
    }

    /// <summary>Stamps <see cref="LevelContext.Layout"/> into <see cref="LevelContext.Tiles"/>.</summary>
    public sealed class RasterizeStage : IGenerationStage
    {
        public void Process(LevelContext context)
        {
            if (context.Layout == null)
                throw new InvalidOperationException("RasterizeStage requires a Layout; run RoomLayoutStage first.");
            context.Tiles = LevelRasterizer.Rasterize(context.Layout);
        }
    }

    /// <summary>Sweeps the tiles with marching squares, emitting geometry through the spawner.</summary>
    public sealed class TileSpawnStage : IGenerationStage
    {
        private readonly ITileSpawner spawner;

        public TileSpawnStage(ITileSpawner spawner)
        {
            this.spawner = spawner ?? throw new ArgumentNullException(nameof(spawner));
        }

        public void Process(LevelContext context)
        {
            if (context.Tiles == null)
                throw new InvalidOperationException("TileSpawnStage requires Tiles; run RasterizeStage first.");
            MarchingSquares.Tile(new GridBackedLevel(context.Tiles), spawner);
        }
    }

    /// <summary>Runs decorator rules over every room, spawning props through the spawner.</summary>
    public sealed class DecorationStage : IGenerationStage
    {
        private readonly IEnumerable<RuleAvailability> rules;
        private readonly IDecorationSpawner spawner;

        public DecorationStage(IEnumerable<RuleAvailability> rules, IDecorationSpawner spawner)
        {
            this.rules = rules;
            this.spawner = spawner;
        }

        public void Process(LevelContext context)
        {
            if (context.Layout == null || context.Tiles == null)
                throw new InvalidOperationException("DecorationStage requires Layout and Tiles.");
            new RoomDecorator().Decorate(context.Layout, context.Tiles, rules, context.Random, spawner);
        }
    }
}
