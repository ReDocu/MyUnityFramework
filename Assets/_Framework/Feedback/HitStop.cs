using Framework.Core;
using UnityEngine;

namespace Framework.Feedback
{
    /// <summary>
    /// Briefly freezes (or slows) game time for impact emphasis, then restores the previous
    /// time scale — the "hit stop" / "impact frames" juice technique. No example in the corpus
    /// implemented this, so it is authored fresh. Timing runs on unscaled time via the Core
    /// <see cref="CoroutineRunner"/>, so it works even when the caller is frozen or destroyed.
    /// </summary>
    public static class HitStop
    {
        private static bool _stopped;
        private static float _previousTimeScale = 1f;
        private static Coroutine _routine;

        public static bool IsStopped => _stopped;

        /// <summary>
        /// Freeze time for <paramref name="durationSeconds"/> (unscaled), setting the time scale to
        /// <paramref name="frozenTimeScale"/> (0 = full stop, small values = slow-mo), then restore.
        /// Overlapping calls re-arm the timer rather than stacking.
        /// </summary>
        public static void Stop(float durationSeconds, float frozenTimeScale = 0f)
        {
            if (durationSeconds <= 0f) return;

            if (!_stopped) _previousTimeScale = Time.timeScale;
            _stopped = true;
            Time.timeScale = Mathf.Clamp(frozenTimeScale, 0f, 1f);

            if (_routine != null) CoroutineRunner.Stop(_routine);
            _routine = CoroutineRunner.RunAfterDelayRealtime(durationSeconds, Resume);
        }

        /// <summary>Immediately restore the pre-hit-stop time scale.</summary>
        public static void Resume()
        {
            if (!_stopped) return;
            Time.timeScale = _previousTimeScale;
            _stopped = false;
            if (_routine != null) { CoroutineRunner.Stop(_routine); _routine = null; }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            _stopped = false;
            _previousTimeScale = 1f;
            _routine = null;
        }
    }
}
