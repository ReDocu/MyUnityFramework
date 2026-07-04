using Unity.Entities;

namespace Framework.DOTS
{
    /// <summary>
    /// Linear movement speed in units per second, used by <see cref="MoveToDestinationSystem"/>.
    /// </summary>
    public struct MovementSpeed : IComponentData
    {
        /// <summary>Speed in world units per second.</summary>
        public float Value;
    }
}
