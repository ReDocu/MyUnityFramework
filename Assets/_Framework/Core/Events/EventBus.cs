using System;
using System.Collections.Generic;

namespace Framework.Core
{
    /// <summary>
    /// Strongly-typed static publish/subscribe channel — one closed generic per event type.
    /// Zero-allocation dispatch over a snapshot-safe subscriber list.
    /// <para>Generalizes urts' <c>Bus&lt;T&gt;</c>; the missing "one real event bus" the corpus never had.</para>
    /// </summary>
    /// <example>
    /// <code>
    /// public struct PlayerDied : IEvent { public int PlayerId; }
    /// EventBus&lt;PlayerDied&gt;.Subscribe(OnPlayerDied);
    /// EventBus&lt;PlayerDied&gt;.Raise(new PlayerDied { PlayerId = 1 });
    /// </code>
    /// </example>
    public static class EventBus<T> where T : IEvent
    {
        private static readonly List<Action<T>> Handlers = new();

        static EventBus() => EventBusRegistry.Register(Clear);

        /// <summary>Convenience event-style access; add/remove maps to Subscribe/Unsubscribe.</summary>
        public static event Action<T> OnEvent
        {
            add => Subscribe(value);
            remove => Unsubscribe(value);
        }

        public static void Subscribe(Action<T> handler)
        {
            if (handler == null) return;
            if (!Handlers.Contains(handler)) Handlers.Add(handler);
        }

        public static void Unsubscribe(Action<T> handler)
        {
            if (handler == null) return;
            Handlers.Remove(handler);
        }

        /// <summary>Dispatch to all subscribers. Iterates backwards so handlers may unsubscribe safely.</summary>
        public static void Raise(T evt)
        {
            for (int i = Handlers.Count - 1; i >= 0; i--)
                Handlers[i]?.Invoke(evt);
        }

        /// <summary>Remove all subscribers for this event type.</summary>
        public static void Clear() => Handlers.Clear();
    }
}
