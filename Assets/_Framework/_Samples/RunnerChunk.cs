using Framework.ProcGen.Streaming;
using UnityEngine;

namespace Framework.Samples
{
    /// <summary>
    /// Demo chunk for the runner sample: rerolls fence obstacles (and an occasional pickup)
    /// every time the pool hands it out — content lives in <see cref="OnPopulate"/>, never in
    /// <c>Start</c>, so recycled chunks re-randomize. Lane collisions are prevented by
    /// <see cref="LaneOccupancy"/>'s no-replacement draws.
    /// </summary>
    public sealed class RunnerChunk : PooledChunk
    {
        [SerializeField] private GameObject _fencePrefab;
        [SerializeField] private GameObject _pickupPrefab;

        private readonly LaneOccupancy _lanes = new LaneOccupancy(-2.5f, 0f, 2.5f);

        protected override void OnPopulate(System.Random random)
        {
            _lanes.Reset();

            if (_fencePrefab != null)
            {
                int fences = random.Next(0, _lanes.LaneCount);
                for (int i = 0; i < fences; i++)
                {
                    if (!_lanes.TryOccupyRandomLane(random, out _, out float laneX)) break;
                    SpawnContent(_fencePrefab, transform.position + new Vector3(laneX, 0.5f, 0f), Quaternion.identity);
                }
            }

            if (_pickupPrefab != null && random.Next(0, 3) == 0
                && _lanes.TryOccupyRandomLane(random, out _, out float pickupX))
            {
                SpawnContent(_pickupPrefab, transform.position + new Vector3(pickupX, 0.8f, 0f), Quaternion.identity);
            }
        }
    }
}
