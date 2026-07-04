namespace Framework.Core
{
    /// <summary>
    /// Optional abstract convenience base for <see cref="IState"/> so concrete states
    /// only override the hooks they need.
    /// </summary>
    public abstract class State : IState
    {
        public virtual void Enter() { }
        public virtual void Tick(float deltaTime) { }
        public virtual void Exit() { }
    }

    /// <summary>
    /// Convenience base for states that need typed access to a shared context object
    /// (e.g. the owning MonoBehaviour holding components), mirroring the
    /// "state-owns-context" pattern from the third-person-combat example.
    /// </summary>
    public abstract class State<TContext> : IState
    {
        protected readonly TContext Context;

        protected State(TContext context) => Context = context;

        public virtual void Enter() { }
        public virtual void Tick(float deltaTime) { }
        public virtual void Exit() { }
    }
}
