using System.Collections.Generic;
using UnityEngine;

namespace Framework.Inventory
{
    /// <summary>
    /// Abstract base ScriptableObject for anything that can enter an inventory. Modernized from
    /// RPG-master's GameDev.tv <c>InventoryItem</c>: keeps the persistent <see cref="ItemID"/> GUID
    /// (assigned in <c>ISerializationCallbackReceiver.OnBeforeSerialize</c>) and the
    /// <see cref="GetFromID"/> <c>Resources.LoadAll</c> lookup, but exposes designer data through
    /// <c>[field: SerializeField]</c> auto-properties, replaces the <c>stackable</c> bool with the
    /// <see cref="StackableInventoryItem"/> subclass (<see cref="IsStackable"/>), and resets its
    /// static lookup cache on play-mode start for domain-reload-disabled safety. Non-abstract
    /// concretes carry a <c>Framework/Inventory</c> <c>CreateAssetMenu</c>.
    /// </summary>
    public abstract class InventoryItem : ScriptableObject, ISerializationCallbackReceiver
    {
        [Tooltip("Auto-generated UUID for saving/loading. Clear this field to generate a new one.")]
        [SerializeField] private string _itemID;

        [field: Tooltip("Item name shown in the UI.")]
        [field: SerializeField] public string DisplayName { get; private set; }

        [field: Tooltip("Longer description shown in tooltips.")]
        [field: SerializeField, TextArea] public string Description { get; private set; }

        [field: Tooltip("The UI icon representing this item in a slot.")]
        [field: SerializeField] public Sprite Icon { get; private set; }

        [field: Tooltip("Base price for shop/economy systems.")]
        [field: SerializeField] public float Price { get; private set; }

        [field: Tooltip("Coarse category used for shop filtering and tooltips.")]
        [field: SerializeField] public ItemCategory Category { get; private set; } = ItemCategory.None;

        [Tooltip("The pickup prefab spawned when this item is dropped into the world.")]
        [SerializeField] private Pickup _pickup;

        // Populated on first GetFromID; reset per play session by ResetCache (SubsystemRegistration).
        private static Dictionary<string, InventoryItem> _itemLookupCache;

        /// <summary>The persistent UUID that identifies this item across save/load sessions.</summary>
        public string ItemID => _itemID;

        /// <summary>Whether multiple instances of this item share a single slot. <c>false</c> by default.</summary>
        public virtual bool IsStackable => false;

        /// <summary>
        /// Resolve an item asset from its <see cref="ItemID"/>. Scans every <see cref="InventoryItem"/>
        /// under a <c>Resources</c> folder on first call and caches the result. Returns <c>null</c> for a
        /// blank or unknown id.
        /// </summary>
        public static InventoryItem GetFromID(string itemID)
        {
            if (_itemLookupCache == null)
            {
                _itemLookupCache = new Dictionary<string, InventoryItem>();
                foreach (InventoryItem item in Resources.LoadAll<InventoryItem>(""))
                {
                    if (item.ItemID != null && _itemLookupCache.TryGetValue(item.ItemID, out InventoryItem existing))
                    {
                        Debug.LogError($"Duplicate InventoryItem id for objects: {existing} and {item}");
                        continue;
                    }
                    if (!string.IsNullOrEmpty(item.ItemID)) _itemLookupCache[item.ItemID] = item;
                }
            }

            if (itemID == null || !_itemLookupCache.TryGetValue(itemID, out InventoryItem result)) return null;
            return result;
        }

        // Domain-reload-disabled safety: the example never cleared its static cache, so it held stale
        // SO references across play sessions. Reset it on subsystem registration (conventions §4).
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetCache() => _itemLookupCache = null;

        /// <summary>Instantiate this item's pickup prefab at <paramref name="position"/> carrying <paramref name="number"/> items.</summary>
        public Pickup SpawnPickup(Vector3 position, int number)
        {
            Pickup pickup = Instantiate(_pickup);
            pickup.transform.position = position;
            pickup.Setup(this, number);
            return pickup;
        }

        void ISerializationCallbackReceiver.OnBeforeSerialize()
        {
            // Generate and store a new UUID the first time this asset is serialized.
            if (string.IsNullOrWhiteSpace(_itemID))
                _itemID = System.Guid.NewGuid().ToString();
        }

        void ISerializationCallbackReceiver.OnAfterDeserialize()
        {
            // Required by the interface; nothing to do.
        }
    }
}
