using System.Collections.Generic;
using Framework.Pooling;
using UnityEngine;
using Random = System.Random;

namespace Framework.ProcGen.Streaming
{
    /// <summary>
    /// Base for chunk content that must re-randomize on every reuse. royal-run filled chunks
    /// in <c>Start()</c> and destroyed them, which breaks under pooling (Start runs once per
    /// instance) — here content is (re)built in <see cref="Populate"/> and torn down via
    /// <see cref="IPoolable.OnDespawned"/>. Under a <see cref="ChunkStreamer"/> leave
    /// <see cref="populateOnSpawned"/> off: the streamer calls Populate with its seeded run
    /// RNG right after spawning. Enable it only for standalone pooled chunks (non-deterministic).
    /// Override <see cref="OnPopulate"/> and place content with <see cref="SpawnContent"/>;
    /// cleanup is then automatic.
    /// </summary>
    public abstract class PooledChunk : MonoBehaviour, IPoolable
    {
        [SerializeField] private bool populateOnSpawned;

        private readonly List<GameObject> spawnedContent = new List<GameObject>();
        private Random fallbackRandom;

        public bool IsPopulated { get; private set; }

        /// <summary>Build (or rebuild) the chunk's randomized content.</summary>
        public void Populate(Random random)
        {
            if (IsPopulated) Clear();
            OnPopulate(random);
            IsPopulated = true;
        }

        /// <summary>Tear down populated content; safe to call when not populated.</summary>
        public void Clear()
        {
            if (!IsPopulated) return;
            OnClear();
            IsPopulated = false;
        }

        /// <summary>Spawn per-run content parented to this chunk and tracked for auto-cleanup.</summary>
        protected GameObject SpawnContent(GameObject prefab, Vector3 worldPosition, Quaternion rotation)
        {
            GameObject go = PoolManager.Spawn(prefab, worldPosition, rotation, transform);
            if (go != null) spawnedContent.Add(go);
            return go;
        }

        protected abstract void OnPopulate(Random random);

        /// <summary>Default cleanup despawns everything placed via <see cref="SpawnContent"/>.</summary>
        protected virtual void OnClear()
        {
            for (int i = spawnedContent.Count - 1; i >= 0; i--)
            {
                PoolManager.Despawn(spawnedContent[i]);
            }
            spawnedContent.Clear();
        }

        void IPoolable.OnSpawned()
        {
            if (populateOnSpawned)
            {
                fallbackRandom ??= new Random();
                Populate(fallbackRandom);
            }
        }

        void IPoolable.OnDespawned() => Clear();
    }
}
