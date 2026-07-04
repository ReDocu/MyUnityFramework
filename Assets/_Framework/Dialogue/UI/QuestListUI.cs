using UnityEngine;

namespace Framework.Dialogue.UI
{
    /// <summary>
    /// Presentation view that redraws a list of <see cref="QuestItemUI"/> entries whenever
    /// <see cref="QuestList.OnUpdated"/> fires. Ported from RPG-master's GameDev.tv <c>QuestListUI</c>.
    /// <para>
    /// Modernized: moved out of the global namespace into <c>Framework.Dialogue.UI</c>; resolves the
    /// <see cref="QuestList"/> via a serialized reference or <see cref="Object.FindAnyObjectByType{T}()"/>
    /// instead of a hard-coded "Player" tag; and subscribes/unsubscribes across
    /// <see cref="OnEnable"/>/<see cref="OnDisable"/> for a correct lifecycle.
    /// </para>
    /// </summary>
    public class QuestListUI : MonoBehaviour
    {
        [Tooltip("Row prefab instantiated per quest status.")]
        [SerializeField] private QuestItemUI _questPrefab;

        [Tooltip("The quest log to present; resolved via FindAnyObjectByType when left empty.")]
        [SerializeField] private QuestList _questList;

        [Tooltip("Parent the rows are instantiated under; defaults to this transform when empty.")]
        [SerializeField] private Transform _contentRoot;

        private void Awake()
        {
            if (_questList == null) _questList = FindAnyObjectByType<QuestList>();
        }

        private void OnEnable()
        {
            if (_questList != null) _questList.OnUpdated += Redraw;
            Redraw();
        }

        private void OnDisable()
        {
            if (_questList != null) _questList.OnUpdated -= Redraw;
        }

        private void Redraw()
        {
            if (_questList == null || _questPrefab == null) return;

            Transform container = _contentRoot != null ? _contentRoot : transform;

            foreach (Transform child in container)
            {
                Destroy(child.gameObject);
            }

            foreach (QuestStatus status in _questList.GetStatuses())
            {
                QuestItemUI uiInstance = Instantiate(_questPrefab, container);
                uiInstance.Setup(status);
            }
        }
    }
}
