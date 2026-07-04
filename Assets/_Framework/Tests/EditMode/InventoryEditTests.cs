using System.Collections.Generic;
using System.Reflection;
using Framework.Inventory;
using Framework.Inventory.UI;
using Newtonsoft.Json.Linq;
using NUnit.Framework;
using UnityEngine;

// NOTE: the runtime TYPE 'Inventory' lives in namespace 'Framework.Inventory'. Inside this test
// namespace the bare identifier 'Inventory' resolves to the NAMESPACE, so the type is always
// written fully-qualified as 'Framework.Inventory.Inventory'.
namespace Framework.Tests.EditMode
{
    /// <summary>Shared, hermetic builders for the inventory edit-mode tests (no play lifecycle).</summary>
    internal static class InventoryTestFactory
    {
        public static Framework.Inventory.Inventory NewInventory(int size)
        {
            var go = new GameObject("inventory");
            var inventory = go.AddComponent<Framework.Inventory.Inventory>();
            typeof(Framework.Inventory.Inventory)
                .GetField("_inventorySize", BindingFlags.Instance | BindingFlags.NonPublic)
                .SetValue(inventory, size);
            return inventory;
        }

        public static T MakeItem<T>(string id) where T : InventoryItem
        {
            var item = ScriptableObject.CreateInstance<T>();
            typeof(InventoryItem)
                .GetField("_itemID", BindingFlags.Instance | BindingFlags.NonPublic)
                .SetValue(item, id);
            return item;
        }

        public static EquipableItem MakeEquipable(string id, EquipLocation location)
        {
            var item = MakeItem<EquipableItem>(id);
            typeof(EquipableItem)
                .GetField("<AllowedEquipLocation>k__BackingField", BindingFlags.Instance | BindingFlags.NonPublic)
                .SetValue(item, location);
            return item;
        }

        // Seed the static GetFromID cache so restore resolves CreateInstance items without Resources.
        public static void SeedLookup(params InventoryItem[] items)
        {
            var dict = new Dictionary<string, InventoryItem>();
            foreach (InventoryItem item in items) dict[item.ItemID] = item;
            typeof(InventoryItem)
                .GetField("_itemLookupCache", BindingFlags.Static | BindingFlags.NonPublic)
                .SetValue(null, dict);
        }

        public static void SetField(object target, string field, object value) =>
            target.GetType().GetField(field, BindingFlags.Instance | BindingFlags.NonPublic)
                .SetValue(target, value);
    }

    public class InventoryItemTests
    {
        [Test]
        public void IsStackable_TrueForStackable_FalseForBase()
        {
            var stack = ScriptableObject.CreateInstance<StackableInventoryItem>();
            var equip = ScriptableObject.CreateInstance<EquipableItem>();

            Assert.IsTrue(stack.IsStackable);
            Assert.IsFalse(equip.IsStackable);

            UnityEngine.Object.DestroyImmediate(stack);
            UnityEngine.Object.DestroyImmediate(equip);
        }

        [Test]
        public void GetFromID_Unknown_ReturnsNull()
        {
            InventoryTestFactory.SeedLookup(); // empty lookup
            Assert.IsNull(InventoryItem.GetFromID("does-not-exist"));
            Assert.IsNull(InventoryItem.GetFromID(null));
        }

        [Test]
        public void OnBeforeSerialize_AssignsGuid_WhenBlank()
        {
            var item = ScriptableObject.CreateInstance<StackableInventoryItem>();
            typeof(InventoryItem)
                .GetField("_itemID", BindingFlags.Instance | BindingFlags.NonPublic)
                .SetValue(item, null);

            ((ISerializationCallbackReceiver)item).OnBeforeSerialize();

            Assert.IsFalse(string.IsNullOrEmpty(item.ItemID));

            UnityEngine.Object.DestroyImmediate(item);
        }
    }

