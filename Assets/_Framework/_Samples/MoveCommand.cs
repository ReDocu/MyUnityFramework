using Framework.Commands;
using Framework.Grid;

namespace Framework.Samples
{
    /// <summary>
    /// Plain-C# <see cref="ICommand{TActor}"/> that adapts a world-space click
    /// (<see cref="CommandContext{TActor}.Position"/>) into a <see cref="MoveAction"/> invocation,
    /// demonstrating the framework's stateless dispatch pattern. <see cref="CanExecute"/> converts the
    /// position via <see cref="GridSystem{TGridObject}.WorldToGrid"/> and checks the source unit's valid
    /// positions; <see cref="Execute"/> runs the source's move. Generalized from urts' <c>ICommand</c> —
    /// the RTS-specific Owner / RaycastHit / MouseButton dropped in favour of the generic context.
    /// </summary>
    public sealed class MoveCommand : ICommand<TacticsUnit>
    {
        private readonly GridSystem<TacticsCell> _grid;

        public MoveCommand(GridSystem<TacticsCell> grid) => _grid = grid;

        public bool CanExecute(CommandContext<TacticsUnit> context)
        {
            TacticsUnit src = context.Source;
            if (_grid == null || src == null || src.Move == null) return false;
            return src.Move.IsValidPosition(_grid.WorldToGrid(context.Position));
        }

        public void Execute(CommandContext<TacticsUnit> context)
        {
            TacticsUnit src = context.Source;
            if (_grid == null || src == null || src.Move == null) return;
            src.Move.Take(_grid.WorldToGrid(context.Position), null);
        }
    }
}
