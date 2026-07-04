using Framework.Core;

namespace Framework.Economy
{
    /// <summary>
    /// A readonly <see cref="IEvent"/> payload describing a single balance change on a
    /// <see cref="ResourceStore"/>: <c>{Type, OldAmount, NewAmount}</c> with a computed
    /// <see cref="Delta"/>. Doubles as the argument of the instance
    /// <see cref="ResourceStore.OnResourceChanged"/> event and as an optional Core
    /// <see cref="EventBus{T}"/> broadcast.
    /// <para>
    /// Generalized from urts-course's <c>SupplyEvent</c> struct payload, and shaped after the
    /// framework's Combat <c>DamageInfo</c>-style instance-event convention. Modernized to be an
    /// allocation-free readonly struct that flows through either the instance event or the typed bus.
    /// </para>
    /// </summary>
    public readonly struct ResourceChange : IEvent
    {
        /// <summary>The currency whose balance changed.</summary>
        public readonly ResourceType Type;

        /// <summary>Balance before the change.</summary>
        public readonly int OldAmount;

        /// <summary>Balance after the change.</summary>
        public readonly int NewAmount;

        /// <summary>Signed change (negative when spent, positive when added).</summary>
        public int Delta => NewAmount - OldAmount;

        public ResourceChange(ResourceType type, int oldAmount, int newAmount)
        {
            Type = type;
            OldAmount = oldAmount;
            NewAmount = newAmount;
        }
    }
}
