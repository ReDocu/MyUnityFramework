using UnityEngine;

namespace Framework.ProcGen.Streaming
{
    /// <summary>
    /// Pure math for treadmill-style endless tracks (world moves toward the player along −Z,
    /// chunks recycle behind the anchor). Extracted from royal-run's <c>LevelGenerator</c>
    /// so spawn/recycle/speed decisions are testable without a scene.
    /// </summary>
    public static class TrackMath
    {
        /// <summary>Z where the next chunk belongs: at the origin for an empty track, else one length past the last chunk.</summary>
        public static float NextSpawnZ(float originZ, float lastChunkZ, int activeChunkCount, float chunkLength)
        {
            return activeChunkCount == 0 ? originZ : lastChunkZ + chunkLength;
        }

        /// <summary>True when a chunk has fully passed the recycle anchor (one chunk length behind it).</summary>
        public static bool ShouldRecycle(float chunkZ, float anchorZ, float chunkLength)
        {
            return chunkZ <= anchorZ - chunkLength;
        }

        /// <summary>Apply a speed delta clamped to the track's speed range.</summary>
        public static float ClampSpeed(float currentSpeed, float delta, float minSpeed, float maxSpeed)
        {
            return Mathf.Clamp(currentSpeed + delta, minSpeed, maxSpeed);
        }

        /// <summary>Advance a chunk's Z one tick (track scrolls toward −Z).</summary>
        public static float Step(float z, float speed, float deltaTime)
        {
            return z - speed * deltaTime;
        }
    }
}
