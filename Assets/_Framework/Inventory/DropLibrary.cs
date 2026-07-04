using System.Collections.Generic;
using UnityEngine;

namespace Framework.Inventory
{
    /// <summary>
    /// Level-parameterized weighted random drop table. Modernized from RPG-master's
    /// <c>DropLibrary</c>: keeps the per-config relative-chance and min/max-by-level logic and the
    /// <see cref="Dropped"/> result struct, but takes an explicit <c>level</c> argument so the
    /// module stays free of <c>Framework.Stats</c> (the <c>BaseStats.GetLevel</c> coupling belongs
    /// to a game-side random dropper). Rolls draw from an injectable <see cref="System.Random"/>
    /// — pass a seeded instance for deterministic results (the framework RNG contract).
    /// </summary>
    [CreateAssetMenu(menuName = "Framework/Inventory/Drop Library", fileName = "DropLibrary")]
    public class DropLibrary : ScriptableObject
    {
        [SerializeField] private DropConfig[] _potentialDrops;
        [SerializeField] private float[] _dropChancePercentage;
        [SerializeField] private int[] _minDrops;
        [SerializeField] private int[] _maxDrops;

        [System.Serializable]
        private class DropConfig
        {
            public InventoryItem Item;
            public float[] RelativeChance;
            public int[] MinNumber;
            public int[] MaxNumber;

            public int GetRandomNumber(int level, System.Random random)
            {
                if (Item == null || !Item.IsStackable) return 1;
                int min = GetByLevel(MinNumber, level);
                int max = GetByLevel(MaxNumber, level);
                return random.Next(min, max + 1);
            }
        }

        /// <summary>A single rolled drop: an item and how many of it.</summary>
        public struct Dropped
        {
            public InventoryItem Item;
            public int Number;
        }

        [System.NonSerialized] private System.Random _defaultRandom;

        /// <summary>Roll the table for the given level with an internal non-seeded RNG.</summary>
        public IEnumerable<Dropped> GetRandomDrops(int level) =>
            GetRandomDrops(level, _defaultRandom ??= new System.Random());

        /// <summary>Roll the table for the given level, yielding zero or more drops. Same seed = same drops.</summary>
        public IEnumerable<Dropped> GetRandomDrops(int level, System.Random random)
        {
            if (_potentialDrops == null || random == null || !ShouldRandomDrop(level, random)) yield break;

            int count = GetRandomNumberOfDrops(level, random);
            for (int i = 0; i < count; i++)
            {
                DropConfig config = SelectRandomItem(level, random);
                if (config == null) continue;
                yield return new Dropped { Item = config.Item, Number = config.GetRandomNumber(level, random) };
            }
        }

        private bool ShouldRandomDrop(int level, System.Random random) =>
            random.Next(0, 100) < GetByLevel(_dropChancePercentage, level);

        private int GetRandomNumberOfDrops(int level, System.Random random)
        {
            int min = GetByLevel(_minDrops, level);
            int max = GetByLevel(_maxDrops, level);
            return random.Next(min, max);
        }

        private DropConfig SelectRandomItem(int level, System.Random random)
        {
            float totalChance = GetTotalChance(level);
            float randomRoll = (float)(random.NextDouble() * totalChance);
            float chanceTotal = 0f;
            foreach (DropConfig drop in _potentialDrops)
            {
                chanceTotal += GetByLevel(drop.RelativeChance, level);
                if (chanceTotal > randomRoll) return drop;
            }
            return null;
        }

        private float GetTotalChance(int level)
        {
            float total = 0f;
            foreach (DropConfig drop in _potentialDrops)
                total += GetByLevel(drop.RelativeChance, level);
            return total;
        }

        private static T GetByLevel<T>(T[] values, int level)
        {
            if (values == null || values.Length == 0) return default;
            if (level <= 0) return default;
            if (level > values.Length) return values[values.Length - 1];
            return values[level - 1];
        }
    }
}
