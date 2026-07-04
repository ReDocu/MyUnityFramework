using System;
using System.Collections.Generic;
using UnityEngine;

namespace Framework.Audio
{
    /// <summary>
    /// A named library of sound sets. Replaces the game-feel <c>SoundsCollectionSO</c>'s
    /// hard-coded fields (GunShoot, Jump, Splat…) with string-keyed entries, so the same
    /// asset type serves any game. Request a set by id and a random variant is played.
    /// </summary>
    [CreateAssetMenu(menuName = "Framework/Audio/Sounds Collection", fileName = "SoundsCollection")]
    public class SoundsCollectionSO : ScriptableObject
    {
        [Serializable]
        public struct Entry
        {
            [Tooltip("Identifier used to request this set, e.g. \"Jump\", \"Explosion\".")]
            public string Id;

            [Tooltip("One or more variants; a random one is chosen each time it is played.")]
            public SoundSO[] Sounds;
        }

        [SerializeField] private Entry[] _entries;

        private Dictionary<string, SoundSO[]> _lookup;

        // Rebuild lazily; nulled on load so it survives edits and disabled domain reload.
        private void OnEnable() => _lookup = null;

        /// <summary>Get the variant set registered under <paramref name="id"/>, or null if absent.</summary>
        public SoundSO[] Get(string id)
        {
            _lookup ??= Build();
            return _lookup.TryGetValue(id, out var sounds) ? sounds : null;
        }

        /// <summary>True (and outputs a non-empty set) if <paramref name="id"/> is registered.</summary>
        public bool TryGet(string id, out SoundSO[] sounds)
        {
            sounds = Get(id);
            return sounds is { Length: > 0 };
        }

        private Dictionary<string, SoundSO[]> Build()
        {
            var map = new Dictionary<string, SoundSO[]>();
            if (_entries != null)
            {
                foreach (Entry e in _entries)
                    if (!string.IsNullOrEmpty(e.Id)) map[e.Id] = e.Sounds;
            }
            return map;
        }
    }
}
