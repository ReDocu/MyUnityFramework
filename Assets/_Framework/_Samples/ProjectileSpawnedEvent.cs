using Framework.Core;
using UnityEngine;

namespace Framework.Samples
{
    /// <summary>
    /// Sample event carried on the Core <see cref="EventBus{T}"/> whenever the demo spawner fires,
    /// showing how decoupled systems (audio, counters, save) react to one broadcast.
    /// </summary>
    public struct ProjectileSpawnedEvent : IEvent
    {
        public Vector3 Position;
    }
}
