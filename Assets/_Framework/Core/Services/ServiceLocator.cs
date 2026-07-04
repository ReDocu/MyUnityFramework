using System;
using System.Collections.Generic;
using UnityEngine;

namespace Framework.Core
{
    /// <summary>
    /// Lightweight global service registry. Register concrete systems (audio, save,
    /// scene loader...) once, resolve them anywhere without <c>FindObjectOfType</c>.
    /// Statics are reset on play-mode start so it is safe with domain reload disabled.
    /// </summary>
    public static class ServiceLocator
    {
        private static readonly Dictionary<Type, object> Services = new();

        /// <summary>Register (or replace) the service instance for type <typeparamref name="T"/>.</summary>
        public static void Register<T>(T service) where T : class
        {
            if (service == null) throw new ArgumentNullException(nameof(service));
            Services[typeof(T)] = service;
        }

        /// <summary>Remove the registration for <typeparamref name="T"/> if present.</summary>
        public static void Unregister<T>() where T : class => Services.Remove(typeof(T));

        /// <summary>
        /// Remove the registration for <typeparamref name="T"/> only if <paramref name="instance"/>
        /// is the currently registered service — guards a tearing-down owner against clearing a
        /// registration that was already replaced by a newer instance.
        /// </summary>
        public static void UnregisterIf<T>(T instance) where T : class
        {
            if (instance != null && TryGet(out T current) && ReferenceEquals(current, instance))
                Unregister<T>();
        }

        /// <summary>True and outputs the service if registered.</summary>
        public static bool TryGet<T>(out T service) where T : class
        {
            if (Services.TryGetValue(typeof(T), out var obj))
            {
                service = (T)obj;
                return true;
            }
            service = null;
            return false;
        }

        /// <summary>Resolve a required service. Throws if not registered.</summary>
        public static T Get<T>() where T : class
        {
            if (Services.TryGetValue(typeof(T), out var obj)) return (T)obj;
            throw new InvalidOperationException(
                $"[ServiceLocator] No service registered for '{typeof(T).Name}'.");
        }

        /// <summary>True if a service of type <typeparamref name="T"/> is registered.</summary>
        public static bool IsRegistered<T>() where T : class => Services.ContainsKey(typeof(T));

        /// <summary>Remove all registrations.</summary>
        public static void Clear() => Services.Clear();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => Services.Clear();
    }
}
