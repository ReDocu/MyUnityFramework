using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using Framework.Inventory;
using Framework.Persistence;
using Newtonsoft.Json.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

// NOTE: the runtime TYPE 'Inventory' lives in namespace 'Framework.Inventory'. Inside this test
// namespace the bare identifier 'Inventory' resolves to the NAMESPACE, so the type is always
// written fully-qualified as 'Framework.Inventory.Inventory'.
namespace Framework.Tests.PlayMode
{
    public class InventoryPlayTests
    {
        private static T MakeItem<T>(string id) where T : InventoryItem
        {
            var item = ScriptableObject.CreateInstance<T>();
            typeof(InventoryItem)
                .GetField("_itemID", BindingFlags.Instance | BindingFlags.NonPublic)
                .SetValue(item, id);
            return item;
        }

        private static void SeedLookup(params InventoryItem[] items)
        {
            var dict = new Dictionary<string, InventoryItem>();
            foreach (InventoryItem item in items) dict[item.ItemID] = item;
            typeof(InventoryItem)
                .GetField("_itemLookupCache", BindingFlags.Static | BindingFlags.NonPublic)
                .SetValue(null, dict);
        }

        [UnityTest]
        public IEnumerator Pickup_PickupItem_GivesItemToInventory_AndDestroysPickup()
        {
            var playerGo = new GameObject("player");
            var inventory = playerGo.AddComponent<Framework.Inventory.Inventory>();

            var item = MakeItem<StackableInventoryItem>("pickup-item");

            var pickupGo = new GameObject("pickup");
            var pickup = pickupGo.AddComponent<Pickup>();
            pickup.Setup(item, 3);
            yield return null; // let a frame elapse so lifecycle settles

            pickup.PickupItem();
            yield return null; // let the deferred Destroy take effect

            Assert.IsTrue(inventory.HasItem(item));
            Assert.AreEqual(3, inventory.GetNumberInSlot(0));
            Assert.IsTrue(pickupGo == null, "Pickup GameObject should be destroyed after collection.");

            UnityEngine.Object.DestroyImmediate(playerGo);
            UnityEngine.Object.DestroyImmediate(item);
        }

        [UnityTest]
        public IEnumerator Inventory_SaveableEntity_RoundTripsThroughJObject()
        {
            var item = MakeItem<StackableInventoryItem>("save-item");
            SeedLookup(item);

            var go = new GameObject("player");
            var entity = go.AddComponent<SaveableEntity>();
            // Runtime-created entities have no editor-assigned GUID; set one so state re-binds.
            typeof(SaveableEntity)
                .GetField("_uniqueIdentifier", BindingFlags.Instance | BindingFlags.NonPublic)
                .SetValue(entity, "inv-play-guid");
            var inventory = go.AddComponent<Framework.Inventory.Inventory>();
            yield return null; // Awake allocates slots

            inventory.AddToFirstEmptySlot(item, 4);

            JObject state = entity.CaptureState();

            inventory.RemoveFromSlot(0, 4);
            Assert.IsFalse(inventory.HasItem(item));

            entity.RestoreState(state);

            Assert.IsTrue(inventory.HasItem(item));
            Assert.AreEqual(4, inventory.GetNumberInSlot(0));

            UnityEngine.Object.DestroyImmediate(go);
            UnityEngine.Object.DestroyImmediate(item);
        }

        [UnityTest]
        public IEnumerator Inventory_OnInventoryUpdated_Fires_OnAdd()
        {
            var go = new GameObject("player");
            var inventory = go.AddComponent<Framework.Inventory.Inventory>();
            yield return null;

            int fired = 0;
            inventory.OnInventoryUpdated += () => fired++;

            var item = MakeItem<StackableInventoryItem>("evt-item");
            inventory.AddToFirstEmptySlot(item, 1);

            Assert.AreEqual(1, fired);

            UnityEngine.Object.DestroyImmediate(go);
            UnityEngine.Object.DestroyImmediate(item);
        }
    }
}
