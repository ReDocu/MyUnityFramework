using UnityEngine;
using Random = System.Random;

namespace Framework.ProcGen.Streaming
{
    /// <summary>
    /// Decides which chunk prefab the streamer spawns next. Seam extracted from royal-run's
    /// <c>LevelGenerator.ChooseChunkToSpawn</c> so games can plug difficulty ramps, biome
    /// sequences, etc.; the stock implementation is <see cref="CheckpointIntervalChunkSelector"/>.
    /// </summary>
    public interface IChunkSelector
    {
        /// <param name="spawnIndex">0-based count of chunks spawned so far this run.</param>
        /// <param name="random">Run RNG — use this (not UnityEngine.Random) to stay deterministic.</param>
        GameObject SelectChunk(int spawnIndex, Random random);
    }
}
