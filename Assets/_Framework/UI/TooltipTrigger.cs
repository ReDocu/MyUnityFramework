using UnityEngine;
using UnityEngine.EventSystems;

namespace Framework.UI
{
    /// <summary>
    /// Shows a shared <see cref="Tooltip"/> after a hover delay when the pointer enters this
    /// element, and hides it on exit. Extracted as a standalone, reusable component from the
    /// hover logic that urts embedded inside its command button.
    /// </summary>
    [RequireComponent(typeof(RectTransform))]
    public sealed class TooltipTrigger : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        [SerializeField] private Tooltip _tooltip;
        [SerializeField, TextArea] private string _content;

        private RectTransform _rectTransform;

        public void SetContent(string value) => _content = value;

        private void Awake() => _rectTransform = GetComponent<RectTransform>();

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (_tooltip == null) return;
            _tooltip.SetText(_content);
            Invoke(nameof(ShowTooltip), _tooltip.HoverDelay);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            if (_tooltip != null) _tooltip.Hide();
            CancelInvoke();
        }

        private void ShowTooltip()
        {
            _tooltip.Show();
            _tooltip.SetPosition(new Vector2(
                _rectTransform.position.x + _rectTransform.rect.width / 2f,
                _rectTransform.position.y + _rectTransform.rect.height / 2f));
        }
    }
}
