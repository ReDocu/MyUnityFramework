using UnityEngine;

namespace Framework.Commands
{
    /// <summary>
    /// The who/where/target bundle for one command invocation, generalized from urts'
    /// <c>CommandContext</c> (RTS-specific Owner / RaycastHit / MouseButton dropped). Generic in the
    /// actor type so a game injects its own unit/entity type without the framework knowing it.
    /// </summary>
    public readonly struct CommandContext<TActor>
    {
        public readonly TActor Source;
        public readonly TActor Target;
        public readonly Vector3 Position;
        public readonly int Index;

        public CommandContext(TActor source, Vector3 position, TActor target = default, int index = 0)
        {
            Source = source;
            Position = position;
            Target = target;
            Index = index;
        }
    }

    /// <summary>
    /// A command that can decide whether it applies to a context and then run — the stateless
    /// dispatch pattern from urts' <c>ICommand</c> (<c>CanHandle</c>/<c>Handle</c> → CanExecute/Execute).
    /// A dispatcher runs the first command whose <see cref="CanExecute"/> returns true.
    /// </summary>
    public interface ICommand<TActor>
    {
        bool CanExecute(CommandContext<TActor> context);
        void Execute(CommandContext<TActor> context);
    }
}
