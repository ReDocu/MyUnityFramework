using System.Reflection;
using Framework.Combat;
using Newtonsoft.Json.Linq;
using NUnit.Framework;
using UnityEngine;

namespace Framework.Tests.EditMode
{
    public class HealthTests
    {
        private static Health NewHealth(float max = 100f)
        {
            var go = new GameObject("health");
            var health = go.AddComponent<Health>();
            if (!Mathf.Approximately(max, 100f))
                typeof(Health).GetField("_maxHealth", BindingFlags.Instance | BindingFlags.NonPublic)
                    .SetValue(health, max);
            return health;
        }

        [Test]
        public void TakeDamage_ReducesHealth_AndFiresOnDamaged()
        {
            var health = NewHealth();
            int damaged = 0;
            health.OnDamaged += _ => damaged++;

            health.TakeDamage(new DamageInfo(30f));

            Assert.AreEqual(70f, health.CurrentHealth, 1e-4f);
            Assert.AreEqual(1, damaged);
            Assert.IsFalse(health.IsDead);

            UnityEngine.Object.DestroyImmediate(health.gameObject);
        }

        [Test]
        public void LethalDamage_Kills_AndFiresOnDiedOnce()
        {
            var health = NewHealth();
            int died = 0;
            health.OnDied += _ => died++;

            health.TakeDamage(new DamageInfo(150f));
            Assert.IsTrue(health.IsDead);
            Assert.AreEqual(0f, health.CurrentHealth, 1e-4f);

            health.TakeDamage(new DamageInfo(10f)); // ignored once dead
            Assert.AreEqual(1, died);

            UnityEngine.Object.DestroyImmediate(health.gameObject);
        }

        [Test]
        public void Heal_ClampsToMax()
        {
            var health = NewHealth();
            health.TakeDamage(new DamageInfo(50f));
            health.Heal(100f);

            Assert.AreEqual(100f, health.CurrentHealth, 1e-4f);

            UnityEngine.Object.DestroyImmediate(health.gameObject);
        }

        [Test]
        public void Invulnerable_BlocksDamage()
        {
            var health = NewHealth();
            health.SetInvulnerable(true);

            health.TakeDamage(new DamageInfo(30f));

            Assert.AreEqual(100f, health.CurrentHealth, 1e-4f);

            UnityEngine.Object.DestroyImmediate(health.gameObject);
        }

        [Test]
        public void GetFraction_ReflectsRatio()
        {
            var health = NewHealth(200f);
            health.TakeDamage(new DamageInfo(50f));

            Assert.AreEqual(0.75f, health.GetFraction(), 1e-4f);

            UnityEngine.Object.DestroyImmediate(health.gameObject);
        }

        [Test]
        public void SaveState_RoundTripsCurrentHealth()
        {
            var health = NewHealth();
            health.TakeDamage(new DamageInfo(40f));
            JToken state = health.CaptureState();

            var restored = NewHealth();
            restored.RestoreState(state);

            Assert.AreEqual(60f, restored.CurrentHealth, 1e-4f);

            UnityEngine.Object.DestroyImmediate(health.gameObject);
            UnityEngine.Object.DestroyImmediate(restored.gameObject);
        }
    }
}
