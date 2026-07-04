using Unity.Entities;
using Unity.Mathematics;

namespace Framework.DOTS
{
    /// <summary>
    /// World-space position an entity is moving toward. Consumed by
    /// <see cref="MoveToDestinationSystem"/> together with <see cref="MovementSpeed"/>.
    /// </summary>
    public struct Destination : IComponentData
    {
        /// <summary>Target world-space position.</summary>
        public float3 Value;
    }
}
