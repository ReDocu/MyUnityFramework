using Framework.Inventory;
using Newtonsoft.Json.Linq;
using NUnit.Framework;
using UnityEngine;

// See InventoryEditTests for the 'Inventory' namespace/type collision note; this file only uses
// Equipment/EquipableItem, which do not collide.
namespace Framework.Tests.EditMode
{
    public class EquipmentTests
    {
        private static Equipment NewEquipment(out GameObject go)
        {
            go = new GameObject("equipment");
            return go.AddComponent<Equipment>();
        }

        [Test]
        public void AddItem_RemoveItem_GetItemInSlot()
        {
            Equipment equipment = NewEquipment(out GameObject go);
            var weapon = InventoryTestFactory.MakeEquipable("w", EquipLocation.Weapon);

            equipment.AddItem(EquipLocation.Weapon, weapon);
            Assert.AreEqual(weapon, equipment.GetItemInSlot(EquipLocation.Weapon));

            equipment.RemoveItem(EquipLocation.Weapon);
            Assert.IsNull(equipment.GetItemInSlot(EquipLocation.Weapon));

            UnityEngine.Object.DestroyImmediate(go);
            UnityEngine.Object.DestroyImmediate(weapon);
        }

        [Test]
        public void CanEquip_ReturnsFalse_OnLocationMismatch()
        {
            Equipment equipment = NewEquipment(out GameObject go);
            var helmet = InventoryTestFactory.MakeEquipable("h", EquipLocation.Helmet);

            Assert.IsFalse(helmet.CanEquip(EquipLocation.Body, equipment));
            Assert.IsTrue(helmet.CanEquip(EquipLocation.Helmet, equipment));

            UnityEngine.Object.DestroyImmediate(go);
            UnityEngine.Object.DestroyImmediate(helmet);
        }

        [Test]
        public void CaptureState_UsesEnumStringKeys_AndRestoreRoundTrips()
        {
            var weapon = InventoryTestFactory.MakeEquipable("weapon-id", EquipLocation.Weapon);
            var helmet = InventoryTestFactory.MakeEquipable("helmet-id", EquipLocation.Helmet);
            InventoryTestFactory.SeedLookup(weapon, helmet);

            Equipment equipment = NewEquipment(out GameObject go);
            equipment.AddItem(EquipLocation.Weapon, weapon);
            equipment.AddItem(EquipLocation.Helmet, helmet);

            JToken state = equipment.CaptureState();
            Assert.IsInstanceOf<JObject>(state);
            var obj = (JObject)state;
            Assert.IsTrue(obj.ContainsKey("Weapon"));
            Assert.IsTrue(obj.ContainsKey("Helmet"));

            var restoredGo = new GameObject("equipment2");
            var restored = restoredGo.AddComponent<Equipment>();
            restored.RestoreState(state);

            Assert.AreEqual(weapon, restored.GetItemInSlot(EquipLocation.Weapon));
            Assert.AreEqual(helmet, restored.GetItemInSlot(EquipLocation.Helmet));

            UnityEngine.Object.DestroyImmediate(go);
            UnityEngine.Object.DestroyImmediate(restoredGo);
            UnityEngine.Object.DestroyImmediate(weapon);
            UnityEngine.Object.DestroyImmediate(helmet);
        }
    }

    public class EquipmentPredicateTests
    {
        [Test]
        public void Evaluate_HasItemEquipped_TrueAfterEquip_NullForUnknownPredicate()
        {
            var weapon = InventoryTestFactory.MakeEquipable("pred-weapon", EquipLocation.Weapon);
            InventoryTestFactory.SeedLookup(weapon);

            var go = new GameObject("equipment");
            var equipment = go.AddComponent<Equipment>();

            Assert.IsFalse(equipment.Evaluate("Nope", new[] { "pred-weapon" }).HasValue);

            equipment.AddItem(EquipLocation.Weapon, weapon);
            Assert.IsTrue(equipment.Evaluate("HasItemEquipped", new[] { "pred-weapon" }) == true);

            UnityEngine.Object.DestroyImmediate(go);
            UnityEngine.Object.DestroyImmediate(weapon);
        }
    }
}
