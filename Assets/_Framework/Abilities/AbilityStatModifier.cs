using System;
using UnityEngine;

namespace Framework.Abilities
{
    /// <summary>
    /// Serializable payload for a stat buff/debuff carried by <see cref="StatModifierEffect"/> and applied
    /// through <see cref="IStatModifierReceiver"/>. New in the framework: the game maps
    /// <see cref="StatKey"/> to its own stat enum, keeping Abilities off Framework.Stats. A
    /// <see cref="Duration"/> of 0 (or less) denotes a permanent modifier.
    /// </summary>
    [Serializable]
    public struct AbilityStatModifier
    {
        /// <summary>Game-defined key identifying the stat to modify (e.g. "Health", "Damage").</summary>
        [field: SerializeField] public string StatKey { get; private set; }

        /// <summary>Flat amount added to the stat.</summary>
        [field: SerializeField] public float Additive { get; private set; }

        /// <summary>Percentage bonus applied to the stat (e.g. 10 for +10%).</summary>
        [field: SerializeField] public float Percentage { get; private set; }

        /// <summary>Seconds the modifier lasts; 0 or less means permanent.</summary>
        [field: SerializeField] public float Duration { get; private set; }

        public AbilityStatModifier(string statKey, float additive = 0f, float percentage = 0f, float duration = 0f)
        {
            StatKey = statKey;
            Additive = additive;
            Percentage = percentage;
            Duration = duration;
        }
    }
}
