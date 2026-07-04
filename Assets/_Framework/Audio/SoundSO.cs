using UnityEngine;

namespace Framework.Audio
{
    /// <summary>
    /// Data-only description of a sound: clip, mixer channel, volume/pitch and optional
    /// per-play pitch randomization. Lifted from the game-feel course's <c>SoundSO</c> and
    /// generalized so any project authors its sounds as assets rather than in code.
    /// </summary>
    [CreateAssetMenu(menuName = "Framework/Audio/Sound", fileName = "Sound")]
    public class SoundSO : ScriptableObject
    {
        /// <summary>Which mixer group a sound is routed to (and whether it is treated as music).</summary>
        public enum AudioChannel { Sfx, Music }

        [field: SerializeField] public AudioClip Clip { get; private set; }
        [field: SerializeField] public AudioChannel Channel { get; private set; } = AudioChannel.Sfx;
        [field: SerializeField] public bool Loop { get; private set; }

        [field: SerializeField, Range(0f, 1f)] public float Volume { get; private set; } = 1f;
        [field: SerializeField, Range(0.1f, 3f)] public float Pitch { get; private set; } = 1f;

        [Tooltip("Vary pitch slightly on each play to avoid the 'machine-gun' repetition effect.")]
        [field: SerializeField] public bool RandomizePitch { get; private set; }
        [field: SerializeField, Range(0f, 1f)] public float PitchRandomRange { get; private set; } = 0.1f;

        /// <summary>Resolve the pitch for a single playback, applying randomization when enabled.</summary>
        public float ResolvePitch() =>
            RandomizePitch ? Pitch + Random.Range(-PitchRandomRange, PitchRandomRange) : Pitch;
    }
}
