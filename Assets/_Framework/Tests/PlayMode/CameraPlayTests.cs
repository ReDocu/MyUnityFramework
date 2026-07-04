using System.Collections;
using System.Reflection;
using Framework.Camera;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Framework.Tests.PlayMode
{
    public class CameraPlayTests
    {
        private static void SetPrivate(object obj, string field, object value)
            => obj.GetType().GetField(field, BindingFlags.Instance | BindingFlags.NonPublic).SetValue(obj, value);

        [UnityTest]
        public IEnumerator ScreenShake_Shakes_ThenRestoresRestPose()
        {
            var go = new GameObject("shake");
            var rest = new Vector3(1f, 2f, 3f);
            go.transform.localPosition = rest;
            var shake = go.AddComponent<ScreenShake>();

            shake.Shake(0.5f, 20f, 0.1f);
            Assert.IsTrue(shake.IsShaking);

            yield return new WaitForSecondsRealtime(0.25f);

            Assert.IsFalse(shake.IsShaking);
            Assert.AreEqual(rest, go.transform.localPosition);

            UnityEngine.Object.DestroyImmediate(go);
        }

        [UnityTest]
        public IEnumerator ScreenShake_Stop_RestoresImmediately()
        {
            var go = new GameObject("shake");
            go.transform.localPosition = Vector3.zero;
            var shake = go.AddComponent<ScreenShake>();

            shake.Shake(1f, 20f, 5f);
            yield return null; // one LateUpdate applies an offset

            shake.StopShake();
            Assert.IsFalse(shake.IsShaking);
            Assert.AreEqual(Vector3.zero, go.transform.localPosition);

            UnityEngine.Object.DestroyImmediate(go);
        }

        [UnityTest]
        public IEnumerator SimpleFollowCamera_SnapsToTargetPlusOffset()
        {
            var camGo = new GameObject("cam");
            var follow = camGo.AddComponent<SimpleFollowCamera>();
            SetPrivate(follow, "_offset", new Vector3(0f, 5f, -10f));
            SetPrivate(follow, "_smoothTime", 0f);
            SetPrivate(follow, "_lookAtTarget", false);

            var target = new GameObject("target");
            target.transform.position = new Vector3(10f, 0f, 0f);
            follow.Target = target.transform;

            yield return null;
            yield return null;

            Assert.AreEqual(new Vector3(10f, 5f, -10f), camGo.transform.position);

            UnityEngine.Object.DestroyImmediate(camGo);
            UnityEngine.Object.DestroyImmediate(target);
        }
    }
}
