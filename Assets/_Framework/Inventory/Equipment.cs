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
    /// Stores the items a character has equipped, keyed by <see cref="EquipLocation"/>. Modernized
    /// from RPG-master's GameDev.tv <c>Equipment</c>: an instance <see cref="OnEquipmentUpdated"/>
    /// event, <see cref="Framework.Persistence.ISaveable"/> JToken save as a <c>JObject</c> keyed by
    /// <c>EquipLocation.ToString()</c> → item id (parsed back with <c>Enum.Parse</c>, replacing the
    /// BinaryFormatter dictionary save), <see cref="Framework.UI.IObservableModel"/> for
    /// presenter auto-refresh, and <see cref="Framework.Conditions.IPredicateEvaluator"/> exposing a
    /// <c>"HasItemEquipped"</c> predicate so equipment state can drive Dialogue/Quest conditions.
    /// The backing dictionary is created lazily (reference-type field initializers are unreliable
    /// for editor-added components).
    /// </summary>
    public class Equipment : MonoBehaviour, ISaveable, IObservableModel, IPredicateEvaluator
    {
        private Dictionary<EquipLocation, EquipableItem> _equipped;

        /// <summary>Raised after an item is equipped or removed.</summary>
        public event Action OnEquipmentUpdated;

        event Action IObservableModel.Changed
        {
            add => OnEquipmentUpdated += value;
            remove => OnEquipmentUpdated -= value;
        }

        private Dictionary<EquipLocation, EquipableItem> Equipped =>
            _equipped ??= new Dictionary<EquipLocation, EquipableItem>();

        /// <summary>The item in the given slot, or <c>null</c> if that slot is empty.</summary>
        public EquipableItem GetItemInSlot(EquipLocation location) =>
            Equipped.TryGetValue(location, out EquipableItem item) ? item : null;

        /// <summary>Equip an item to a slot. Do not call for an item that cannot go in the slot.</summary>
        public void AddItem(EquipLocation slot, EquipableItem item)
        {
            Debug.Assert(item.CanEquip(slot, this));
            Equipped[slot] = item;
            OnEquipmentUpdated?.Invoke();
        }

        /// <summary>Un-equip whatever is in the given slot.</summary>
        public void RemoveItem(EquipLocation slot)
        {
            Equipped.Remove(slot);
            OnEquipmentUpdated?.Invoke();
        }

        /// <summary>Enumerate the slots that currently contain an item.</summary>
        public IEnumerable<EquipLocation> GetAllPopulatedSlots() => Equipped.Keys;

        /// <summary>Is any equipped item's <see cref="InventoryItem.ItemID"/> equal to <paramref name="itemID"/>?</summary>
        public bool HasItemEquipped(string itemID)
        {
            foreach (EquipableItem item in Equipped.Values)
                if (item != null && item.ItemID == itemID) return true;
            return false;
        }

        // ---- Persistence ----

        /// <summary>Capture equipped items as a JObject keyed by EquipLocation name → item id.</summary>
        public JToken CaptureState()
        {
            var state = new JObject();
            foreach (KeyValuePair<EquipLocation, EquipableItem> pair in Equipped)
                if (pair.Value != null)
                    state[pair.Key.ToString()] = pair.Value.ItemID;
            return state;
        }

        /// <summary>Restore equipped items produced by <see cref="CaptureState"/>.</summary>
        public void RestoreState(JToken state)
        {
            Equipped.Clear();
            if (state is JObject obj)
            {
                foreach (JProperty property in obj.Properties())
                {
                    if (!Enum.TryParse(property.Name, out EquipLocation location)) continue;
                    if (InventoryItem.GetFromID((string)property.Value) is EquipableItem item)
                        Equipped[location] = item;
                }
            }
            OnEquipmentUpdated?.Invoke();
        }

        // ---- Conditions ----

        /// <summary>
        /// Answers the <c>"HasItemEquipped"</c> predicate (parameter 0 = item id) so equipped gear
        /// can gate Dialogue/Quest conditions. Returns <c>null</c> for any other predicate.
        /// </summary>
        public bool? Evaluate(string predicate, string[] parameters)
        {
            if (predicate == "HasItemEquipped")
                return HasItemEquipped(parameters[0]);
            return null;
        }
    }
}
