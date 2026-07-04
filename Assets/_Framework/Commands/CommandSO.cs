using UnityEngine;

namespace Framework.Commands
{
    /// <summary>
    /// Optional ScriptableObject base so commands can be authored as data assets (one asset per
    /// ability/order), as urts did with its <c>BaseCommand</c>. Ships only game-neutral presentation
    /// fields; game-specific gating (tech-tree, placement restrictions) is added by subclasses.
    /// </summary>
    public abstract class CommandSO<TActor> : ScriptableObject, ICommand<TActor>
    {
        [field: SerializeField] public string DisplayName { get; private set; } = "Command";
        [field: SerializeField] public Sprite Icon { get; private set; }

        public abstract bool CanExecute(CommandContext<TActor> context);
        public abstract void Execute(CommandContext<TActor> context);

        /// <summary>Whether the command should be interactable in UI for this context (default true).</summary>
        public virtual bool IsEnabled(CommandContext<TActor> context) => true;
    }
}
