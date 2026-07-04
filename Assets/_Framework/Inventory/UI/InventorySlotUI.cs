using Framework.UI.Dragging;
using UnityEngine;

namespace Framework.Inventory.UI
{
    /// <summary>
    /// One inventory cell: an <see cref="IItemHolder"/> and a
    /// <see cref="Framework.UI.Dragging.IDragContainer{T}"/> of
    /// <see cref="InventoryItem"/> bound to (<see cref="Inventory"/>, index). Modernized from
    /// RPG-master's GameDev.tv <c>InventorySlotUI</c> — the same delegation to inventory + slot
    /// index, but implementing the FRAMEWORK drag interfaces so no parallel drag system exists.
    /// </summary>
    public class InventorySlotUI : MonoBehaviour, IItemHolder, IDragContainer<InventoryItem>
    {
        [Tooltip("Icon renderer for this slot.")]
        [SerializeField] private InventoryItemIcon _icon;

        private int _index;
        private Inventory _inventory;

        /// <summary>Bind this slot view to an inventory and slot index, then draw its contents.</summary>
        public void Setup(Inventory inventory, int index)
        {
            _inventory = inventory;
            _index = index;
            if (_icon != null)
                _icon.SetItem(inventory.GetItemInSlot(index), inventory.GetNumberInSlot(index));
        }

        /// <summary>Unlimited if the inventory has room for the item, otherwise zero.</summary>
        public int MaxAcceptable(InventoryItem item) =>
            _inventory.HasSpaceFor(item) ? int.MaxValue : 0;

        /// <summary>Add items to this slot's inventory index.</summary>
        public void AddItems(InventoryItem item, int number) =>
            _inventory.AddItemToSlot(_index, item, number);

        /// <summary>The item in this slot.</summary>
        public InventoryItem GetItem() => _inventory.GetItemInSlot(_index);

        /// <summary>The number of items in this slot.</summary>
        public int GetNumber() => _inventory.GetNumberInSlot(_index);

        /// <summary>Remove a number of items from this slot.</summary>
        public void RemoveItems(int number) => _inventory.RemoveFromSlot(_index, number);
    }
}
