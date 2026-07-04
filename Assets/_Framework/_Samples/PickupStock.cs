using UnityEngine;

namespace Framework.Samples
{
    /// <summary>
    /// Scene-authoring companion for <see cref="Framework.Inventory.Pickup"/>: the pickup's item
    /// and count are runtime-only (non-serialized, normally injected by
    /// <c>InventoryItem.SpawnPickup</c>), so a hand-placed pickup needs this to stock it on Awake.
    /// </summary>
    [RequireComponent(typeof(Framework.Inventory.Pickup))]
    public sealed class PickupStock : MonoBehaviour
    {
        [SerializeField] private Framework.Inventory.InventoryItem _item;
        [SerializeField, Min(1)] private int _number = 1;

        public Framework.Inventory.InventoryItem Item => _item;
        public int Number => _number;

        private void Awake()
        {
            if (_item != null) GetComponent<Framework.Inventory.Pickup>().Setup(_item, _number);
        }
    }
}
