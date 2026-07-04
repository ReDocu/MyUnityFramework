using UnityEngine;

namespace Framework.Dialogue
{
    /// <summary>
    /// Fire-and-forget component (typically wired from a <see cref="DialogueTrigger"/>'s
    /// <c>UnityEvent</c> or a trigger volume) that marks one objective of one quest complete on the
    /// player's <see cref="QuestList"/>. Ported from RPG-master's <c>QuestCompletion</c>.
    /// <para>
    /// Modernized: the player's quest log is resolved from an inspector reference (falling back to a
    /// scene lookup with Unity 6's <c>FindAnyObjectByType</c>) instead of the brittle
    /// <c>GameObject.FindGameObjectWithTag("Player")</c> tag lookup.
    /// </para>
    /// </summary>
    public class QuestCompletion : MonoBehaviour
    {
        [Tooltip("The quest whose objective is completed.")]
        [SerializeField] private Quest _quest;

        [Tooltip("The objective reference to mark complete.")]
        [SerializeField] private string _objective;

        [Tooltip("Player quest log to affect. Left empty, the first QuestList in the scene is used.")]
        [SerializeField] private QuestList _questList;

        /// <summary>Complete the configured objective on the resolved quest log.</summary>
        public void CompleteObjective()
        {
            QuestList list = ResolveQuestList();
            if (list != null) list.CompleteObjective(_quest, _objective);
        }

        private QuestList ResolveQuestList() =>
            _questList != null ? _questList : FindAnyObjectByType<QuestList>();
    }
}
