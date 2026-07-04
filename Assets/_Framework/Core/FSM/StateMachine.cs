using System;

namespace Framework.Core
{
    /// <summary>
    /// Minimal, engine-agnostic finite state machine. Drive it by calling
    /// <see cref="Tick"/> from an Update loop and <see cref="ChangeState"/> to transition.
    /// <para>Generalized from the third-person-combat hierarchical FSM (the corpus' cleanest).</para>
    /// </summary>
    public class StateMachine
    {
        /// <summary>The currently active state, or null before the first transition.</summary>
        public IState CurrentState { get; private set; }

        /// <summary>Raised after a transition completes: (previousState, newState).</summary>
        public event Action<IState, IState> StateChanged;

        /// <summary>Transition to <paramref name="newState"/>. No-op if it is already current.</summary>
        public void ChangeState(IState newState)
        {
            if (ReferenceEquals(newState, CurrentState)) return;

            var previous = CurrentState;
            previous?.Exit();
            CurrentState = newState;
            newState?.Enter();
            StateChanged?.Invoke(previous, newState);
        }

        /// <summary>Advance the active state. Call once per frame (or fixed step).</summary>
        public void Tick(float deltaTime) => CurrentState?.Tick(deltaTime);

        /// <summary>Force-exit the current state without entering a new one.</summary>
        public void Stop()
        {
            CurrentState?.Exit();
            var previous = CurrentState;
            CurrentState = null;
            if (previous != null) StateChanged?.Invoke(previous, null);
        }
    }
}