    public class InventoryTests
    {
        [Test]
        public void AddToFirstEmptySlot_FillsFirstEmpty_AndReportsSizes()
        {
            var inventory = InventoryTestFactory.NewInventory(4);
            var item = InventoryTestFactory.MakeItem<EquipableItem>("sword");

            Assert.IsTrue(inventory.AddToFirstEmptySlot(item, 1));
            Assert.AreEqual(item, inventory.GetItemInSlot(0));
            Assert.AreEqual(1, inventory.GetNumberInSlot(0));
            Assert.AreEqual(4, inventory.GetSize());
            Assert.AreEqual(3, inventory.FreeSlots());

            UnityEngine.Object.DestroyImmediate(inventory.gameObject);
            UnityEngine.Object.DestroyImmediate(item);
        }

        [Test]
        public void Stackable_MergesIntoOneSlot_NonStackable_TakesSeparateSlots()
        {
            var inventory = InventoryTestFactory.NewInventory(4);
            var stack = InventoryTestFactory.MakeItem<StackableInventoryItem>("potion");
            var equip = InventoryTestFactory.MakeItem<EquipableItem>("shield");

            inventory.AddToFirstEmptySlot(stack, 1);
            inventory.AddToFirstEmptySlot(stack, 1);
            Assert.AreEqual(2, inventory.GetNumberInSlot(0));

            inventory.AddToFirstEmptySlot(equip, 1);
            inventory.AddToFirstEmptySlot(equip, 1);
            Assert.AreEqual(equip, inventory.GetItemInSlot(1));
            Assert.AreEqual(equip, inventory.GetItemInSlot(2));

            UnityEngine.Object.DestroyImmediate(inventory.gameObject);
            UnityEngine.Object.DestroyImmediate(stack);
            UnityEngine.Object.DestroyImmediate(equip);
        }

        [Test]
        public void RemoveFromSlot_ToZero_ClearsItem()
        {
            var inventory = InventoryTestFactory.NewInventory(4);
            var stack = InventoryTestFactory.MakeItem<StackableInventoryItem>("arrow");

            inventory.AddToFirstEmptySlot(stack, 2);
            inventory.RemoveFromSlot(0, 2);

            Assert.IsNull(inventory.GetItemInSlot(0));
            Assert.AreEqual(0, inventory.GetNumberInSlot(0));

            UnityEngine.Object.DestroyImmediate(inventory.gameObject);
            UnityEngine.Object.DestroyImmediate(stack);
        }

        [Test]
        public void HasItem_And_HasSpaceFor_ReflectContentsAndFullness()
        {
            var inventory = InventoryTestFactory.NewInventory(1);
            var a = InventoryTestFactory.MakeItem<EquipableItem>("a");
            var b = InventoryTestFactory.MakeItem<EquipableItem>("b");

            Assert.IsTrue(inventory.HasSpaceFor(a));
            inventory.AddToFirstEmptySlot(a, 1);

            Assert.IsTrue(inventory.HasItem(a));
            Assert.IsFalse(inventory.HasItem(b));
            Assert.IsFalse(inventory.HasSpaceFor(b)); // full

            UnityEngine.Object.DestroyImmediate(inventory.gameObject);
            UnityEngine.Object.DestroyImmediate(a);
            UnityEngine.Object.DestroyImmediate(b);
        }

        [Test]
        public void OnInventoryUpdated_FiresOncePerAddAndRemove()
        {
            var inventory = InventoryTestFactory.NewInventory(4);
            var item = InventoryTestFactory.MakeItem<EquipableItem>("gem");
            int fired = 0;
            inventory.OnInventoryUpdated += () => fired++;

            inventory.AddToFirstEmptySlot(item, 1);
            Assert.AreEqual(1, fired);

            inventory.RemoveFromSlot(0, 1);
            Assert.AreEqual(2, fired);

            UnityEngine.Object.DestroyImmediate(inventory.gameObject);
            UnityEngine.Object.DestroyImmediate(item);
        }
    }

