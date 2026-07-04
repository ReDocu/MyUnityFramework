namespace Framework.Selection
{
    /// <summary>
    /// The command seam: a component on a selectable that can receive a generic order. Lets
    /// <see cref="SelectionManager.IssueCommand"/> fan a <see cref="SelectionCommandContext"/> out to
    /// the selection WITHOUT the framework knowing about movement/attack — those live in the game's
    /// implementation. Generalizes RealTimeStrategy-master's hard-coded <c>UnitCommandGiver</c>
    /// TryMove/TryTarget and parallels urts' <c>ICommand</c> dispatch as an injectable seam, so
    /// Framework.Selection stays movement-agnostic.
    /// </summary>
    public interface ISelectionCommandReceiver
    {
        /// <summary>Handle a command issued to this selected entity (move-to-point or target-entity).</summary>
        void ReceiveCommand(SelectionCommandContext context);
    }
}
