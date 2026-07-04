using Framework.Core;
using UnityEngine;
using Random = System.Random;

namespace Framework.ProcGen.Dungeon
{
    /// <summary>
    /// Shared scaffolding for scene-side spawners (<see cref="TilesetTileSpawner"/>,
    /// <see cref="PrefabDecorationSpawner"/>): the caller-injected <see cref="Random"/> and
    /// <see cref="Scale"/>, the parent-container resolution, and edit-mode-safe clearing.
    /// </summary>
    public abstract class SceneSpawnerBase : MonoBehaviour
    {
        /// <summary>RNG for spawn variation; lazily seeded by the spawn method if the caller sets none.</summary>
        public Random Random { get; set; }

        /// <summary>World units per grid cell.</summary>
        public int Scale { get; set; } = 1;

        /// <summary>Container the spawned objects live under.</summary>
        protected abstract Transform Parent { get; }

        /// <summary>Remove previously spawned objects (edit-mode safe for rebuild tooling).</summary>
        public void Clear()
        {
            if (Application.isPlaying) Parent.DestroyChildren();
            else Parent.DestroyChildrenImmediate();
        }
    }
}
