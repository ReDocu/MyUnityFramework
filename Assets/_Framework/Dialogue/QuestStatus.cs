using System.Collections.Generic;
using Newtonsoft.Json.Linq;

namespace Framework.Dialogue
{
    /// <summary>
    /// Runtime progress for one quest: the <see cref="Quest"/> and which objective references are done.
    /// A plain C# class (not a MonoBehaviour/ScriptableObject). Ported from RPG-master's
    /// <c>QuestStatus</c>.
    /// <para>
    /// Modernized: the object/<c>QuestStatusRecord</c> serialization is replaced by a Newtonsoft
    /// <see cref="JToken"/> round-trip — <see cref="CaptureState"/> writes a <see cref="JObject"/> with
    /// <c>questName</c> and a <c>completedObjectives</c> <see cref="JArray"/>, and the
    /// <see cref="QuestStatus(JToken)"/> constructor rebinds the quest via <see cref="Quest.GetByName"/>.
    /// Null-guarded so a status whose quest could not be resolved never throws.
    /// </para>
    /// </summary>
    public class QuestStatus
    {
        private Quest _quest;
        private List<string> _completedObjectives = new();

        /// <summary>Create a fresh status tracking <paramref name="quest"/> with no objectives complete.</summary>
        public QuestStatus(Quest quest)
        {
            _quest = quest;
        }

        /// <summary>Rehydrate from a token produced by <see cref="CaptureState"/>.</summary>
        public QuestStatus(JToken state)
        {
            _quest = Quest.GetByName(state?["questName"]?.ToObject<string>());
            JToken completed = state?["completedObjectives"];
            _completedObjectives = completed?.ToObject<List<string>>() ?? new List<string>();
        }

        /// <summary>The quest this status tracks (may be null if it could not be resolved on restore).</summary>
        public Quest GetQuest() => _quest;

        /// <summary>True when every objective of the quest is complete (false when the quest is unresolved).</summary>
        public bool IsComplete()
        {
            if (_quest == null) return false;
            foreach (Quest.Objective objective in _quest.GetObjectives())
            {
                if (!_completedObjectives.Contains(objective.reference)) return false;
            }
            return true;
        }

        /// <summary>Number of completed objectives.</summary>
        public int GetCompletedCount() => _completedObjectives.Count;

        /// <summary>True when the given objective reference has been completed.</summary>
        public bool IsObjectiveComplete(string objective) => _completedObjectives.Contains(objective);

        /// <summary>Mark an objective complete (ignored when the quest lacks it or it is already done).</summary>
        public void CompleteObjective(string objective)
        {
            if (_quest != null && _quest.HasObjective(objective) && !_completedObjectives.Contains(objective))
            {
                _completedObjectives.Add(objective);
            }
        }

        /// <summary>Capture this status as a JSON token (<c>{ questName, completedObjectives[] }</c>).</summary>
        public JToken CaptureState()
        {
            return new JObject
            {
                ["questName"] = _quest != null ? _quest.name : "",
                ["completedObjectives"] = new JArray(_completedObjectives)
            };
        }
    }
}
