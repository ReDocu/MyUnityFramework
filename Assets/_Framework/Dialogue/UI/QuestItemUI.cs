using TMPro;
using UnityEngine;

namespace Framework.Dialogue.UI
{
    /// <summary>
    /// Presentation view for a single <see cref="QuestStatus"/> row: the quest title and a
    /// completed/total progress label. Ported from RPG-master's GameDev.tv <c>QuestItemUI</c>.
    /// <para>
    /// Modernized: moved out of the global namespace into <c>Framework.Dialogue.UI</c>, fields follow the
    /// <c>_camelCase</c> serialized convention, and the render is null-guarded against an unresolved quest
    /// (<see cref="QuestStatus.GetQuest"/> can be null after a save-restore that failed to rebind).
    /// </para>
    /// </summary>
    public class QuestItemUI : MonoBehaviour
    {
        [SerializeField] private TMP_Text _title;
        [SerializeField] private TMP_Text _progress;

        private QuestStatus _status;

        /// <summary>Bind this row to a quest status and refresh the title/progress labels.</summary>
        public void Setup(QuestStatus status)
        {
            _status = status;

            Quest quest = status?.GetQuest();
            if (quest == null) return;

            if (_title != null) _title.text = quest.GetTitle();
            if (_progress != null) _progress.text = $"{status.GetCompletedCount()}/{quest.GetObjectiveCount()}";
        }

        /// <summary>The status currently displayed by this row (used by an attached tooltip spawner).</summary>
        public QuestStatus GetQuestStatus() => _status;
    }
}
