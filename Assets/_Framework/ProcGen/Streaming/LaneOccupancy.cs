using System;
using System.Collections.Generic;
using Random = System.Random;

namespace Framework.ProcGen.Streaming
{
    /// <summary>
    /// Random lane picking without replacement, for spreading chunk content (obstacles,
    /// pickups) across runner lanes so nothing double-stacks. Extracted from royal-run's
    /// <c>Chunk.SelectLane</c>/<c>availableLanes</c> as a pure, reusable helper —
    /// <see cref="Reset"/> before repopulating a recycled chunk.
    /// </summary>
    public sealed class LaneOccupancy
    {
        private readonly float[] lanePositions;
        private readonly List<int> available;

        public LaneOccupancy(params float[] lanePositions)
        {
            this.lanePositions = lanePositions ?? throw new ArgumentNullException(nameof(lanePositions));
            available = new List<int>(lanePositions.Length);
            Reset();
        }

        public int LaneCount => lanePositions.Length;
        public int AvailableCount => available.Count;

        /// <summary>Position of a lane by index (occupied or not).</summary>
        public float GetLanePosition(int laneIndex) => lanePositions[laneIndex];

        /// <summary>Occupy a random free lane; false when all lanes are taken.</summary>
        public bool TryOccupyRandomLane(Random random, out int laneIndex, out float lanePosition)
        {
            if (available.Count == 0)
            {
                laneIndex = -1;
                lanePosition = 0f;
                return false;
            }

            int pick = random.Next(0, available.Count);
            laneIndex = available[pick];
            available.RemoveAt(pick);
            lanePosition = lanePositions[laneIndex];
            return true;
        }

        /// <summary>Free all lanes (call before repopulating a recycled chunk).</summary>
        public void Reset()
        {
            available.Clear();
            for (int i = 0; i < lanePositions.Length; i++) available.Add(i);
        }
    }
}
