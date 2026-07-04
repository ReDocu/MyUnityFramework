using System;
using System.Collections.Generic;
using Framework.Conditions;
using Framework.Persistence;
using Framework.UI;
using Newtonsoft.Json.Linq;
using UnityEngine;

namespace Framework.Inventory
{
    /// <summary>
    /// Fixed-size slotted item store for a character. Modernized from RPG-master's GameDev.tv
    /// <c>Inventory</c>: an instance <see cref="OnInventoryUpdated"/> event (On-prefixed
    /// <c>Action</c>, null-safe invoke), <see cref="Framework.Persistence.ISaveable"/> JToken save
    /// (a <c>JArray</c> of <c>{item, count, slot}</c>, replacing the <c>InventorySlotRecord[]</c>
    /// object save), <see cref="Framework.UI.IObservableModel"/> so presenters auto-refresh, and
    /// <see cref="Framework.Conditions.IPredicateEvaluator"/> exposing a <c>"HasItem"</c> predicate
    /// so inventory state can drive Dialogue/Quest conditions. Slots are allocated lazily so
    /// <see cref="RestoreState"/> and edit-mode tests can run before <c>Awake</c>.
    /// </summary>
    public class Inventory : MonoBehaviour, ISaveable, IObservableModel, IPredicateEvaluator
    {
        [Tooltip("Number of slots available in this inventory.")]
        [SerializeField, Min(1)] private int _inventorySize = 16;

        // Allocated lazily via the Slots accessor so restore/edit-mode work before Awake.
        private InventorySlot[] _slots;

        /// <summary>Raised after items are added to or removed from any slot.</summary>
        public event Action OnInventoryUpdated;

        event Action IObservableModel.Changed
        {
            add => OnInventoryUpdated += value;
            remove => OnInventoryUpdated -= value;
        }

        private InventorySlot[] Slots
        {
            get
            {
                EnsureInitialized();
                return _slots;
            }
        }

        private void Awake() => EnsureInitialized();

        private void EnsureInitialized()
        {
            if (_slots == null || _slots.Length != _inventorySize)
                _slots = new InventorySlot[_inventorySize];
        }

        /// <summary>Could this item fit anywhere in the inventory (existing stack or empty slot)?</summary>
        public bool HasSpaceFor(InventoryItem item) => FindSlot(item) >= 0;

        /// <summary>Could every item in the sequence fit, accounting for stacking?</summary>
        public bool HasSpaceFor(IEnumerable<InventoryItem> items)
        {
            int freeSlots = FreeSlots();
            var stackedItems = new List<InventoryItem>();
            foreach (InventoryItem item in items)
            {
                if (item != null && item.IsStackable)
                {
                    if (HasItem(item)) continue;
                    if (stackedItems.Contains(item)) continue;
                    stackedItems.Add(item);
                }
                if (freeSlots <= 0) return false;
                freeSlots--;
            }
            return true;
        }

        /// <summary>How many slots are currently empty.</summary>
        public int FreeSlots()
        {
            int count = 0;
            InventorySlot[] slots = Slots;
            foreach (InventorySlot slot in slots)
                if (slot.Number == 0) count++;
            return count;
        }

        /// <summary>Total number of slots in the inventory.</summary>
        public int GetSize() => Slots.Length;

        /// <summary>
        /// Attempt to add items to the first available slot. Any <see cref="IItemStore"/> components
        /// on this GameObject are offered the items first and may consume some before the remainder
        /// lands in a slot.
        /// </summary>
        /// <returns><c>true</c> if all items were placed (or fully consumed by a store).</returns>
        public bool AddToFirstEmptySlot(InventoryItem item, int number)
        {
            foreach (IItemStore store in GetComponents<IItemStore>())
                number -= store.AddItems(item, number);
            if (number <= 0) return true;

            int i = FindSlot(item);
            if (i < 0) return false;

            InventorySlot[] slots = Slots;
            slots[i].Item = item;
            slots[i].Number += number;
            OnInventoryUpdated?.Invoke();
            return true;
        }

