using Unity.Entities;
using Unity.Mathematics;

namespace Framework.DOTS
{
    /// <summary>
    /// Axis-aligned bounds an entity wanders inside. When the entity gets within
    /// <see cref="ArrivalThreshold"/> of its current <see cref="Destination"/>,
    /// <see cref="RandomDestinationSystem"/> picks a new random destination inside [Min, Max].
    /// </summary>
    public struct WanderArea : IComponentData
    {
        /// <summary>Minimum corner of the wander bounds (inclusive).</summary>
        public float3 Min;

        /// <summary>Maximum corner of the wander bounds (inclusive).</summary>
        public float3 Max;

        /// <summary>Distance to the destination below which the entity counts as arrived.</summary>
        public float ArrivalThreshold;
    }
}
