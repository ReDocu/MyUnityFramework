using Unity.Entities;

namespace Framework.DOTS
{
    /// <summary>
    /// Remaining lifetime of an entity in seconds. <see cref="LifetimeSystem"/> ticks the value
    /// down every frame and destroys the entity once it reaches zero.
    /// </summary>
    public struct Lifetime : IComponentData
    {
        /// <summary>Seconds left before the entity is destroyed.</summary>
        public float Value;
    }
}