        /// <summary>Is there an instance of the item anywhere in the inventory?</summary>
        public bool HasItem(InventoryItem item)
        {
            if (item == null) return false;
            InventorySlot[] slots = Slots;
            for (int i = 0; i < slots.Length; i++)
                if (ReferenceEquals(slots[i].Item, item)) return true;
            return false;
        }

        /// <summary>The item type in the given slot, or <c>null</c> if empty.</summary>
        public InventoryItem GetItemInSlot(int slot) => Slots[slot].Item;

        /// <summary>The number of items in the given slot.</summary>
        public int GetNumberInSlot(int slot) => Slots[slot].Number;

        /// <summary>Remove up to <paramref name="number"/> items from a slot; clears it if emptied.</summary>
        public void RemoveFromSlot(int slot, int number)
        {
            InventorySlot[] slots = Slots;
            slots[slot].Number -= number;
            if (slots[slot].Number <= 0)
            {
                slots[slot].Number = 0;
                slots[slot].Item = null;
            }
            OnInventoryUpdated?.Invoke();
        }

        /// <summary>
        /// Add an item to a specific slot. If the slot is occupied, falls back to the first empty
        /// slot; if a stack of the same item already exists it merges into that stack instead.
        /// </summary>
        public bool AddItemToSlot(int slot, InventoryItem item, int number)
        {
            InventorySlot[] slots = Slots;
            if (slots[slot].Item != null)
                return AddToFirstEmptySlot(item, number);

            int i = FindStack(item);
            if (i >= 0) slot = i;

            slots[slot].Item = item;
            slots[slot].Number += number;
            OnInventoryUpdated?.Invoke();
            return true;
        }

        // ---- Persistence ----

        /// <summary>Capture the non-empty slots as a JArray of <c>{item, count, slot}</c>.</summary>
        public JToken CaptureState()
        {
            InventorySlot[] slots = Slots;
            var state = new JArray();
            for (int i = 0; i < slots.Length; i++)
            {
                if (slots[i].Item == null) continue;
                state.Add(new JObject
                {
                    ["item"] = slots[i].Item.ItemID,
                    ["count"] = slots[i].Number,
                    ["slot"] = i,
                });
            }
            return state;
        }

        /// <summary>Restore slot contents produced by <see cref="CaptureState"/> (positions preserved).</summary>
        public void RestoreState(JToken state)
        {
            EnsureInitialized();
            Array.Clear(_slots, 0, _slots.Length);

            if (state is JArray array)
            {
                foreach (JToken entry in array)
                {
                    int slot = entry["slot"] != null ? entry["slot"].ToObject<int>() : -1;
                    InventoryItem item = InventoryItem.GetFromID((string)entry["item"]);
                    if (item == null || slot < 0 || slot >= _slots.Length) continue;
                    _slots[slot].Item = item;
                    _slots[slot].Number = entry["count"].ToObject<int>();
                }
            }
            OnInventoryUpdated?.Invoke();
        }

        // ---- Conditions ----

        /// <summary>
        /// Answers the <c>"HasItem"</c> predicate (parameter 0 = item id) so inventory contents can
        /// gate Dialogue/Quest conditions. Returns <c>null</c> for any other predicate.
        /// </summary>
        public bool? Evaluate(string predicate, string[] parameters)
        {
            if (predicate == "HasItem")
                return HasItem(InventoryItem.GetFromID(parameters[0]));
            return null;
        }

        // ---- Slot search ----

        private int FindSlot(InventoryItem item)
        {
            int i = FindStack(item);
            if (i < 0) i = FindEmptySlot();
            return i;
        }

        private int FindEmptySlot()
        {
            InventorySlot[] slots = Slots;
            for (int i = 0; i < slots.Length; i++)
                if (slots[i].Item == null) return i;
            return -1;
        }

        private int FindStack(InventoryItem item)
        {
            if (item == null || !item.IsStackable) return -1;
            InventorySlot[] slots = Slots;
            for (int i = 0; i < slots.Length; i++)
                if (ReferenceEquals(slots[i].Item, item)) return i;
            return -1;
        }
    }
}
