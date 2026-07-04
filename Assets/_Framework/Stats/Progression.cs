using System;
using System.Collections.Generic;
using UnityEngine;

namespace Framework.Stats
{
    /// <summary>
    /// Data asset holding per-class → per-stat → per-level value curves. A stat's base value
    /// for a given class and level is read from a serialized <c>float[]</c> (index = level−1),
    /// clamping to the last entry beyond the defined range. Flattened into a nested dictionary
    /// on first access. Modernized from RPG-master's <c>Progression</c>.
    /// </summary>
    [CreateAssetMenu(fileName = "Progression", menuName = "Framework/Stats/Progression")]
    public sealed class Progression : ScriptableObject
    {
        [SerializeField] private ClassProgression[] _characterClasses = Array.Empty<ClassProgression>();

        private Dictionary<CharacterClass, Dictionary<Stat, float[]>> _lookup;

        /// <summary>Base value of <paramref name="stat"/> for a class at a 1-based level (0 if undefined).</summary>
        public float GetStat(Stat stat, CharacterClass characterClass, int level)
        {
            BuildLookup();

            if (!_lookup.TryGetValue(characterClass, out var stats)) return 0f;
            if (!stats.TryGetValue(stat, out float[] levels) || levels.Length == 0) return 0f;

            if (level <= 0) return levels[0];
            if (level > levels.Length) return levels[levels.Length - 1]; // clamp high levels
            return levels[level - 1];
        }

        /// <summary>Number of levels defined for <paramref name="stat"/> on a class (0 if none).</summary>
        public int GetLevels(Stat stat, CharacterClass characterClass)
        {
            BuildLookup();
            if (!_lookup.TryGetValue(characterClass, out var stats)) return 0;
            return stats.TryGetValue(stat, out float[] levels) ? levels.Length : 0;
        }

        private void BuildLookup()
        {
            if (_lookup != null) return;

            _lookup = new Dictionary<CharacterClass, Dictionary<Stat, float[]>>();
            if (_characterClasses == null) return;

            foreach (ClassProgression classProgression in _characterClasses)
            {
                var statLookup = new Dictionary<Stat, float[]>();
                if (classProgression.Stats != null)
                {
                    foreach (StatProgression statProgression in classProgression.Stats)
                        statLookup[statProgression.Stat] = statProgression.Levels ?? Array.Empty<float>();
                }
                _lookup[classProgression.Class] = statLookup;
            }
        }

        // Rebuild lazily; nulled on load so edits survive disabled domain reload.
        private void OnEnable() => _lookup = null;

        [Serializable]
        private class ClassProgression
        {
            public CharacterClass Class;
            public StatProgression[] Stats;
        }

        [Serializable]
        private class StatProgression
        {
            public Stat Stat;
            public float[] Levels;
        }
    }
}
