using System.Collections;
using System.Reflection;
using Framework.Feedback;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Framework.Tests.PlayMode
{
    public class FeedbackPlayTests
    {
        private static void SetPrivate(object obj, string field, object value)
            => obj.GetType().GetField(field, BindingFlags.Instance | BindingFlags.NonPublic).SetValue(obj, value);

        [TearDown]
        public void TearDown() => Time.timeScale = 1f; // guard against a failed HitStop test

        [UnityTest]
        public IEnumerator Flash_TintsThenRestoresOriginalColor()
        {
            var go = new GameObject("flash");
            var renderer = go.AddComponent<SpriteRenderer>();
            renderer.color = Color.green;
            var flash = go.AddComponent<Flash>(); // Awake caches original (green)

            SetPrivate(flash, "_flashColor", Color.red);
            SetPrivate(flash, "_flashTime", 0.05f);
            SetPrivate(flash, "_useUnscaledTime", true);

            flash.StartFlash();
            Assert.IsTrue(flash.IsFlashing);
            Assert.AreEqual(Color.red, renderer.color);

            yield return new WaitForSecondsRealtime(0.15f);

            Assert.IsFalse(flash.IsFlashing);
            Assert.AreEqual(Color.green, renderer.color);

            UnityEngine.Object.DestroyImmediate(go);
        }

        [UnityTest]
        public IEnumerator Knockback_AppliesImpulse_AndFlagsState()
        {
            var go = new GameObject("knockback");
            var body = go.AddComponent<Rigidbody2D>();
            body.gravityScale = 0f;
            var knockback = go.AddComponent<Knockback>();

            int started = 0;
            knockback.OnKnockbackStart += () => started++;

            knockback.ApplyKnockback(Vector2.right, 5f);
            Assert.IsTrue(knockback.IsKnockedBack);
            Assert.AreEqual(1, started);

            yield return new WaitForFixedUpdate();
            yield return new WaitForFixedUpdate();

            Assert.Greater(body.linearVelocity.sqrMagnitude, 0f);

            UnityEngine.Object.DestroyImmediate(go);
        }

        [UnityTest]
        public IEnumerator HitStop_FreezesTimeScale_ThenRestores()
        {
            Assert.AreEqual(1f, Time.timeScale, 1e-4f);

            HitStop.Stop(0.1f, 0f);
            Assert.IsTrue(HitStop.IsStopped);
            Assert.AreEqual(0f, Time.timeScale, 1e-4f);

            yield return new WaitForSecondsRealtime(0.25f);

            Assert.IsFalse(HitStop.IsStopped);
            Assert.AreEqual(1f, Time.timeScale, 1e-4f);
        }
    }
}
