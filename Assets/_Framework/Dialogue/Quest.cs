using System;
using System.Collections.Generic;
using Framework.Conditions;
using UnityEngine;

namespace Framework.Dialogue
{
    /// <summary>
    /// An authored quest definition: an ordered list of <see cref="Objective"/>s (each optionally
    /// auto-completed by a <see cref="Condition"/>) plus a list of <see cref="Reward"/>s. Ported from
    /// RPG-master's <c>Quest</c>.
    /// <para>
    /// Modernized: menu path <c>Framework/Dialogue/Quest</c>, <c>sealed</c>, and the reward payload is
    /// decoupled from the RPG <c>InventoryItem</c> type — <see cref="Reward.item"/> is a plain
    /// <see cref="ScriptableObject"/> reference so the module needs no inventory dependency; a game-side
    /// listener on <see cref="QuestList.OnQuestCompleted"/> interprets and grants it.
    /// </para>
    /// </summary>
    [CreateAssetMenu(fileName = "Quest", menuName = "Framework/Dialogue/Quest")]
    public sealed class Quest : ScriptableObject
    {
        [SerializeField] private List<Objective> _objectives = new();
        [SerializeField] private List<Reward> _rewards = new();

        /// <summary>A single reward granted on quest completion. The item payload is inventory-agnostic.</summary>
        [Serializable]
        public class Reward
        {
            [Min(1)] public int number = 1;

            [Tooltip("Inventory-agnostic reward payload; a game-side handler interprets the concrete type.")]
            public ScriptableObject item;
        }

        /// <summary>A single quest objective, optionally auto-completed by a condition.</summary>
        [Serializable]
        public class Objective
        {
            public string reference;
            public string description;
            public bool usesCondition;
            public Condition completionCondition;
        }

        /// <summary>The quest title (its asset name).</summary>
        public string GetTitle() => name;

        /// <summary>Number of objectives in this quest.</summary>
        public int GetObjectiveCount() => _objectives.Count;

        /// <summary>All objectives in author order.</summary>
        public IEnumerable<Objective> GetObjectives() => _objectives;

        /// <summary>All rewards granted on completion.</summary>
        public IEnumerable<Reward> GetRewards() => _rewards;

        /// <summary>True when an objective with the given reference exists on this quest.</summary>
        public bool HasObjective(string objectiveRef)
        {
            foreach (Objective objective in _objectives)
            {
                if (objective.reference == objectiveRef) return true;
            }
            return false;
        }

        /// <summary>
        /// Resolve a quest by asset name by scanning every <see cref="Quest"/> under a <c>Resources</c>
        /// folder. Used by save-restore to rebind a <see cref="QuestStatus"/> to its quest. O(n) over all
        /// quests and requires the asset to live under a <c>Resources</c> folder.
        /// </summary>
        public static Quest GetByName(string questName)
        {
            if (string.IsNullOrEmpty(questName)) return null;
            foreach (Quest quest in Resources.LoadAll<Quest>(""))
            {
                if (quest.name == questName) return quest;
            }
            return null;
        }
    }
}
