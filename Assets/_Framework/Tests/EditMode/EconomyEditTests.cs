using System.Collections.Generic;
using Framework.Economy;
using NUnit.Framework;
using UnityEngine;

namespace Framework.Tests.EditMode
{
    public class ResourceStoreTests
    {
        private readonly List<ResourceType> _created = new();

        private ResourceType NewType(string name)
        {
            var type = ScriptableObject.CreateInstance<ResourceType>();
            type.name = name;
            _created.Add(type);
            return type;
        }

        private static ResourceCost Cost(params ResourceAmount[] lines) => new ResourceCost(lines);

        [TearDown]
        public void TearDown()
        {
            foreach (var type in _created)
                if (type != null) UnityEngine.Object.DestroyImmediate(type);
            _created.Clear();
        }

        [Test]
        public void CanAfford_ReturnsFalse_WhenBalanceBelowCost()
        {
            var minerals = NewType("minerals");
            var store = new ResourceStore(new[] { new ResourceAmount(minerals, 40) });

            Assert.IsFalse(store.CanAfford(Cost(new ResourceAmount(minerals, 50))));
        }

        [Test]
        public void CanAfford_ReturnsTrue_WhenBalanceExactlyEqualsCost()
        {
            var minerals = NewType("minerals");
            var store = new ResourceStore(new[] { new ResourceAmount(minerals, 50) });

            Assert.IsTrue(store.CanAfford(Cost(new ResourceAmount(minerals, 50))));
        }

        [Test]
        public void Spend_DeductsBalance_AndRaisesOnResourceChanged_WithCorrectDelta()
        {
            var minerals = NewType("minerals");
            var store = new ResourceStore(new[] { new ResourceAmount(minerals, 100) });
            int fired = 0;
            ResourceChange last = default;
            store.OnResourceChanged += change => { fired++; last = change; };

            bool ok = store.Spend(minerals, 30);

            Assert.IsTrue(ok);
            Assert.AreEqual(70, store.GetBalance(minerals));
            Assert.AreEqual(1, fired, "Exactly one change should fire.");
            Assert.AreSame(minerals, last.Type);
            Assert.AreEqual(100, last.OldAmount);
            Assert.AreEqual(70, last.NewAmount);
            Assert.AreEqual(-30, last.Delta);
        }

        [Test]
        public void Spend_ReturnsFalse_AndDoesNotMutate_NorFire_WhenUnaffordable()
        {
            var minerals = NewType("minerals");
            var store = new ResourceStore(new[] { new ResourceAmount(minerals, 20) });
            int fired = 0;
            store.OnResourceChanged += _ => fired++;

            bool ok = store.Spend(minerals, 50);

            Assert.IsFalse(ok);
            Assert.AreEqual(20, store.GetBalance(minerals), "Balance must be unchanged.");
            Assert.AreEqual(0, fired, "No change event on a rejected spend.");
        }

        [Test]
        public void Add_IncreasesBalance_AndRaisesChange()
        {
            var gold = NewType("gold");
            var store = new ResourceStore(new[] { new ResourceAmount(gold, 5) });
            int fired = 0;
            ResourceChange last = default;
            store.OnResourceChanged += change => { fired++; last = change; };

            store.Add(gold, 10);

            Assert.AreEqual(15, store.GetBalance(gold));
            Assert.AreEqual(1, fired);
            Assert.AreEqual(5, last.OldAmount);
            Assert.AreEqual(15, last.NewAmount);
            Assert.AreEqual(10, last.Delta);
        }

        [Test]
        public void CanAfford_ResourceCost_SumsAcrossMultipleResourceTypes()
        {
            var minerals = NewType("minerals");
            var gas = NewType("gas");
            var cost = Cost(new ResourceAmount(minerals, 50), new ResourceAmount(gas, 25));

            var both = new ResourceStore(new[]
            {
                new ResourceAmount(minerals, 50),
                new ResourceAmount(gas, 25),
            });
            Assert.IsTrue(both.CanAfford(cost), "True only when BOTH currencies are covered.");

            var gasShort = new ResourceStore(new[]
            {
                new ResourceAmount(minerals, 50),
                new ResourceAmount(gas, 24),
            });
            Assert.IsFalse(gasShort.CanAfford(cost));

            var mineralsShort = new ResourceStore(new[]
            {
                new ResourceAmount(minerals, 49),
                new ResourceAmount(gas, 25),
            });
            Assert.IsFalse(mineralsShort.CanAfford(cost));
        }

        [Test]
        public void TrySpend_ResourceCost_IsAllOrNothing()
        {
            var minerals = NewType("minerals");
            var gas = NewType("gas");
            var store = new ResourceStore(new[]
            {
                new ResourceAmount(minerals, 100),
                new ResourceAmount(gas, 10), // short for the cost below
            });
            var cost = Cost(new ResourceAmount(minerals, 50), new ResourceAmount(gas, 25));

            bool ok = store.TrySpend(cost);

            Assert.IsFalse(ok);
            Assert.AreEqual(100, store.GetBalance(minerals), "Minerals must NOT be deducted when the spend fails.");
            Assert.AreEqual(10, store.GetBalance(gas), "Gas must NOT be deducted when the spend fails.");
        }

        [Test]
        public void TrySpend_ResourceCost_DeductsEveryCurrency_WhenAffordable()
        {
            var minerals = NewType("minerals");
            var gas = NewType("gas");
            var store = new ResourceStore(new[]
            {
                new ResourceAmount(minerals, 100),
                new ResourceAmount(gas, 40),
            });
            var cost = Cost(new ResourceAmount(minerals, 50), new ResourceAmount(gas, 25));

            bool ok = store.TrySpend(cost);

            Assert.IsTrue(ok);
            Assert.AreEqual(50, store.GetBalance(minerals));
            Assert.AreEqual(15, store.GetBalance(gas));
        }
    }
}
