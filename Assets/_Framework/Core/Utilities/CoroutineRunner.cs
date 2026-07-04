using System;
using System.Collections;
using UnityEngine;

namespace Framework.Core
{
    /// <summary>
    /// A persistent host for running coroutines from non-MonoBehaviour code and for
    /// one-shot delayed calls. Canonicalizes the <c>RunAfterDelay</c>/<c>Invoke</c>/
    /// <c>SelfDestruct</c> helpers that were re-invented in nearly every example.
    /// </summary>
    public class CoroutineRunner : PersistentSingleton<CoroutineRunner>
    {
        /// <summary>Run an arbitrary coroutine on the shared runner (null while quitting).</summary>
        public static Coroutine Run(IEnumerator routine)
        {
            if (routine == null) return null;
            CoroutineRunner runner = Instance;
            return runner != null ? runner.StartCoroutine(routine) : null;
        }

        /// <summary>Stop a coroutine previously started via <see cref="Run"/>.</summary>
        public static void Stop(Coroutine routine)
        {
            if (routine != null && HasInstance) Instance.StopCoroutine(routine);
        }

        /// <summary>Invoke <paramref name="action"/> after <paramref name="delay"/> seconds (scaled time). Null while quitting.</summary>
        public static Coroutine RunAfterDelay(float delay, Action action)
        {
            if (action == null) return null;
            CoroutineRunner runner = Instance;
            return runner != null ? runner.StartCoroutine(DelayRoutine(delay, action, false)) : null;
        }

        /// <summary>Invoke <paramref name="action"/> after <paramref name="delay"/> seconds of real (unscaled) time. Null while quitting.</summary>
        public static Coroutine RunAfterDelayRealtime(float delay, Action action)
        {
            if (action == null) return null;
            CoroutineRunner runner = Instance;
            return runner != null ? runner.StartCoroutine(DelayRoutine(delay, action, true)) : null;
        }

        /// <summary>Invoke <paramref name="action"/> on the next frame. Null while quitting.</summary>
        public static Coroutine RunNextFrame(Action action)
        {
            if (action == null) return null;
            CoroutineRunner runner = Instance;
            return runner != null ? runner.StartCoroutine(NextFrameRoutine(action)) : null;
        }

        private static IEnumerator DelayRoutine(float delay, Action action, bool realtime)
        {
            if (realtime) yield return new WaitForSecondsRealtime(delay);
            else yield return new WaitForSeconds(delay);
            action();
        }

        private static IEnumerator NextFrameRoutine(Action action)
        {
            yield return null;
            action();
        }
    }
}
