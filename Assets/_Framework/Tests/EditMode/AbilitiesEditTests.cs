using System.Linq;
using System.Reflection;
using Framework.Abilities;
using Framework.Combat;
using NUnit.Framework;
using UnityEngine;

namespace Framework.Tests.EditMode
{
    // ---- Shared reflection helpers + doubles --------------------------------

    internal static class AbilityTestUtil
    {
        public static void SetField(object target, string name, object value)
            => target.GetType()
                .GetField(name, BindingFlags.Instance | BindingFlags.NonPublic)
                .SetValue(target, value);

        public static void SetProp(object target, string name, object value)
            => target.GetType()
                .GetProperty(name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
                .SetValue(target, value);
    }

    /// <summary>Always-empty resource so affordability gating can be exercised without a real pool.</summary>
    internal class StubResourcePool : MonoBehaviour, IResourcePool
    {
        public float Current => 0f;
        public float Max => 0f;
        public bool HasEnough(float amount) => false;
        public bool TrySpend(float amount) => false;
    }

    // ---- CooldownStore ------------------------------------------------------

    public class CooldownStoreTests
    {
        [Test]
        public void StartCooldown_TracksRemainingAndFraction()
        {
            var go = new GameObject("cd");
            var store = go.AddComponent<CooldownStore>();
            var ability = ScriptableObject.CreateInstance<Ability>();
            var other = ScriptableObject.CreateInstance<Ability>();

            store.StartCooldown(ability, 5f);

            Assert.AreEqual(5f, store.GetTimeRemaining(ability), 1e-4f);
            Assert.AreEqual(1f, store.GetFractionRemaining(ability), 1e-4f);
            Assert.AreEqual(0f, store.GetTimeRemaining(other), 1e-4f);
            Assert.AreEqual(0f, store.GetFractionRemaining(null), 1e-4f);

            Object.DestroyImmediate(go);
            Object.DestroyImmediate(ability);
            Object.DestroyImmediate(other);
        }
    }

    // ---- ResourcePool -------------------------------------------------------

    public class ResourcePoolTests
    {
        [Test]
        public void TrySpend_ReducesCurrent_AndRejectsUnaffordable()
        {
            var go = new GameObject("res");
            var pool = go.AddComponent<ResourcePool>();
            AbilityTestUtil.SetField(pool, "_maxResource", 100f);
            pool.Refill();

            Assert.IsTrue(pool.TrySpend(30f));
            Assert.AreEqual(70f, pool.Current, 1e-4f);

            Assert.IsFalse(pool.HasEnough(9999f));
            Assert.IsFalse(pool.TrySpend(9999f));
            Assert.AreEqual(70f, pool.Current, 1e-4f);

            Object.DestroyImmediate(go);
        }
    }

    // ---- Filters ------------------------------------------------------------

    public class FilterTests
    {
        [Test]
        public void TagFilter_KeepsOnlyTaggedTargets()
        {
            var tagged1 = new GameObject("a") { tag = "Player" };
            var tagged2 = new GameObject("b") { tag = "Player" };
            var untagged = new GameObject("c"); // default "Untagged"

            var filter = ScriptableObject.CreateInstance<TagFilter>();
            AbilityTestUtil.SetField(filter, "_tagToFilter", "Player");

            var result = filter.Filter(new[] { tagged1, tagged2, untagged }).ToList();

            Assert.AreEqual(2, result.Count);
            Assert.Contains(tagged1, result);
            Assert.Contains(tagged2, result);
            Assert.IsFalse(result.Contains(untagged));

            Object.DestroyImmediate(tagged1);
            Object.DestroyImmediate(tagged2);
            Object.DestroyImmediate(untagged);
            Object.DestroyImmediate(filter);
        }

        [Test]
        public void DamageableFilter_KeepsOnlyDamageable_AndExcludesDead()
        {
            var withHealth = new GameObject("hp");
            withHealth.AddComponent<Health>();
            var plain = new GameObject("plain");

            var filter = ScriptableObject.CreateInstance<DamageableFilter>();

            var result = filter.Filter(new[] { withHealth, plain }).ToList();
            Assert.AreEqual(1, result.Count);
            Assert.Contains(withHealth, result);

            // A dead target is excluded while _excludeDead is on (default).
            var deadGo = new GameObject("dead");
            var deadHealth = deadGo.AddComponent<Health>();
            deadHealth.TakeDamage(new DamageInfo(9999f));
            Assert.IsTrue(deadHealth.IsDead);

            var afterDead = filter.Filter(new[] { withHealth, deadGo }).ToList();
            Assert.AreEqual(1, afterDead.Count);
            Assert.Contains(withHealth, afterDead);
            Assert.IsFalse(afterDead.Contains(deadGo));

            Object.DestroyImmediate(withHealth);
            Object.DestroyImmediate(plain);
            Object.DestroyImmediate(deadGo);
            Object.DestroyImmediate(filter);
        }
    }

    // ---- SelfTargeting ------------------------------------------------------

    public class SelfTargetingTests
    {
        [Test]
        public void StartTargeting_TargetsCaster_Synchronously()
        {
            var go = new GameObject("caster");
            go.transform.position = new Vector3(3f, 0f, 7f);
            var user = go.AddComponent<AbilityUser>();

            var targeting = ScriptableObject.CreateInstance<SelfTargeting>();
            var data = new AbilityData(user);

            bool finished = false;
            targeting.StartTargeting(data, () => finished = true);

            Assert.IsTrue(finished);
            var targets = data.Targets.ToList();
            Assert.AreEqual(1, targets.Count);
            Assert.AreSame(go, targets[0]);
            Assert.AreEqual(go.transform.position, data.TargetedPoint);

            Object.DestroyImmediate(go);
            Object.DestroyImmediate(targeting);
        }
    }

