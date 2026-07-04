using System;

namespace Framework.Core
{
    /// <summary>
    /// Plain, allocation-free countdown timer. Tick it manually from an Update loop.
    /// Replaces the countless inline <c>Time.time</c>/deltaTime accumulators scattered
    /// across the example projects (fire cooldowns, spawn intervals, i-frames...).
    /// </summary>
    public class CountdownTimer
    {
        public float Duration { get; private set; }
        public float TimeRemaining { get; private set; }
        public bool IsRunning { get; private set; }

        /// <summary>Raised once when the timer reaches zero.</summary>
        public event Action Finished;

        public CountdownTimer(float duration = 0f) => Duration = duration;

        /// <summary>0 at start → 1 when finished. Useful for radial-fill UI.</summary>
        public float Progress => Duration <= 0f ? 1f : 1f - (TimeRemaining / Duration);

        public bool IsFinished => !IsRunning && TimeRemaining <= 0f;

        /// <summary>Start (or restart) the timer, optionally with a new duration.</summary>
        public void Start(float? duration = null)
        {
            if (duration.HasValue) Duration = duration.Value;
            TimeRemaining = Duration;
            IsRunning = Duration > 0f;
            if (!IsRunning) Finished?.Invoke();
        }

        public void Stop() => IsRunning = false;

        public void Reset() => TimeRemaining = Duration;

        /// <summary>Advance the timer. Returns true on the frame it finishes.</summary>
        public bool Tick(float deltaTime)
        {
            if (!IsRunning) return false;

            TimeRemaining -= deltaTime;
            if (TimeRemaining > 0f) return false;

            TimeRemaining = 0f;
            IsRunning = false;
            Finished?.Invoke();
            return true;
        }
    }
}
