using TMPro;
using UnityEngine;

namespace Framework.UI
{
    /// <summary>
    /// A text tooltip panel that auto-sizes to its content and shows/hides itself. Ported from
    /// urts' <c>Tooltip</c> (already game-agnostic), with a <see cref="SetPosition"/> helper so a
    /// trigger can place it. Pair with <see cref="TooltipTrigger"/>.
    /// </summary>
    public sealed class Tooltip : MonoBehaviour
    {
        [field: SerializeField] public RectTransform RectTransform { get; private set; }
        [field: SerializeField, Range(0f, 2f)] public float HoverDelay { get; private set; } = 0.5f;
        [SerializeField] private TextMeshProUGUI _text;
        [SerializeField] private Vector2 _sizePadding = new(50f, 25f);

        private void Awake()
        {
            if (RectTransform == null) RectTransform = GetComponent<RectTransform>();
        }

        public void SetText(string value)
        {
            if (_text == null) return;
            _text.SetText(value);
            Vector2 preferred = _text.GetPreferredValues();
            if (RectTransform != null) RectTransform.sizeDelta = preferred + _sizePadding;
        }

        public void SetPosition(Vector2 screenPosition)
        {
            if (RectTransform != null) RectTransform.position = screenPosition;
        }

        public void Show() => gameObject.SetActive(true);
        public void Hide() => gameObject.SetActive(false);
    }
}
