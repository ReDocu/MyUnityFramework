using UnityEngine;

namespace Framework.Inventory
{
    /// <summary>
    /// Inventory item that can be equipped to an <see cref="EquipLocation"/>. Modernized from
    /// RPG-master's GameDev.tv <c>EquipableItem</c>: keeps <see cref="AllowedEquipLocation"/> and
    /// <see cref="CanEquip"/>, but replaces the Dialogue-system <c>Condition</c> check with a plain
    /// location match plus an overridable <see cref="CanEquip"/> hook (games can subclass to add
    /// requirements). Equipable items are non-stackable.
    /// </summary>
    [CreateAssetMenu(menuName = "Framework/Inventory/Equipable Item", fileName = "EquipableItem")]
    public class EquipableItem : InventoryItem
    {
        [field: Tooltip("Which body slot this item may occupy.")]
        [field: SerializeField] public EquipLocation AllowedEquipLocation { get; private set; } = EquipLocation.Weapon;

        /// <summary>
        /// Whether this item may be equipped to <paramref name="location"/> on
        /// <paramref name="equipment"/>. Base implementation only checks the location match;
        /// override to add stat/level/quest gating.
        /// </summary>
        public virtual bool CanEquip(EquipLocation location, Equipment equipment)
        {
            return location == AllowedEquipLocation;
        }
    }
}
