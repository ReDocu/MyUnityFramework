using System.Collections;
using System.Reflection;
using Framework.Abilities;
using Framework.Combat;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Framework.Tests.PlayMode
{
    // ---- Shared reflection helpers + doubles --------------------------------

    internal static class PlayAbilityTestUtil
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

    /// <summary>Aim provider that never confirms or cancels — keeps async targeting spinning.</summary>
    internal class StubAimProvider : MonoBehaviour, IAbilityAimProvider
    {
        public Ray AimRay => new Ray(Vector3.zero, Vector3.forward);
        public bool ConfirmPressed => false;
        public bool CancelPressed => false;
    }

    public class AbilitiesPlayTests
    {
        [UnityTest]
        public IEnumerator CooldownStore_Update_RemovesEntry_AndFiresEndedOnce()
        {
            var go = new GameObject("cd");
            var store = go.AddComponent<CooldownStore>();
            var ability = ScriptableObject.CreateInstance<Ability>();

            int ended = 0;
            store.OnCooldownEnded += a => { if (a == ability) ended++; };
            store.StartCooldown(ability, 0.05f);

            float timeout = 2f;
            while (store.GetTimeRemaining(ability) > 0f && timeout > 0f)
            {
                timeout -= Time.deltaTime;
                yield return null;
            }

            Assert.AreEqual(0f, store.GetTimeRemaining(ability), 1e-4f);
            Assert.AreEqual(1, ended, "OnCooldownEnded should fire exactly once.");

            Object.DestroyImmediate(go);
            Object.DestroyImmediate(ability);
        }

        [UnityTest]
        public IEnumerator ResourcePool_Regens_AndClampsAtMax()
        {
            var go = new GameObject("res");
            var pool = go.AddComponent<ResourcePool>();
            PlayAbilityTestUtil.SetField(pool, "_maxResource", 100f);
            PlayAbilityTestUtil.SetField(pool, "_regenPerSecond", 200f);
            yield return null; // Awake initializes to full

            Assert.IsTrue(pool.TrySpend(50f));
            float afterSpend = pool.Current;
            Assert.Less(afterSpend, 100f);

            bool changed = false;
            pool.OnChanged += (_, __) => changed = true;

            float elapsed = 0f;
            while (elapsed < 0.3f)
            {
                elapsed += Time.deltaTime;
                yield return null;
            }

            Assert.Greater(pool.Current, afterSpend, "Resource should regenerate over time.");
            Assert.LessOrEqual(pool.Current, 100f + 1e-3f, "Regen must clamp at Max.");
            Assert.IsTrue(changed, "OnChanged should fire during regen.");

            Object.DestroyImmediate(go);
        }

        [UnityTest]
        public IEnumerator AbilityUser_TryUse_RunsPipeline_AndFiresOnUsed()
        {
            var go = new GameObject("caster");
            var user = go.AddComponent<AbilityUser>();
            go.AddComponent<CooldownStore>();
            var pool = go.AddComponent<ResourcePool>();
            PlayAbilityTestUtil.SetField(pool, "_maxResource", 100f);
            var health = go.AddComponent<Health>();
            yield return null; // let the play lifecycle resolve/initialize

            var self = ScriptableObject.CreateInstance<SelfTargeting>();
            var dmg = ScriptableObject.CreateInstance<DamageEffect>();
            PlayAbilityTestUtil.SetField(dmg, "_damage", 25f);
            var ability = ScriptableObject.CreateInstance<Ability>();
            PlayAbilityTestUtil.SetField(ability, "_targetingStrategy", self);
            PlayAbilityTestUtil.SetField(ability, "_effectStrategies", new EffectStrategy[] { dmg });
            PlayAbilityTestUtil.SetProp(ability, "ManaCost", 10f);
            PlayAbilityTestUtil.SetProp(ability, "CooldownTime", 1f);

            Ability used = null;
            user.OnAbilityUsed += a => used = a;

            Assert.IsTrue(user.TryUse(ability));
            Assert.AreEqual(75f, health.CurrentHealth, 1e-3f);
            Assert.AreEqual(90f, pool.Current, 1e-3f);
            Assert.AreSame(ability, used);

            Object.DestroyImmediate(go);
            Object.DestroyImmediate(self);
            Object.DestroyImmediate(dmg);
            Object.DestroyImmediate(ability);
        }

        [UnityTest]
        public IEnumerator DelayComposite_RunsChild_AfterDelay()
        {
            var go = new GameObject("caster");
            var user = go.AddComponent<AbilityUser>();
            var health = go.AddComponent<Health>();
            yield return null;

            var dmg = ScriptableObject.CreateInstance<DamageEffect>();
            PlayAbilityTestUtil.SetField(dmg, "_damage", 20f);
            var composite = ScriptableObject.CreateInstance<DelayCompositeEffect>();
            PlayAbilityTestUtil.SetField(composite, "_delay", 0.05f);
            PlayAbilityTestUtil.SetField(composite, "_delayedEffects", new EffectStrategy[] { dmg });

            var data = new AbilityData(user) { Targets = new[] { go } };
            composite.StartEffect(data, () => { });

            Assert.AreEqual(100f, health.CurrentHealth, 1e-3f, "Child must not run before the delay.");

            float elapsed = 0f;
            while (elapsed < 0.25f)
            {
                elapsed += Time.deltaTime;
                yield return null;
            }

            Assert.AreEqual(80f, health.CurrentHealth, 1e-3f, "Child effect should run after the delay.");

            Object.DestroyImmediate(go);
            Object.DestroyImmediate(dmg);
            Object.DestroyImmediate(composite);
        }

        [UnityTest]
        public IEnumerator DelayComposite_AbortsChild_WhenCancelled()
        {
            var go = new GameObject("caster");
            var user = go.AddComponent<AbilityUser>();
            var health = go.AddComponent<Health>();
            yield return null;

            var dmg = ScriptableObject.CreateInstance<DamageEffect>();
            PlayAbilityTestUtil.SetField(dmg, "_damage", 20f);
            var composite = ScriptableObject.CreateInstance<DelayCompositeEffect>();
            PlayAbilityTestUtil.SetField(composite, "_delay", 0.05f);
            PlayAbilityTestUtil.SetField(composite, "_delayedEffects", new EffectStrategy[] { dmg });
            PlayAbilityTestUtil.SetField(composite, "_abortIfCancelled", true);

            var data = new AbilityData(user) { Targets = new[] { go } };
            composite.StartEffect(data, () => { });
            data.Cancel();

            float elapsed = 0f;
            while (elapsed < 0.25f)
            {
                elapsed += Time.deltaTime;
                yield return null;
            }

            Assert.AreEqual(100f, health.CurrentHealth, 1e-3f, "Cancelled child must not run.");

            Object.DestroyImmediate(go);
            Object.DestroyImmediate(dmg);
            Object.DestroyImmediate(composite);
        }

        [UnityTest]
        public IEnumerator PointTargeting_Cancellation_AbortsCast_AndSkipsEffects()
        {
            var go = new GameObject("caster");
            var user = go.AddComponent<AbilityUser>();
            go.AddComponent<CooldownStore>();
            var pool = go.AddComponent<ResourcePool>();
            PlayAbilityTestUtil.SetField(pool, "_maxResource", 100f);
            var health = go.AddComponent<Health>();
            go.AddComponent<StubAimProvider>();
            yield return null;

            var point = ScriptableObject.CreateInstance<PointTargeting>();
            var dmg = ScriptableObject.CreateInstance<DamageEffect>();
            PlayAbilityTestUtil.SetField(dmg, "_damage", 30f);
            var ability = ScriptableObject.CreateInstance<Ability>();
            PlayAbilityTestUtil.SetField(ability, "_targetingStrategy", point);
            PlayAbilityTestUtil.SetField(ability, "_effectStrategies", new EffectStrategy[] { dmg });

            Assert.IsTrue(user.TryUse(ability), "Targeting should start.");
            yield return null;
            yield return null;

            AbilityData cast = user.CurrentCast;
            Assert.IsNotNull(cast, "Cast should be in flight while targeting.");
            Assert.AreEqual(100f, health.CurrentHealth, 1e-3f, "No effect before targeting confirms.");

            user.CancelCurrent();
            yield return null;
            yield return null;

            Assert.IsTrue(cast.IsCancelled, "The original cast should be cancelled.");
            Assert.AreEqual(100f, health.CurrentHealth, 1e-3f, "Cancelled cast must apply no effects.");
            Assert.AreEqual(100f, pool.Current, 1e-3f, "Cancelled cast must not spend resource.");

            Object.DestroyImmediate(go);
            Object.DestroyImmediate(point);
            Object.DestroyImmediate(dmg);
            Object.DestroyImmediate(ability);
        }

        [UnityTest]
        public IEnumerator SpawnPrefabAtTarget_SpawnsThenDestroysAfterDelay()
        {
            var go = new GameObject("caster");
            var user = go.AddComponent<AbilityUser>();
            yield return null;

            var prefab = new GameObject("AbilitiesSpawnProbe").transform;
            var effect = ScriptableObject.CreateInstance<SpawnPrefabAtTargetEffect>();
            PlayAbilityTestUtil.SetField(effect, "_prefabToSpawn", prefab);
            PlayAbilityTestUtil.SetField(effect, "_destroyDelay", 0.05f);

            var data = new AbilityData(user) { TargetedPoint = new Vector3(1f, 2f, 3f) };
            effect.StartEffect(data, () => { });
            yield return null;

            var clone = GameObject.Find("AbilitiesSpawnProbe(Clone)");
            Assert.IsNotNull(clone, "Prefab should be instantiated at the targeted point.");
            Assert.AreEqual(new Vector3(1f, 2f, 3f), clone.transform.position);

            float elapsed = 0f;
            while (elapsed < 0.25f)
            {
                elapsed += Time.deltaTime;
                yield return null;
            }

            Assert.IsNull(GameObject.Find("AbilitiesSpawnProbe(Clone)"), "Instance should self-destruct after the delay.");

            Object.DestroyImmediate(go);
            Object.DestroyImmediate(prefab.gameObject);
            Object.DestroyImmediate(effect);
        }

        [UnityTest]
        public IEnumerator TriggerAnimation_RaisesOnAnimationTriggered()
        {
            var go = new GameObject("caster");
            var user = go.AddComponent<AbilityUser>();
            yield return null;

            string received = null;
            user.OnAnimationTriggered += t => received = t;

            var effect = ScriptableObject.CreateInstance<TriggerAnimationEffect>();
            PlayAbilityTestUtil.SetField(effect, "_animationTrigger", "Cast");

            var data = new AbilityData(user);
            effect.StartEffect(data, () => { });

            Assert.AreEqual("Cast", received, "The trigger string should be delivered via the instance event.");

            Object.DestroyImmediate(go);
            Object.DestroyImmediate(effect);
        }
    }
}
