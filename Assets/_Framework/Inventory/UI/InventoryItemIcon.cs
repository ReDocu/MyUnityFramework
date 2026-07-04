using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Framework.Inventory.UI
{
    /// <summary>
    /// Renders an item's sprite and, for stacks, a count label into a slot. From RPG-master's
    /// GameDev.tv <c>InventoryItemIcon</c>: <c>[RequireComponent(Image)]</c>, with
    /// <see cref="SetItem(InventoryItem)"/> / <see cref="SetItem(InventoryItem, int)"/> hiding the
    /// count container when the number is 1 or fewer.
    /// </summary>
    [RequireComponent(typeof(Image))]
    public class InventoryItemIcon : MonoBehaviour
    {
        [Tooltip("Container toggled on only when the stack count is greater than one.")]
        [SerializeField] private GameObject _textContainer;

        [Tooltip("Label showing the stack count.")]
        [SerializeField] private TextMeshProUGUI _itemNumber;

        /// <summary>Show an item with no stack count.</summary>
        public void SetItem(InventoryItem item) => SetItem(item, 0);

        /// <summary>Show an item and its stack count (the count label hides when number &lt;= 1).</summary>
        public void SetItem(InventoryItem item, int number)
        {
            var iconImage = GetComponent<Image>();
            if (item == null)
            {
                iconImage.enabled = false;
            }
            else
            {
                iconImage.enabled = true;
                iconImage.sprite = item.Icon;
            }

            if (_itemNumber != null && _textContainer != null)
            {
                if (number <= 1)
                {
                    _textContainer.SetActive(false);
                }
                else
                {
                    _textContainer.SetActive(true);
                    _itemNumber.text = number.ToString();
                }
            }
        }
    }
}
