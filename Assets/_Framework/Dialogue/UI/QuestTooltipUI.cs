using TMPro;
using UnityEngine;

namespace Framework.Dialogue.UI
{
    /// <summary>
    /// Structured tooltip view for a <see cref="QuestStatus"/>: the quest title, one instantiated row per
    /// objective (complete vs. incomplete prefab) and a formatted reward line. Ported from RPG-master's
    /// GameDev.tv <c>QuestTooltipUI</c>.
    /// <para>
    /// Modernized: namespaced under <c>Framework.Dialogue.UI</c>, null-guarded against an unresolved quest,
    /// and the reward line no longer calls the RPG inventory's <c>GetDisplayName()</c> — the framework's
    /// <see cref="Quest.Reward"/> payload is a plain <see cref="ScriptableObject"/>, so its asset
    /// <c>name</c> is shown and a game-side reward bridge supplies richer text if needed.
    /// </para>
    /// </summary>
    public class QuestTooltipUI : MonoBehaviour
    {
        [SerializeField] private TMP_Text _title;

        [Tooltip("Parent that per-objective rows are instantiated under.")]
        [SerializeField] private Transform _objectiveContainer;

        [Tooltip("Row prefab used for a completed objective.")]
        [SerializeField] private GameObject _objectiveCompletePrefab;

        [Tooltip("Row prefab used for an incomplete objective.")]
        [SerializeField] private GameObject _objectiveIncompletePrefab;

        [SerializeField] private TMP_Text _rewardText;

        /// <summary>Populate the tooltip from a quest status (title, objective rows, reward line).</summary>
        public void Setup(QuestStatus status)
        {
            Quest quest = status?.GetQuest();
            if (quest == null) return;

            if (_title != null) _title.text = quest.GetTitle();

            if (_objectiveContainer != null)
            {
                foreach (Transform child in _objectiveContainer)
                {
                    Destroy(child.gameObject);
                }

                foreach (Quest.Objective objective in quest.GetObjectives())
                {
                    GameObject prefab = status.IsObjectiveComplete(objective.reference)
                        ? _objectiveCompletePrefab
                        : _objectiveIncompletePrefab;
                    if (prefab == null) continue;

                    GameObject objectiveInstance = Instantiate(prefab, _objectiveContainer);
                    TMP_Text objectiveText = objectiveInstance.GetComponentInChildren<TMP_Text>();
                    if (objectiveText != null) objectiveText.text = objective.description;
                }
            }

            if (_rewardText != null) _rewardText.text = BuildRewardText(quest);
        }

        /// <summary>Format the quest's rewards as a single "N Item, Item." line ("No reward." when empty).</summary>
        public static string BuildRewardText(Quest quest)
        {
            string result = "";
            foreach (Quest.Reward reward in quest.GetRewards())
            {
                if (result != "") result += ", ";
                if (reward.number > 1) result += reward.number + " ";
                result += reward.item != null ? reward.item.name : "reward";
            }
            if (result == "") result = "No reward";
            return result + ".";
        }
    }
}
