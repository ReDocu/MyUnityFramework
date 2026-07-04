using System;
using System.Collections.Generic;
using Framework.Core;
using Framework.Pooling;
using UnityEngine;
using Random = System.Random;

namespace Framework.ProcGen.Streaming
{
    /// <summary>
    /// Treadmill track driver: keeps a fixed window of chunks laid out along +Z, scrolls them
    /// toward −Z every frame, and when one passes a chunk length behind
    /// <see cref="recycleAnchor"/> it is despawned to the pool and a fresh chunk appears at
    /// the end. Extracted from royal-run's <c>LevelGenerator</c>, modernized: Destroy/
    /// Instantiate → <c>PoolManager</c> reuse (content re-randomized via
    /// <see cref="PooledChunk.Populate"/> with the seeded run RNG), <c>Camera.main</c> →
    /// injected anchor transform, pickup→generator→camera reference chain → EventBus
    /// (<see cref="TrackSpeedChangeRequest"/> in, <see cref="TrackSpeedChanged"/> out;
    /// gravity/FOV reactions stay game-side). <see cref="Advance"/> is public so tests and
    /// editor tools can tick the track synchronously.
    /// </summary>
    public class ChunkStreamer : MonoBehaviour
    {
        [Header("Chunks")]
        [SerializeField] private CheckpointIntervalChunkSelector chunkSelector = new CheckpointIntervalChunkSelector();
        [SerializeField] private Transform chunkParent;
        [Tooltip("Chunks recycle once a chunk length behind this transform (usually the camera). Defaults to this transform.")]
        [SerializeField] private Transform recycleAnchor;

        [Header("Track")]
        [SerializeField, Min(1)] private int startingChunkCount = 12;
        [SerializeField] private float chunkLength = 10f;
        [SerializeField] private float moveSpeed = 8f;
        [SerializeField] private float minMoveSpeed = 2f;
        [SerializeField] private float maxMoveSpeed = 20f;

        [Header("Run")]
        [SerializeField] private int seed;
        [SerializeField] private bool randomizeSeedOnBegin = true;
        [SerializeField] private bool beginOnStart = true;

        private readonly List<GameObject> activeChunks = new List<GameObject>();
        private Random random;
        private int chunksSpawned;

        /// <summary>Custom selector override; when null the serialized default is used.</summary>
        public IChunkSelector Selector { get; set; }

        public float MoveSpeed => moveSpeed;
        public float ChunkLength => chunkLength;
        public int ChunksSpawned => chunksSpawned;
        public bool IsRunning => random != null;
        public IReadOnlyList<GameObject> ActiveChunks => activeChunks;

        public event Action<GameObject> ChunkSpawned;
        public event Action<GameObject> ChunkRecycled;

        private void OnEnable() => EventBus<TrackSpeedChangeRequest>.Subscribe(OnSpeedChangeRequest);
        private void OnDisable() => EventBus<TrackSpeedChangeRequest>.Unsubscribe(OnSpeedChangeRequest);

        private void Start()
        {
            if (beginOnStart) Begin();
        }

        private void Update() => Advance(Time.deltaTime);

        [ContextMenu("Begin")]
        public void Begin()
        {
            if (randomizeSeedOnBegin) seed = Environment.TickCount;
            BeginWithSeed(seed);
        }

        /// <summary>Deterministic run: same seed, selector and chunk content → same track.</summary>
        public void BeginWithSeed(int runSeed)
        {
            seed = runSeed;
            random = new Random(runSeed);
            ClearTrack();
            for (int i = 0; i < startingChunkCount; i++) SpawnChunk();
        }

        /// <summary>Despawn all active chunks and reset the spawn counter.</summary>
        public void ClearTrack()
        {
            for (int i = activeChunks.Count - 1; i >= 0; i--)
            {
                PoolManager.Despawn(activeChunks[i]);
            }
            activeChunks.Clear();
            chunksSpawned = 0;
        }

        /// <summary>Scroll the track one tick and recycle chunks that fell behind the anchor.</summary>
        public void Advance(float deltaTime)
        {
            if (!IsRunning) return;

            float dz = moveSpeed * deltaTime;
            for (int i = 0; i < activeChunks.Count; i++)
            {
                activeChunks[i].transform.position += new Vector3(0f, 0f, -dz);
            }

            float anchorZ = (recycleAnchor != null ? recycleAnchor : transform).position.z;
            for (int i = activeChunks.Count - 1; i >= 0; i--)
            {
                GameObject chunk = activeChunks[i];
                if (!TrackMath.ShouldRecycle(chunk.transform.position.z, anchorZ, chunkLength)) continue;

                activeChunks.RemoveAt(i);
                ChunkRecycled?.Invoke(chunk);
                PoolManager.Despawn(chunk);
                SpawnChunk();
            }
        }

        /// <summary>Clamped speed change; raises <see cref="TrackSpeedChanged"/> only on an actual change.</summary>
        public void ChangeMoveSpeed(float delta)
        {
            float newSpeed = TrackMath.ClampSpeed(moveSpeed, delta, minMoveSpeed, maxMoveSpeed);
            if (Mathf.Approximately(newSpeed, moveSpeed)) return;

            float oldSpeed = moveSpeed;
            moveSpeed = newSpeed;
            EventBus<TrackSpeedChanged>.Raise(new TrackSpeedChanged(oldSpeed, newSpeed, delta));
        }

        private void SpawnChunk()
        {
            float lastChunkZ = activeChunks.Count > 0 ? activeChunks[^1].transform.position.z : 0f;
            float spawnZ = TrackMath.NextSpawnZ(transform.position.z, lastChunkZ, activeChunks.Count, chunkLength);

            GameObject prefab = (Selector ?? chunkSelector)?.SelectChunk(chunksSpawned, random);
            if (prefab == null) return;

            var spawnPosition = new Vector3(transform.position.x, transform.position.y, spawnZ);
            Transform parent = chunkParent != null ? chunkParent : transform;
            GameObject chunk = PoolManager.Spawn(prefab, spawnPosition, Quaternion.identity, parent);
            if (chunk == null) return;

            activeChunks.Add(chunk);
            chunksSpawned++;

            if (chunk.TryGetComponent(out PooledChunk pooledChunk))
            {
                pooledChunk.Populate(random);
            }
            ChunkSpawned?.Invoke(chunk);
        }

        private void OnSpeedChangeRequest(TrackSpeedChangeRequest request) => ChangeMoveSpeed(request.Delta);
    }
}
