using System;
using UnityEngine;
using Random = System.Random;

namespace Framework.ProcGen.Streaming
{
    /// <summary>
    /// Default chunk selection: a random pick from the pool, with every Nth spawn replaced by
    /// the checkpoint chunk (never the very first). Lifted from royal-run's
    /// <c>LevelGenerator.ChooseChunkToSpawn</c> with injected RNG and null/empty guards.
    /// </summary>
    [Serializable]
    public class CheckpointIntervalChunkSelector : IChunkSelector
    {
        [SerializeField] private GameObject[] chunkPrefabs = new GameObject[0];
        [SerializeField] private GameObject checkpointChunkPrefab;
        [SerializeField, Min(0)] private int checkpointInterval = 8;

        public CheckpointIntervalChunkSelector()
        {
        }

        public CheckpointIntervalChunkSelector(GameObject[] chunkPrefabs,
            GameObject checkpointChunkPrefab = null, int checkpointInterval = 8)
        {
            this.chunkPrefabs = chunkPrefabs;
            this.checkpointChunkPrefab = checkpointChunkPrefab;
            this.checkpointInterval = checkpointInterval;
        }

        public GameObject SelectChunk(int spawnIndex, Random random)
        {
            bool isCheckpoint = checkpointChunkPrefab != null && checkpointInterval > 0
                                && spawnIndex != 0 && spawnIndex % checkpointInterval == 0;
            if (isCheckpoint) return checkpointChunkPrefab;

            if (chunkPrefabs == null || chunkPrefabs.Length == 0) return checkpointChunkPrefab;
            return chunkPrefabs[random.Next(0, chunkPrefabs.Length)];
        }
    }
}
