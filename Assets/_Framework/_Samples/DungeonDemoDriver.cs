using Framework.ProcGen.Dungeon;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Framework.Samples
{
    /// <summary>
    /// Hotkeys + synchronous verification wrapper for the dungeon demo: R rebuilds with a random
    /// seed, T rebuilds deterministically. <see cref="BuildDeterministic"/> is the unfocused-editor
    /// verification path — same seed, same dungeon.
    /// </summary>
    public sealed class DungeonDemoDriver : MonoBehaviour
    {
        [SerializeField] private DungeonBuilder _builder;
        [SerializeField] private int _verifySeed = 42;

        public DungeonBuilder Builder => _builder;

        /// <summary>Number of <see cref="DungeonBuilder.LevelBuilt"/> events observed.</summary>
        public int BuildsCompleted { get; private set; }

        private void OnEnable()
        {
            if (_builder != null) _builder.LevelBuilt += OnBuilt;
        }

        private void OnDisable()
        {
            if (_builder != null) _builder.LevelBuilt -= OnBuilt;
        }

        /// <summary>Deterministic rebuild with the configured verify seed.</summary>
        public LevelContext BuildDeterministic()
        {
            if (_builder == null) return null;

            _builder.BuildWithSeed(_verifySeed);
            return _builder.LastBuild;
        }

        private void OnBuilt(LevelContext context) => BuildsCompleted++;

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null || _builder == null) return;

            if (keyboard.rKey.wasPressedThisFrame) _builder.Build();
            if (keyboard.tKey.wasPressedThisFrame) BuildDeterministic(); // same path as verification
        }
    }
}