    // ---- Damage / Heal effects ---------------------------------------------

    public class EffectTests
    {
        [Test]
        public void DamageEffect_ReducesTargetHealth_AndFinishes()
        {
            var casterGo = new GameObject("caster");
            var user = casterGo.AddComponent<AbilityUser>();

            var targetGo = new GameObject("target");
            var health = targetGo.AddComponent<Health>();

            var effect = ScriptableObject.CreateInstance<DamageEffect>();
            AbilityTestUtil.SetField(effect, "_damage", 30f);

            var data = new AbilityData(user) { Targets = new[] { targetGo } };
            bool finished = false;
            effect.StartEffect(data, () => finished = true);

            Assert.AreEqual(70f, health.CurrentHealth, 1e-4f);
            Assert.IsTrue(finished);

            Object.DestroyImmediate(casterGo);
            Object.DestroyImmediate(targetGo);
            Object.DestroyImmediate(effect);
        }

        [Test]
        public void HealEffect_RestoresHealth_CappedAtMax()
        {
            var casterGo = new GameObject("caster");
            var user = casterGo.AddComponent<AbilityUser>();

            var targetGo = new GameObject("target");
            var health = targetGo.AddComponent<Health>();
            health.TakeDamage(new DamageInfo(50f)); // -> 50

            var effect = ScriptableObject.CreateInstance<HealEffect>();
            AbilityTestUtil.SetField(effect, "_healthChange", 20f);

            var data = new AbilityData(user) { Targets = new[] { targetGo } };
            effect.StartEffect(data, () => { });
            Assert.AreEqual(70f, health.CurrentHealth, 1e-4f);

            // Overheal clamps to max.
            AbilityTestUtil.SetField(effect, "_healthChange", 1000f);
            effect.StartEffect(data, () => { });
            Assert.AreEqual(100f, health.CurrentHealth, 1e-4f);

            Object.DestroyImmediate(casterGo);
            Object.DestroyImmediate(targetGo);
            Object.DestroyImmediate(effect);
        }
    }

    // ---- Ability gating + synchronous pipeline ------------------------------

    public class AbilityTryUseTests
    {
        private static Ability BuildSelfDamageAbility(float damage, float manaCost, float cooldown)
        {
            var self = ScriptableObject.CreateInstance<SelfTargeting>();
            var dmg = ScriptableObject.CreateInstance<DamageEffect>();
            AbilityTestUtil.SetField(dmg, "_damage", damage);

            var ability = ScriptableObject.CreateInstance<Ability>();
            AbilityTestUtil.SetField(ability, "_targetingStrategy", self);
            AbilityTestUtil.SetField(ability, "_filterStrategies", new FilterStrategy[0]);
            AbilityTestUtil.SetField(ability, "_effectStrategies", new EffectStrategy[] { dmg });
            AbilityTestUtil.SetProp(ability, "ManaCost", manaCost);
            AbilityTestUtil.SetProp(ability, "CooldownTime", cooldown);
            return ability;
        }

        [Test]
        public void TryUse_ReturnsFalse_WhenResourceInsufficient_AndRunsNoEffect()
        {
            var go = new GameObject("caster");
            var user = go.AddComponent<AbilityUser>();
            go.AddComponent<StubResourcePool>();
            var health = go.AddComponent<Health>();

            var ability = BuildSelfDamageAbility(30f, 10f, 5f);

            Assert.IsFalse(user.TryUse(ability));
            Assert.AreEqual(100f, health.CurrentHealth, 1e-4f);

            Object.DestroyImmediate(go);
            Object.DestroyImmediate(ability);
        }

        [Test]
        public void TryUse_ReturnsFalse_WhenOnCooldown()
        {
            var go = new GameObject("caster");
            var user = go.AddComponent<AbilityUser>();
            var cooldowns = go.AddComponent<CooldownStore>();

            var ability = BuildSelfDamageAbility(30f, 0f, 5f);
            cooldowns.StartCooldown(ability, 5f);

            Assert.IsFalse(user.TryUse(ability));

            Object.DestroyImmediate(go);
            Object.DestroyImmediate(ability);
        }

        [Test]
        public void TryUse_RunsFullPipeline_SpendsResource_StartsCooldown_AndDamages()
        {
            var go = new GameObject("caster");
            var user = go.AddComponent<AbilityUser>();
            var cooldowns = go.AddComponent<CooldownStore>();
            var pool = go.AddComponent<ResourcePool>();
            AbilityTestUtil.SetField(pool, "_maxResource", 100f);
            var health = go.AddComponent<Health>();

            var ability = BuildSelfDamageAbility(30f, 10f, 5f);

            Ability used = null;
            user.OnAbilityUsed += a => used = a;

            Assert.IsTrue(user.TryUse(ability));
            Assert.AreEqual(70f, health.CurrentHealth, 1e-4f);
            Assert.AreEqual(90f, pool.Current, 1e-4f);
            Assert.Greater(cooldowns.GetTimeRemaining(ability), 0f);
            Assert.AreSame(ability, used);

            Object.DestroyImmediate(go);
            Object.DestroyImmediate(ability);
        }
    }
}
