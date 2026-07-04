using System.Collections.Generic;
using Framework.Persistence;
using Newtonsoft.Json.Linq;
using UnityEngine;

namespace Framework.Inventory
{
    /// <summary>
    /// Spawns pickups into the world and persists them so they survive save/load. Modernized from
    /// RPG-master's GameDev.tv <c>ItemDropper</c>: <see cref="Framework.Persistence.ISaveable"/>
    /// JToken save using <see cref="Framework.Persistence.JTokenExtensions.ToToken(Vector3)"/> /
    /// <see cref="Framework.Persistence.JTokenExtensions.ToVector3"/> instead of
    /// <c>SerializableVector3</c>; drops are re-spawned on <see cref="RestoreState"/> because
    /// runtime pickups own no <c>SaveableEntity</c> GUID. The tracking list is created lazily.
    /// </summary>
    public class ItemDropper : MonoBehaviour, ISaveable
    {
        private List<Pickup> _droppedItems;

        private List<Pickup> DroppedItems => _droppedItems ??= new List<Pickup>();

        /// <summary>Drop <paramref name="number"/> of an item at the drop location.</summary>
        public void DropItem(InventoryItem item, int number) =>
            SpawnPickup(item, GetDropLocation(), number);

        /// <summary>Drop a single item at the drop location.</summary>
        public void DropItem(InventoryItem item) =>
            SpawnPickup(item, GetDropLocation(), 1);

        /// <summary>Override to customize where dropped pickups appear. Defaults to this transform's position.</summary>
        protected virtual Vector3 GetDropLocation() => transform.position;

        /// <summary>Spawn a pickup and track it for persistence.</summary>
        public void SpawnPickup(InventoryItem item, Vector3 location, int number)
        {
            Pickup pickup = item.SpawnPickup(location, number);
            DroppedItems.Add(pickup);
        }

        /// <summary>Capture live drops as a JArray of <c>{item, position, number}</c>.</summary>
        public JToken CaptureState()
        {
            RemoveDestroyedDrops();
            var state = new JArray();
            foreach (Pickup pickup in DroppedItems)
            {
                state.Add(new JObject
                {
                    ["item"] = pickup.GetItem().ItemID,
                    ["position"] = pickup.transform.position.ToToken(),
                    ["number"] = pickup.GetNumber(),
                });
            }
            return state;
        }

        /// <summary>Re-spawn the drops captured by <see cref="CaptureState"/>.</summary>
        public void RestoreState(JToken state)
        {
            if (state is not JArray array) return;
            foreach (JToken entry in array)
            {
                InventoryItem item = InventoryItem.GetFromID((string)entry["item"]);
                Vector3 position = entry["position"].ToVector3();
                int number = entry["number"].ToObject<int>();
                if (item != null) SpawnPickup(item, position, number);
            }
        }

        // Prune pickups the player has already collected (Unity fake-null in the list); calling
        // GetItem()/transform on a destroyed pickup during capture would throw.
        private void RemoveDestroyedDrops()
        {
            var alive = new List<Pickup>();
            foreach (Pickup pickup in DroppedItems)
                if (pickup != null) alive.Add(pickup);
            _droppedItems = alive;
        }
    }
}
