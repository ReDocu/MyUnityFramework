using UnityEngine;

namespace Framework.Dialogue
{
    /// <summary>
    /// Grants a quest to the player's <see cref="QuestList"/> when invoked (e.g. from a
    /// <see cref="DialogueTrigger"/> <c>UnityEvent</c>). Ported from RPG-master's <c>QuestGiver</c>.
    /// <para>
    /// Modernized like <see cref="QuestCompletion"/>: the player's quest log is resolved from an
    /// inspector reference (falling back to Unity 6's <c>FindAnyObjectByType</c>) rather than the
    /// hard-coded <c>"Player"</c> tag lookup.
    /// </para>
    /// </summary>
    public class QuestGiver : MonoBehaviour
    {
        [Tooltip("The quest to grant.")]
        [SerializeField] private Quest _quest;

        [Tooltip("Player quest log to affect. Left empty, the first QuestList in the scene is used.")]
        [SerializeField] private QuestList _questList;

        /// <summary>Add the configured quest to the resolved quest log.</summary>
        public void GiveQuest()
        {
            QuestList list = ResolveQuestList();
            if (list != null) list.AddQuest(_quest);
        }

        private QuestList ResolveQuestList() =>
            _questList != null ? _questList : FindAnyObjectByType<QuestList>();
    }
}
