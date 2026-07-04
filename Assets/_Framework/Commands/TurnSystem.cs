using System;
using UnityEngine;

namespace Framework.Commands
{
    /// <summary>
    /// Tracks whose turn it is and the turn number, supporting N sides. Plain C# (no singleton, no
    /// MonoBehaviour) so it is trivially unit-testable — generalized from the Turn-Based-Strategy
    /// <c>TurnSystem</c> (which was a MonoBehaviour singleton with a player/enemy bool).
    /// </summary>
    public sealed class TurnSystem
    {
        public int TurnNumber { get; private set; } = 1;
        public int SideCount { get; }
        public int ActiveSide { get; private set; }

        /// <summary>True when it is the first side's turn (e.g. the player in a 2-side game).</summary>
        public bool IsFirstSide => ActiveSide == 0;

        /// <summary>Raised after each <see cref="NextTurn"/>.</summary>
        public event Action<TurnSystem> TurnChanged;

        public TurnSystem(int sideCount = 2) => SideCount = Mathf.Max(1, sideCount);

        /// <summary>Advance to the next side; the turn number increments once per full round.</summary>
        public void NextTurn()
        {
            ActiveSide = (ActiveSide + 1) % SideCount;
            if (ActiveSide == 0) TurnNumber++;
            TurnChanged?.Invoke(this);
        }
    }
}
