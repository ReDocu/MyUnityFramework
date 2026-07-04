using System.Text;
using Framework.UI;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Framework.Dialogue.UI
{
    /// <summary>
    /// Hover component for a <see cref="QuestItemUI"/> row that shows an objective/reward summary in the
    /// shared <see cref="Framework.UI.Tooltip"/> panel while the pointer is over the row. Generalized from
    /// RPG-master's GameDev.tv <c>QuestTooltipSpawner</c> (which subclassed a GameDev.tv
    /// <c>TooltipSpawner</c> base and spawned a bespoke prefab).
    /// <para>
    /// Modernized: reuses the framework's own <see cref="Framework.UI.Tooltip"/> instead of a GameDev.tv
    /// tooltip base, builds the content fresh on pointer-enter (so it always reflects current progress),
    /// and reuses <see cref="QuestTooltipUI.BuildRewardText"/> for the reward line. Games that prefer a
    /// richly laid-out prefab can use <see cref="QuestTooltipUI"/> directly instead.
    /// </para>
    /// </summary>
    [RequireComponent(typeof(QuestItemUI))]
    public class QuestTooltipSpawner : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        [Tooltip("Shared Framework.UI tooltip panel driven on hover.")]
        [SerializeField] private Tooltip _tooltip;

        private QuestItemUI _questItem;

        private void Awake() => _questItem = GetComponent<QuestItemUI>();

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (_tooltip == null || _questItem == null) return;

            QuestStatus status = _questItem.GetQuestStatus();
            if (status == null || status.GetQuest() == null) return;

            _tooltip.SetText(BuildContent(status));
            _tooltip.SetPosition(transform.position);
            _tooltip.Show();
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            if (_tooltip != null) _tooltip.Hide();
        }

        private static string BuildContent(QuestStatus status)
        {
            Quest quest = status.GetQuest();
            var builder = new StringBuilder();
            builder.AppendLine(quest.GetTitle());

            foreach (Quest.Objective objective in quest.GetObjectives())
            {
                string mark = status.IsObjectiveComplete(objective.reference) ? "[x]" : "[ ]";
                builder.AppendLine($"{mark} {objective.description}");
            }

            builder.Append(QuestTooltipUI.BuildRewardText(quest));
            return builder.ToString();
        }
    }
}
