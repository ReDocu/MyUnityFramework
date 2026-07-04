using System;
using System.Collections.Generic;
using Framework.Conditions;
using Framework.Persistence;
using Newtonsoft.Json.Linq;
using UnityEngine;

namespace Framework.Dialogue
{
    /// <summary>
    /// The player's quest log: adds quests, completes objectives, persists via <see cref="ISaveable"/>,
    /// and answers quest predicates via <see cref="IPredicateEvaluator"/>. Each frame it auto-completes
    /// any objective whose <see cref="Condition"/> now passes. Ported from RPG-master's <c>QuestList</c>.
    /// <para>
    /// Modernized: a Newtonsoft <see cref="JToken"/> save (a <see cref="JArray"/> of per-status tokens)
    /// replaces the object-list <c>CaptureState</c> — this is why the assembly references
    /// <c>Newtonsoft.Json.dll</c> directly. Reward granting is decoupled from the RPG inventory: instead
    /// of <c>GetComponent&lt;Inventory&gt;()</c>, completion raises <see cref="OnQuestCompleted"/> for a
    /// game-side reward bridge. <see cref="OnUpdated"/> is raised null-safe, and
    /// <see cref="Evaluate"/>'s <c>CompletedQuest</c> now guards a missing quest status (the original
    /// dereferenced a null status → <see cref="NullReferenceException"/>).
    /// </para>
    /// </summary>
    public class QuestList : MonoBehaviour, ISaveable, IPredicateEvaluator
    {
        // Lazily created — reference-type field initializers are unreliable for components added in the
        // editor (the managed constructor may not run).
        private List<QuestStatus> _statuses;
        private List<QuestStatus> Statuses => _statuses ??= new List<QuestStatus>();

        /// <summary>Raised whenever the quest log changes (quest added, objective completed, restored).</summary>
        public event Action OnUpdated;

        /// <summary>
        /// Reward seam: raised with the <see cref="Quest"/> when its last objective is completed. Replaces
        /// the RPG <c>GetComponent&lt;Inventory&gt;()</c>/<c>ItemDropper</c> coupling — a game-side handler
        /// reads <see cref="Quest.GetRewards"/> and grants them.
        /// </summary>
        public event Action<Quest> OnQuestCompleted;

        private void Update() => CompleteObjectivesByPredicates();

        /// <summary>Add a quest to the log (idempotent — an already-tracked quest is ignored).</summary>
        public void AddQuest(Quest quest)
        {
            if (quest == null || HasQuest(quest)) return;
            Statuses.Add(new QuestStatus(quest));
            OnUpdated?.Invoke();
        }

        /// <summary>True when the log already tracks <paramref name="quest"/>.</summary>
        public bool HasQuest(Quest quest) => GetQuestStatus(quest) != null;

        /// <summary>All quest statuses in the log.</summary>
        public IEnumerable<QuestStatus> GetStatuses() => Statuses;

        /// <summary>
        /// Mark an objective of a tracked quest complete. When that completes the quest, raises
        /// <see cref="OnQuestCompleted"/>. No-op when the quest is not tracked.
        /// </summary>
        public void CompleteObjective(Quest quest, string objective)
        {
            QuestStatus status = GetQuestStatus(quest);
            if (status == null) return;

            status.CompleteObjective(objective);
            if (status.IsComplete()) OnQuestCompleted?.Invoke(quest);
            OnUpdated?.Invoke();
        }

        private QuestStatus GetQuestStatus(Quest quest)
        {
            if (quest == null) return null;
            foreach (QuestStatus status in Statuses)
            {
                if (status.GetQuest() == quest) return status;
            }
            return null;
        }

        private void CompleteObjectivesByPredicates()
        {
            IPredicateEvaluator[] evaluators = GetComponents<IPredicateEvaluator>();
            foreach (QuestStatus status in Statuses)
            {
                Quest quest = status.GetQuest();
                if (quest == null || status.IsComplete()) continue;

                foreach (Quest.Objective objective in quest.GetObjectives())
                {
                    if (!objective.usesCondition || objective.completionCondition == null) continue;
                    if (status.IsObjectiveComplete(objective.reference)) continue;
                    if (objective.completionCondition.Check(evaluators))
                    {
                        CompleteObjective(quest, objective.reference);
                    }
                }
            }
        }

        public JToken CaptureState()
        {
            var state = new JArray();
            foreach (QuestStatus status in Statuses)
            {
                state.Add(status.CaptureState());
            }
            return state;
        }

        public void RestoreState(JToken state)
        {
            if (!(state is JArray array)) return;

            Statuses.Clear();
            foreach (JToken token in array)
            {
                Statuses.Add(new QuestStatus(token));
            }
            OnUpdated?.Invoke();
        }

        public bool? Evaluate(string predicate, string[] parameters)
        {
            switch (predicate)
            {
                case "HasQuest":
                    return HasQuest(Quest.GetByName(parameters[0]));

                case "CompletedQuest":
                    QuestStatus status = GetQuestStatus(Quest.GetByName(parameters[0]));
                    return status != null && status.IsComplete();
            }
            return null;
        }
    }
}
