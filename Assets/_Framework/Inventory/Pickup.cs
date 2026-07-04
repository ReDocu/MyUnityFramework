using UnityEngine;

namespace Framework.Inventory
{
    /// <summary>
    /// World-space representation of an item and count that a character can collect. From
    /// RPG-master's GameDev.tv <c>Pickup</c>: <see cref="Setup"/>/<see cref="GetItem"/>/
    /// <see cref="GetNumber"/>/<see cref="PickupItem"/>/<see cref="CanBePickedUp"/> preserved, but
    /// the target <see cref="Inventory"/> resolves via a serialized reference or
    /// <c>FindAnyObjectByType</c> (Unity 6) instead of a <c>FindWithTag("Player")</c> lookup.
    /// Runtime-spawned pickups carry no <c>SaveableEntity</c> GUID, so they are persisted by their
    /// owning <see cref="ItemDropper"/>/<see cref="PickupSpawner"/>, never per-instance.
    /// </summary>
    public class Pickup : MonoBehaviour
    {
        [Tooltip("Optional explicit target inventory; falls back to the scene's first Inventory.")]
        [SerializeField] private Inventory _inventory;

        private InventoryItem _item;
        private int _number = 1;

        private Inventory TargetInventory =>
            _inventory != null ? _inventory : _inventory = FindAnyObjectByType<Inventory>();

        /// <summary>Set the item and count this pickup represents. Non-stackable items clamp to 1.</summary>
        public void Setup(InventoryItem item, int number)
        {
            _item = item;
            _number = item != null && !item.IsStackable ? 1 : number;
        }

        /// <summary>The item this pickup represents.</summary>
        public InventoryItem GetItem() => _item;

        /// <summary>How many items this pickup represents.</summary>
        public int GetNumber() => _number;

        /// <summary>Transfer the item into the target inventory and destroy this pickup on success.</summary>
        public void PickupItem()
        {
            Inventory inventory = TargetInventory;
            if (inventory != null && inventory.AddToFirstEmptySlot(_item, _number))
                Destroy(gameObject);
        }

        /// <summary>Can the target inventory currently accept this item?</summary>
        public bool CanBePickedUp()
        {
            Inventory inventory = TargetInventory;
            return inventory != null && inventory.HasSpaceFor(_item);
        }
    }
}
