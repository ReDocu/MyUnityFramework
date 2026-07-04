using System.Collections;
using Framework.Combat;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Framework.Tests.PlayMode
{
    public class StubMaxHealthProvider : MonoBehaviour, IMaxHealthProvider
    {
        public float GetMaxHealth() => 250f;
    }

    public class TestDamageDealer : DamageDealer
    {
        public bool Deal(GameObject target) => ApplyDamage(target, Vector3.zero);
    }

    public class CombatPlayTests
    {
        [UnityTest]
        public IEnumerator MaxHealthProvider_OverridesSerializedFallback()
        {
            var go = new GameObject("health");
            go.AddComponent<StubMaxHealthProvider>();
            var health = go.AddComponent<Health>();
            yield return null; // Awake resolves the provider and initializes health

            Assert.AreEqual(250f, health.MaxHealth, 1e-4f);
            Assert.AreEqual(250f, health.CurrentHealth, 1e-4f); // starts full at the provider's max

            UnityEngine.Object.DestroyImmediate(go);
        }

        [UnityTest]
        public IEnumerator DamageDealer_DamagesTarget_AndDedupesPerActivation()
        {
            var dealerGo = new GameObject("dealer");
            var dealer = dealerGo.AddComponent<TestDamageDealer>();
            dealer.SetAttack(25f);

            var targetGo = new GameObject("target");
            var health = targetGo.AddComponent<Health>();
            yield return null;

            Assert.IsTrue(dealer.Deal(targetGo));
            Assert.AreEqual(75f, health.CurrentHealth, 1e-4f);

            Assert.IsFalse(dealer.Deal(targetGo), "Same target should be ignored until ResetHits.");
            Assert.AreEqual(75f, health.CurrentHealth, 1e-4f);

            dealer.ResetHits();
            Assert.IsTrue(dealer.Deal(targetGo));
            Assert.AreEqual(50f, health.CurrentHealth, 1e-4f);

            UnityEngine.Object.DestroyImmediate(dealerGo);
            UnityEngine.Object.DestroyImmediate(targetGo);
        }
    }
}
