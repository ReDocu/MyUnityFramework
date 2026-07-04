using System.Collections.Generic;
using Framework.Core;
using UnityEngine;
using UnityEngine.Audio;

namespace Framework.Audio
{
    /// <summary>
    /// Central audio service. Plays <see cref="SoundSO"/> assets through a small pool of
    /// reusable <see cref="AudioSource"/>s, routes them to SFX/Music mixer groups and owns
    /// a single music track. Generalized from the game-feel <c>AudioManager</c>, with all
    /// game-specific event wiring removed — call <see cref="Play(SoundSO, Vector3?)"/> and
    /// <see cref="PlayMusic"/> from your own systems instead.
    /// </summary>
    public sealed class AudioManager : PersistentSingleton<AudioManager>
    {
        [Header("Mixing")]
        [Range(0f, 1f)][SerializeField] private float _masterVolume = 1f;
        [SerializeField] private AudioMixerGroup _sfxMixerGroup;
        [SerializeField] private AudioMixerGroup _musicMixerGroup;

        [Header("Content")]
        [Tooltip("Optional default library used by the string-keyed Play(id) overloads.")]
        [SerializeField] private SoundsCollectionSO _defaultCollection;

        [Header("Pooling")]
        [Tooltip("AudioSources pre-created for one-shot SFX. The pool grows if all are busy.")]
        [SerializeField] private int _initialSourcePool = 8;

        private readonly List<AudioSource> _sfxSources = new();
        private AudioSource _musicSource;

        /// <summary>Global multiplier applied to every sound's authored volume (0..1).</summary>
        public float MasterVolume
        {
            get => _masterVolume;
            set => _masterVolume = Mathf.Clamp01(value);
        }

        protected override void OnSingletonAwake()
        {
            for (int i = 0; i < _initialSourcePool; i++)
                _sfxSources.Add(CreateSource($"SFX Source {i}"));
            _musicSource = CreateSource("Music Source");
        }

        // ---- Public API -----------------------------------------------------

        /// <summary>Play a sound. Music-channel sounds replace the current music track.</summary>
        public AudioSource Play(SoundSO sound, Vector3? position = null)
        {
            if (sound == null || sound.Clip == null) return null;
            return sound.Channel == SoundSO.AudioChannel.Music
                ? PlayMusic(sound)
                : PlayOneShot(sound, position);
        }

        /// <summary>Play a random variant from an explicit set.</summary>
        public AudioSource PlayRandom(SoundSO[] variants, Vector3? position = null)
        {
            if (variants == null || variants.Length == 0) return null;
            return Play(variants[Random.Range(0, variants.Length)], position);
        }

        /// <summary>Play a random variant of a set looked up by id in the default collection.</summary>
        public AudioSource Play(string id, Vector3? position = null)
        {
            if (_defaultCollection != null && _defaultCollection.TryGet(id, out SoundSO[] variants))
                return PlayRandom(variants, position);
            Debug.LogWarning($"[AudioManager] No sound set '{id}' in the default collection.", this);
            return null;
        }

        /// <summary>Switch the music track, stopping any currently playing music.</summary>
        public AudioSource PlayMusic(SoundSO music)
        {
            if (music == null || music.Clip == null) return null;
            _musicSource.Stop();
            Configure(_musicSource, music, _musicMixerGroup);
            _musicSource.spatialBlend = 0f;
            _musicSource.loop = music.Loop;
            _musicSource.Play();
            return _musicSource;
        }

        public void StopMusic()
        {
            if (_musicSource != null) _musicSource.Stop();
        }

        // ---- Internals ------------------------------------------------------

        private AudioSource PlayOneShot(SoundSO sound, Vector3? position)
        {
            AudioSource source = GetFreeSource();
            Configure(source, sound, _sfxMixerGroup);
            if (position.HasValue)
            {
                source.transform.position = position.Value;
                source.spatialBlend = 1f; // 3D at a world point
            }
            else
            {
                source.spatialBlend = 0f; // 2D UI/global SFX
            }
            source.loop = sound.Loop;
            source.Play();
            return source;
        }

        private void Configure(AudioSource source, SoundSO sound, AudioMixerGroup group)
        {
            source.clip = sound.Clip;
            source.volume = sound.Volume * _masterVolume;
            source.pitch = sound.ResolvePitch();
            source.outputAudioMixerGroup = group;
        }

        private AudioSource GetFreeSource()
        {
            for (int i = 0; i < _sfxSources.Count; i++)
                if (!_sfxSources[i].isPlaying) return _sfxSources[i];

            AudioSource extra = CreateSource($"SFX Source {_sfxSources.Count}");
            _sfxSources.Add(extra);
            return extra;
        }

        private AudioSource CreateSource(string label)
        {
            var go = new GameObject(label);
            go.transform.SetParent(transform);
            var source = go.AddComponent<AudioSource>();
            source.playOnAwake = false;
            return source;
        }
    }
}
