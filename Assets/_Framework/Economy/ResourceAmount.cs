using System;
using UnityEngine;

namespace Framework.Economy
{
    /// <summary>
    /// A serializable <c>(ResourceType, int)</c> pair — one line item of a cost or a starting
    /// balance. The atomic, designer-editable building block of <see cref="ResourceCost"/> and of
    /// <see cref="ResourceStoreProvider"/> seed balances.
    /// <para>
    /// Generalized from urts-course's <c>SupplyCostSO</c>, which hard-coded a fixed
    /// <c>Minerals int + MineralsSO</c> / <c>Gas int + GasSO</c> layout. Modernized into a single
    /// reusable element so a cost/balance can list arbitrarily many currencies.
    /// </para>
    /// </summary>
    [Serializable]
    public struct ResourceAmount
    {
        /// <summary>Which currency this line refers to.</summary>
        [field: SerializeField] public ResourceType Type { get; private set; }

        /// <summary>How much of <see cref="Type"/> this line represents.</summary>
        [field: SerializeField] public int Amount { get; private set; }

        public ResourceAmount(ResourceType type, int amount) : this()
        {
            Type = type;
            Amount = amount;
        }
    }
}
