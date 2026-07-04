using Framework.Core;
using Framework.ProcGen.Streaming;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Framework.Samples
{
    /// <summary>
    /// HUD + hotkeys for the runner demo: shows the live track speed and turns Up/Down arrows
    /// into <see cref="TrackSpeedChangeRequest"/> bus events — the same decoupled path a pickup
    /// would use. The streamer answers with <see cref="TrackSpeedChanged"/> only on real changes.
    /// </summary>
    public sealed class RunnerDemoDriver : MonoBehaviour
    {
        [SerializeField] private ChunkStreamer _streamer;
        [SerializeField] private TMP_Text _speedText;

        public ChunkStreamer Streamer => _streamer;

        /// <summary>Number of <see cref="TrackSpeedChanged"/> events observed — a verification counter.</summary>
        public int SpeedChangesObserved { get; private set; }

        private void OnEnable()
        {
            EventBus<TrackSpeedChanged>.Subscribe(OnSpeedChanged);
            RefreshLabel();
        }

        private void OnDisable() => EventBus<TrackSpeedChanged>.Unsubscribe(OnSpeedChanged);

        /// <summary>Request a clamped speed change over the event bus (Up/Down arrows do the same).</summary>
        public void RequestSpeedChange(float delta)
        {
            EventBus<TrackSpeedChangeRequest>.Raise(new TrackSpeedChangeRequest(delta));
        }

        private void OnSpeedChanged(TrackSpeedChanged evt)
        {
            SpeedChangesObserved++;
            RefreshLabel();
        }

        private void RefreshLabel()
        {
            if (_speedText != null && _streamer != null)
                _speedText.text = "Speed: " + _streamer.MoveSpeed.ToString("0.0") + "  (Up/Down to change)";
        }

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null) return;

            if (keyboard.upArrowKey.wasPressedThisFrame) RequestSpeedChange(2f);
            if (keyboard.downArrowKey.wasPressedThisFrame) RequestSpeedChange(-2f);
        }
    }
}
