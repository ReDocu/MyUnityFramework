using System;
using System.Collections.Generic;
using UnityEngine;

namespace Framework.Economy
{
    /// <summary>
    /// A serializable set of <see cref="ResourceAmount"/> line items describing what something
    /// costs across multiple currencies. Consumed by <see cref="ResourceStore.CanAfford(in ResourceCost)"/>
    /// and <see cref="ResourceStore.TrySpend"/>; pure data, so the affordability math is EditMode-testable.
    /// <para>
    /// Generalized from urts-course's <c>SupplyCostSO</c> (a fixed Minerals/Gas duo) and
    /// RealTimeStrategy's single <c>int price</c>. Modernized into an N-currency array so one store
    /// can price buildings/units in any mix of resources.
    /// </para>
    /// </summary>
    [Serializable]
    public struct ResourceCost
    {
        /// <summary>The individual per-currency line items; may be null/empty for a free item.</summary>
        [field: SerializeField] public ResourceAmount[] Amounts { get; private set; }

        public ResourceCost(ResourceAmount[] amounts) : this()
        {
            Amounts = amounts;
        }

        /// <summary>True when nothing is required (no line items).</summary>
        public bool IsFree => Amounts == null || Amounts.Length == 0;

        /// <summary>Read-only view of the line items for enumeration.</summary>
        public IReadOnlyList<ResourceAmount> Lines => Amounts;
    }
}
