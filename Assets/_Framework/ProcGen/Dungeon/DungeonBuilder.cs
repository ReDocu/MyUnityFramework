using System;
using UnityEngine;

namespace Framework.ProcGen.Dungeon
{
    /// <summary>
    /// Scene driver that wires the default pipeline (layout → rasterize → tile geometry →
    /// decoration) from inspector references and runs it. Replaces
    /// unity-procedural-level-generation's <c>LevelBuilder</c>; NavMesh baking and player
    /// warping stay game-side — subscribe to <see cref="LevelBuilt"/> and use
    /// <see cref="LevelToWorldPosition"/> for the start room. Seeded builds reproduce
    /// levels exactly (no <c>SharedLevelData</c> singleton).
    /// </summary>
    public class DungeonBuilder : MonoBehaviour
    {
        [SerializeField] private DungeonLayoutConfigSO config;
        [SerializeField] private TilesetTileSpawner tileSpawner;
        [SerializeField] private PrefabDecorationSpawner decorationSpawner;
        [SerializeField] private RuleAvailability[] decorationRules = new RuleAvailability[0];
        [SerializeField] private int seed;
        [SerializeField] private bool randomizeSeedOnBuild = true;
        [SerializeField] private int scale = 1;
        [SerializeField] private bool buildOnStart = true;

        /// <summary>Context of the most recent build, or null before the first one.</summary>
        public LevelContext LastBuild { get; private set; }

        public event Action<LevelContext> LevelBuilt;

        private void Start()
        {
            if (buildOnStart) Build();
        }

        [ContextMenu("Build")]
        public void Build()
        {
            if (randomizeSeedOnBuild) seed = Environment.TickCount;
            BuildWithSeed(seed);
        }

        /// <summary>Deterministic build: the same seed and config produce the same dungeon.</summary>
        public void BuildWithSeed(int buildSeed)
        {
            if (config == null)
            {
                Debug.LogError("DungeonBuilder has no DungeonLayoutConfigSO assigned.", this);
                return;
            }

            seed = buildSeed;
            var context = new LevelContext(config.ToConfig(), buildSeed, scale);

            var pipeline = new LevelPipeline()
                .Add(new RoomLayoutStage())
                .Add(new RasterizeStage());

            if (tileSpawner != null)
            {
                tileSpawner.Random = context.Random;
                tileSpawner.Scale = context.Scale;
                tileSpawner.Clear();
                pipeline.Add(new TileSpawnStage(tileSpawner));
            }
            if (decorationSpawner != null)
            {
                decorationSpawner.Random = context.Random;
                decorationSpawner.Scale = context.Scale;
                decorationSpawner.Clear();
                pipeline.Add(new DecorationStage(decorationRules, decorationSpawner));
            }

            pipeline.Run(context);

            LastBuild = context;
            LevelBuilt?.Invoke(context);
        }

        /// <summary>
        /// Grid→world conversion for cell-centered content (player spawn, props):
        /// <c>world = (grid − 1) · scale</c>, matching the original corpus' convention.
        /// </summary>
        public Vector3 LevelToWorldPosition(Vector2 levelPosition)
            => LevelGeometry.GridToWorld(levelPosition, scale);
    }
}
