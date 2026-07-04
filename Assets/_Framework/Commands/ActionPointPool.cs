using UnityEngine;

namespace Framework.Commands
{
    /// <summary>
    /// A spend-and-refill action-point budget, the AP economy the TBS <c>Unit</c> hand-rolled.
    /// Plain C# so it is reusable and testable; a game resets it on <see cref="TurnSystem"/> changes.
    /// </summary>
    public sealed class ActionPointPool
    {
        public int Max { get; private set; }
        public int Current { get; private set; }

        public ActionPointPool(int max)
        {
            Max = Mathf.Max(0, max);
            Current = Max;
        }

        public bool CanSpend(int amount) => amount >= 0 && Current >= amount;

        public bool TrySpend(int amount)
        {
            if (!CanSpend(amount)) return false;
            Current -= amount;
            return true;
        }

        /// <summary>Refill to <see cref="Max"/> (e.g. at the start of the owner's turn).</summary>
        public void Reset() => Current = Max;

        public void SetMax(int max, bool refill = true)
        {
            Max = Mathf.Max(0, max);
            Current = refill ? Max : Mathf.Min(Current, Max);
        }
    }
}
