using Framework.UI.Dragging;
using UnityEngine;

namespace Framework.Inventory.UI
{
    /// <summary>
    /// One equipment cell bound to (<see cref="Equipment"/>, <see cref="EquipLocation"/>)
    /// implementing <see cref="Framework.UI.Dragging.IDragContainer{T}"/> of
    /// <see cref="InventoryItem"/>. From RPG-master's GameDev.tv <c>EquipmentSlotUI</c>:
    /// <see cref="MaxAcceptable"/> returns 1 only for a compatible <see cref="EquipableItem"/> when
    /// the slot is empty, else 0; <see cref="RemoveItems"/> un-equips. Redraws when
    /// <see cref="Equipment"/> changes (driven by a presenter / <c>IObservableModel</c> rather than
    /// the example's manual event wiring).
    /// </summary>
    public class EquipmentSlotUI : MonoBehaviour, IItemHolder, IDragContainer<InventoryItem>
    {
        [Tooltip("Icon renderer for this slot.")]
        [SerializeField] private InventoryItemIcon _icon;

        [Tooltip("Which body slot this UI cell represents.")]
        [SerializeField] private EquipLocation _equipLocation = EquipLocation.Weapon;

        [Tooltip("Optional explicit equipment; a presenter may bind it via Setup instead.")]
        [SerializeField] private Equipment _equipment;

        /// <summary>Bind this cell to an equipment component and redraw.</summary>
        public void Setup(Equipment equipment)
        {
            _equipment = equipment;
            Redraw();
        }

        /// <summary>1 if the item is a compatible <see cref="EquipableItem"/> and the slot is empty, else 0.</summary>
        public int MaxAcceptable(InventoryItem item)
        {
            if (item is not EquipableItem equipable) return 0;
            if (!equipable.CanEquip(_equipLocation, _equipment)) return 0;
            if (GetItem() != null) return 0;
            return 1;
        }

        /// <summary>Equip the item to this cell's location.</summary>
        public void AddItems(InventoryItem item, int number)
        {
            _equipment.AddItem(_equipLocation, (EquipableItem)item);
            Redraw();
        }

        /// <summary>The item currently equipped in this cell's location.</summary>
        public InventoryItem GetItem() => _equipment.GetItemInSlot(_equipLocation);

        /// <summary>1 if the slot is occupied, else 0.</summary>
        public int GetNumber() => GetItem() != null ? 1 : 0;

        /// <summary>Un-equip whatever is in this cell.</summary>
        public void RemoveItems(int number)
        {
            _equipment.RemoveItem(_equipLocation);
            Redraw();
        }

        private void Redraw()
        {
            if (_icon != null) _icon.SetItem(GetItem());
        }
    }
}
