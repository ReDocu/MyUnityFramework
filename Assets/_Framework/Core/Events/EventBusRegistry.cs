using System;
using System.Collections.Generic;
using UnityEngine;

namespace Framework.Core
{
    /// <summary>
    /// Tracks every <see cref="EventBus{T}"/> that has been used so their static
    /// subscriber lists can be flushed on play-mode start. This prevents stale
    /// subscribers from leaking across sessions when domain reload is disabled
    /// (Enter Play Mode Options) — the one real hazard of static event buses.
    /// </summary>
    public static class EventBusRegistry
    {
        private static readonly List<Action> ClearActions = new();

        internal static void Register(Action clearAction)
        {
            if (clearAction != null) ClearActions.Add(clearAction);
        }

        /// <summary>Clear every known event bus.</summary>
        public static void ClearAllBuses()
        {
            for (int i = 0; i < ClearActions.Count; i++) ClearActions[i]?.Invoke();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetOnPlay() => ClearAllBuses();
    }
}
