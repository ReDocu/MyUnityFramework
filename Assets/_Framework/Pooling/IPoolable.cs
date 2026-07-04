namespace Framework.Pooling
{
    /// <summary>
    /// Implement on any component of a pooled prefab to receive lifecycle callbacks
    /// when the instance is taken from / returned to its pool. Use these instead of
    /// <c>OnEnable</c>/<c>OnDisable</c> to reset state (velocity, health, timers…),
    /// because a pooled object is reused rather than created and destroyed.
    /// </summary>
    public interface IPoolable
    {
        /// <summary>Called after the instance is activated and positioned for reuse.</summary>
        void OnSpawned();

        /// <summary>Called just before the instance is deactivated and returned to the pool.</summary>
        void OnDespawned();
    }
}
