using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = System.Random;

namespace Framework.ProcGen.Dungeon
{
    /// <summary>
    /// Per-rule spawn budget: negative <see cref="MaxAvailability"/> means unlimited; a
    /// positive count is consumed per application and the rule retires at zero. Lifted from
    /// unity-procedural-level-generation's <c>RuleAvailability</c>.
    /// </summary>
    [Serializable]
    public class RuleAvailability
    {
        [SerializeField] private BaseDecoratorRule rule;
        [SerializeField] private int maxAvailability = -1;

        public RuleAvailability()
        {
        }

        public RuleAvailability(BaseDecoratorRule rule, int maxAvailability = -1)
        {
            this.rule = rule;
            this.maxAvailability = maxAvailability;
        }

        public RuleAvailability(RuleAvailability other)
        {
            rule = other.rule;
            maxAvailability = other.maxAvailability;
        }

        public BaseDecoratorRule Rule => rule;

        public int MaxAvailability
        {
            get => maxAvailability;
            internal set => maxAvailability = value;
        }
    }

    /// <summary>
    /// Runs decorator rules over every room: rooms filter the rule set by
    /// <see cref="RoomType"/>, then rules are drawn at random until the room's decoration
    /// budget (area × 4), the try limit, or the rule availabilities run out. Extracted from
    /// unity-procedural-level-generation's <c>RoomDecorator</c> MonoBehaviour as a pure
    /// class: RNG and prop instantiation are injected, and the decorated state lives in the
    /// <see cref="TileGrid"/> instead of a texture asset.
    /// </summary>
    public sealed class RoomDecorator
    {
        public const int MaxTriesPerRoom = 50;

        public void Decorate(Level level, TileGrid tiles, IEnumerable<RuleAvailability> rules,
            Random random, IDecorationSpawner spawner)
        {
            if (level == null) throw new ArgumentNullException(nameof(level));
            if (tiles == null) throw new ArgumentNullException(nameof(tiles));
            if (random == null) throw new ArgumentNullException(nameof(random));

            List<RuleAvailability> ruleList = rules?.Where(r => r?.Rule != null).ToList()
                                              ?? new List<RuleAvailability>();
            foreach (Room room in level.Rooms)
            {
                DecorateRoom(room, tiles, ruleList, random, spawner);
            }
        }

        private static void DecorateRoom(Room room, TileGrid tiles, List<RuleAvailability> rules,
            Random random, IDecorationSpawner spawner)
        {
            List<RuleAvailability> availableRules = rules
                .Where(ra => ra.Rule.RoomTypes.HasFlag(room.Type))
                .Select(ra => new RuleAvailability(ra))
                .ToList();

            int currentTries = 0;
            int decorations = 0;
            int maxDecorations = room.Area.width * room.Area.height * 4;

            while (decorations < maxDecorations && currentTries < MaxTriesPerRoom && availableRules.Count > 0)
            {
                RuleAvailability selected = availableRules[random.Next(0, availableRules.Count)];
                if (selected.Rule.CanBeApplied(tiles, room))
                {
                    selected.Rule.Apply(tiles, room, random, spawner);
                    decorations++;
                    if (selected.MaxAvailability > 0) selected.MaxAvailability--;
                    if (selected.MaxAvailability == 0) availableRules.Remove(selected);
                }
                currentTries++;
            }
        }
    }
}
