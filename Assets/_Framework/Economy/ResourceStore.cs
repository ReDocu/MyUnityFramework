using System;
using System.Collections.Generic;

namespace Framework.Economy
{
    /// <summary>
    /// THE BANK. A plain C# instance store of <c>Dictionary&lt;ResourceType,int&gt;</c> balances with
    /// an instance <see cref="OnResourceChanged"/> event. All mutations are synchronous and
    /// allocation-light, so the whole cost/affordability model is EditMode-testable without a play loop.
    /// <para>
    /// The de-staticed, de-networked replacement for urts-course's <c>static
    /// Dictionary&lt;Owner,int&gt; Supplies.Minerals/Gas</c> (global mutable state read directly by
    /// commands) and RealTimeStrategy's Mirror <c>[SyncVar] int resources = 500</c>. Modernized to a
    /// per-instance object owned by <see cref="ResourceStoreProvider"/> and resolved via
    /// <see cref="Framework.Core.ServiceLocator"/> — nothing static survives a domain reload.
    /// </para>
    /// </summary>
    public sealed class ResourceStore
    {
        private readonly Dictionary<ResourceType, int> _balances = new();

        /// <summary>Raised after any balance changes; carries old/new/delta for the affected currency.</summary>
        public event Action<ResourceChange> OnResourceChanged;

        /// <summary>
        /// Create a store, optionally seeded with starting balances. Duplicate line items for the
        /// same currency accumulate. Null lines and null <see cref="ResourceAmount.Type"/> are skipped.
        /// </summary>
        public ResourceStore(IEnumerable<ResourceAmount> startingBalances = null)
        {
            if (startingBalances == null) return;

            foreach (var line in startingBalances)
            {
                if (line.Type == null) continue;
                _balances[line.Type] = (_balances.TryGetValue(line.Type, out var existing) ? existing : 0)
                                       + line.Amount;
            }
        }

        /// <summary>Current balance of <paramref name="type"/>; 0 if never seeded.</summary>
        public int GetBalance(ResourceType type)
        {
            if (type == null) return 0;
            return _balances.TryGetValue(type, out var value) ? value : 0;
        }

        /// <summary>True if the balance of <paramref name="type"/> is at least <paramref name="amount"/>.</summary>
        public bool CanAfford(ResourceType type, int amount)
        {
            if (type == null) return amount <= 0;
            return GetBalance(type) >= amount;
        }

        /// <summary>True if every line item in <paramref name="cost"/> is fully covered. Free costs pass.</summary>
        public bool CanAfford(in ResourceCost cost)
        {
            if (cost.IsFree) return true;

            var amounts = cost.Amounts;
            for (int i = 0; i < amounts.Length; i++)
            {
                var line = amounts[i];
                if (line.Type == null) continue;
                if (GetBalance(line.Type) < line.Amount) return false;
            }
            return true;
        }

        /// <summary>Increase (income path) the balance of <paramref name="type"/>; raises the change event.</summary>
        public void Add(ResourceType type, int amount)
        {
            if (type == null || amount == 0) return;
            SetBalance(type, GetBalance(type) + amount);
        }

        /// <summary>
        /// Spend a single currency if affordable. Returns false (and mutates nothing / raises nothing)
        /// when the balance is insufficient.
        /// </summary>
        public bool Spend(ResourceType type, int amount)
        {
            if (!CanAfford(type, amount)) return false;
            if (amount == 0) return true;
            SetBalance(type, GetBalance(type) - amount);
            return true;
        }

        /// <summary>
        /// All-or-nothing multi-currency spend. Verifies the full <paramref name="cost"/> is affordable
        /// first, then deducts every line item; if any currency is short, NOTHING is deducted.
        /// </summary>
        public bool TrySpend(in ResourceCost cost)
        {
            if (!CanAfford(cost)) return false;
            if (cost.IsFree) return true;

            var amounts = cost.Amounts;
            for (int i = 0; i < amounts.Length; i++)
            {
                var line = amounts[i];
                if (line.Type == null) continue;
                SetBalance(line.Type, GetBalance(line.Type) - line.Amount);
            }
            return true;
        }

        /// <summary>Set the balance of <paramref name="type"/> outright; raises the change event when it differs.</summary>
        public void SetBalance(ResourceType type, int amount)
        {
            if (type == null) return;

            int old = GetBalance(type);
            if (old == amount) return;

            _balances[type] = amount;
            OnResourceChanged?.Invoke(new ResourceChange(type, old, amount));
        }
    }
}
