using System;
using Framework.Core;
using UnityEngine;

namespace Framework.Stats
{
    /// <summary>
    /// Computes a character's stats from a <see cref="Progression"/> curve plus any
    /// <see cref="IModifierProvider"/> bonuses on the same GameObject, and tracks the current
    /// level from an optional <see cref="Experience"/> component. The stat formula is:
    /// <c>(base + Σ additive) × (1 + Σ percentage / 100)</c>. Modernized from RPG-master's
    /// <c>BaseStats</c>: PascalCase events, null-safe invocation, deferred level init via
    /// <see cref="LazyValue{T}"/>, no inline VFX/debug coupling.
    /// </summary>
    [DisallowMultipleComponent]
    public class BaseStats : MonoBehaviour
    {
        [Range(1, 99)][SerializeField] private int _startingLevel = 1;
        [SerializeField] private CharacterClass _characterClass = CharacterClass.Player;
        [SerializeField] private Progression _progression;

        [Tooltip("When off, GetStat skips the IModifierProvider scan (cheaper for static NPCs).")]
        [SerializeField] private bool _useModifiers;

        /// <summary>Raised once each time the character reaches a higher level.</summary>
        public event Action OnLevelUp;

        private LazyValue<int> _currentLevel;
        // Lazily created so GetStat/GetLevel are safe even if another component (e.g. Health via
        // IMaxHealthProvider) queries stats before this component's Awake runs.
        private LazyValue<int> CurrentLevel => _currentLevel ??= new LazyValue<int>(CalculateLevel);
        private Experience _experience;

        private void Awake() => _experience = GetComponent<Experience>();

        private void Start() => CurrentLevel.ForceInit();

        private void OnEnable()
        {
            if (_experience != null) _experience.OnExperienceGained += UpdateLevel;
        }

        private void OnDisable()
        {
            if (_experience != null) _experience.OnExperienceGained -= UpdateLevel;
        }

        /// <summary>The fully-modified value of <paramref name="stat"/> at the current level.</summary>
        public float GetStat(Stat stat)
            => (GetBaseStat(stat) + GetAdditiveModifier(stat)) * (1f + GetPercentageModifier(stat) / 100f);

        /// <summary>The character's current level (1-based).</summary>
        public int GetLevel() => CurrentLevel.Value;

        private float GetBaseStat(Stat stat)
            => _progression == null ? 0f : _progression.GetStat(stat, _characterClass, GetLevel());

        private void UpdateLevel()
        {
            int newLevel = CalculateLevel();
            if (newLevel > CurrentLevel.Value)
            {
                CurrentLevel.Value = newLevel;
                OnLevelUp?.Invoke();
            }
        }

        private float GetAdditiveModifier(Stat stat)
        {
            if (!_useModifiers) return 0f;

            float total = 0f;
            foreach (IModifierProvider provider in GetComponents<IModifierProvider>())
                foreach (float modifier in provider.GetAdditiveModifiers(stat))
                    total += modifier;
            return total;
        }

        private float GetPercentageModifier(Stat stat)
        {
            if (!_useModifiers) return 0f;

            float total = 0f;
            foreach (IModifierProvider provider in GetComponents<IModifierProvider>())
                foreach (float modifier in provider.GetPercentageModifiers(stat))
                    total += modifier;
            return total;
        }

        private int CalculateLevel()
        {
            if (_experience == null || _progression == null) return _startingLevel;

            float currentXp = _experience.GetPoints();
            int penultimateLevel = _progression.GetLevels(Stat.ExperienceToLevelUp, _characterClass);
            for (int level = 1; level <= penultimateLevel; level++)
            {
                float xpToLevelUp = _progression.GetStat(Stat.ExperienceToLevelUp, _characterClass, level);
                if (xpToLevelUp > currentXp) return level;
            }
            return penultimateLevel + 1;
        }
    }
}
