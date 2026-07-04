namespace Framework.Core
{
    /// <summary>
    /// A single state in a <see cref="StateMachine"/>. Engine-agnostic: no UnityEngine
    /// dependency, so states are plain, unit-testable classes.
    /// </summary>
    public interface IState
    {
        /// <summary>Called once when this state becomes active.</summary>
        void Enter();

        /// <summary>Called every machine tick while active.</summary>
        void Tick(float deltaTime);

        /// <summary>Called once when leaving this state.</summary>
        void Exit();
    }
}