    public class InventorySaveTests
    {
        [Test]
        public void CaptureState_ThenRestore_RoundTripsItemsAndCounts()
        {
            var stack = InventoryTestFactory.MakeItem<StackableInventoryItem>("save-stack");
            var equip = InventoryTestFactory.MakeItem<EquipableItem>("save-equip");
            InventoryTestFactory.SeedLookup(stack, equip);

            var inventory = InventoryTestFactory.NewInventory(6);
            inventory.AddToFirstEmptySlot(stack, 3); // slot 0
            inventory.AddToFirstEmptySlot(equip, 1); // slot 1

            JToken state = inventory.CaptureState();
            Assert.IsInstanceOf<JArray>(state);

            var restored = InventoryTestFactory.NewInventory(6);
            restored.RestoreState(state);

            Assert.AreEqual(stack, restored.GetItemInSlot(0));
            Assert.AreEqual(3, restored.GetNumberInSlot(0));
            Assert.AreEqual(equip, restored.GetItemInSlot(1));
            Assert.IsTrue(restored.HasItem(equip));

            UnityEngine.Object.DestroyImmediate(inventory.gameObject);
            UnityEngine.Object.DestroyImmediate(restored.gameObject);
            UnityEngine.Object.DestroyImmediate(stack);
            UnityEngine.Object.DestroyImmediate(equip);
        }
    }

    public class InventoryPredicateTests
    {
        [Test]
        public void Evaluate_HasItem_TrueAfterAdd_NullForUnknownPredicate()
        {
            var item = InventoryTestFactory.MakeItem<StackableInventoryItem>("pred-item");
            InventoryTestFactory.SeedLookup(item);
            var inventory = InventoryTestFactory.NewInventory(4);

            Assert.IsFalse(inventory.Evaluate("SomethingElse", new[] { "pred-item" }).HasValue);

            inventory.AddToFirstEmptySlot(item, 1);
            Assert.IsTrue(inventory.Evaluate("HasItem", new[] { "pred-item" }) == true);

            UnityEngine.Object.DestroyImmediate(inventory.gameObject);
            UnityEngine.Object.DestroyImmediate(item);
        }
    }

    // Exercises the REUSED Framework.UI.Dragging seam via the concrete slot views (no play loop).
    public class DragContainerTests
    {
        [Test]
        public void InventorySlotUI_DelegatesToInventory()
        {
            var inventory = InventoryTestFactory.NewInventory(4);
            var go = new GameObject("slot");
            var slot = go.AddComponent<InventorySlotUI>();
            InventoryTestFactory.SetField(slot, "_inventory", inventory);
            InventoryTestFactory.SetField(slot, "_index", 0);

            var item = InventoryTestFactory.MakeItem<StackableInventoryItem>("drag-item");

            Assert.AreEqual(int.MaxValue, slot.MaxAcceptable(item));
            slot.AddItems(item, 2);
            Assert.AreEqual(item, slot.GetItem());
            Assert.AreEqual(2, slot.GetNumber());
            slot.RemoveItems(2);
            Assert.IsNull(slot.GetItem());

            UnityEngine.Object.DestroyImmediate(go);
            UnityEngine.Object.DestroyImmediate(inventory.gameObject);
            UnityEngine.Object.DestroyImmediate(item);
        }

        [Test]
        public void EquipmentSlotUI_MaxAcceptable_GatesEquipableAndEmptiness()
        {
            var equipmentGo = new GameObject("equipment");
            var equipment = equipmentGo.AddComponent<Equipment>();

            var slotGo = new GameObject("equipSlot");
            var slot = slotGo.AddComponent<EquipmentSlotUI>();
            InventoryTestFactory.SetField(slot, "_equipment", equipment);
            InventoryTestFactory.SetField(slot, "_equipLocation", EquipLocation.Weapon);

            var weapon = InventoryTestFactory.MakeEquipable("weapon", EquipLocation.Weapon);
            var potion = InventoryTestFactory.MakeItem<StackableInventoryItem>("potion");

            Assert.AreEqual(0, slot.MaxAcceptable(potion)); // not equipable
            Assert.AreEqual(1, slot.MaxAcceptable(weapon)); // valid empty slot

            slot.AddItems(weapon, 1);
            Assert.AreEqual(0, slot.MaxAcceptable(weapon)); // now occupied

            UnityEngine.Object.DestroyImmediate(slotGo);
            UnityEngine.Object.DestroyImmediate(equipmentGo);
            UnityEngine.Object.DestroyImmediate(weapon);
            UnityEngine.Object.DestroyImmediate(potion);
        }
    }
}
