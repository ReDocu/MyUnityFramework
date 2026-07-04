using Framework.Core;

namespace Framework.ProcGen.Streaming
{
    /// <summary>
    /// Ask the track to speed up/slow down (e.g. a pickup effect). Replaces royal-run's
    /// Apple → LevelGenerator hard reference chain with an EventBus message;
    /// <see cref="ChunkStreamer"/> subscribes while enabled.
    /// </summary>
    public readonly struct TrackSpeedChangeRequest : IEvent
    {
        public readonly float Delta;

        public TrackSpeedChangeRequest(float delta) => Delta = delta;
    }

    /// <summary>
    /// Raised by <see cref="ChunkStreamer"/> after the track speed actually changed
    /// (post-clamp). Game-side reactions — camera FOV punch, gravity Z adjustment, VFX —
    /// subscribe here instead of being called directly as in royal-run.
    /// </summary>
    public readonly struct TrackSpeedChanged : IEvent
    {
        public readonly float OldSpeed;
        public readonly float NewSpeed;
        public readonly float RequestedDelta;

        public TrackSpeedChanged(float oldSpeed, float newSpeed, float requestedDelta)
        {
            OldSpeed = oldSpeed;
            NewSpeed = newSpeed;
            RequestedDelta = requestedDelta;
        }
    }
}
