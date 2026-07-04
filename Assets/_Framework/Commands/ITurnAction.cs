using System;
using System.Collections.Generic;

namespace Framework.Commands
{
    /// <summary>
    /// A turn-based action targeting a position of type <typeparamref name="TPosition"/> (a
    /// GridPosition, an int, a Transform…). Start/complete lifecycle via the <see cref="Take"/>
    /// callback. Generalized from the Turn-Based-Strategy <c>BaseAction</c>, decoupled from
    /// GridPosition/Unit so the contract is grid-agnostic and testable.
    /// </summary>
    public interface ITurnAction<TPosition>
    {
        string ActionName { get; }
        int PointCost { get; }
        bool IsActive { get; }
        IReadOnlyList<TPosition> GetValidPositions();
        bool IsValidPosition(TPosition position);

        /// <summary>Begin the (possibly multi-frame) action; <paramref name="onComplete"/> runs when it finishes.</summary>
        void Take(TPosition target, Action onComplete);
    }

    /// <summary>A scored candidate position for AI action selection (generalized from TBS EnemyAIAction).</summary>
    public readonly struct ActionScore<TPosition>
    {
        public readonly TPosition Position;
        public readonly int Value;
        public ActionScore(TPosition position, int value) { Position = position; Value = value; }
    }
}
