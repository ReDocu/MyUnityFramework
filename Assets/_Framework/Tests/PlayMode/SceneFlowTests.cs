using System.Collections;
using Framework.SceneFlow;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Framework.Tests.PlayMode
{
    public class SceneFlowTests
    {
        [TearDown]
        public void TearDown()
        {
            if (Fader.HasInstance)
                UnityEngine.Object.DestroyImmediate(Fader.Instance.gameObject);
        }

        [UnityTest]
        public IEnumerator Fader_SetOpaqueAndClear_DriveCanvasGroupAlpha()
        {
            var canvasGroup = Fader.Instance.GetComponent<CanvasGroup>();
            Assert.IsNotNull(canvasGroup, "Fader requires a CanvasGroup (auto-added).");

            Fader.Instance.SetOpaque();
            Assert.AreEqual(1f, canvasGroup.alpha, 1e-3f);

            Fader.Instance.SetClear();
            Assert.AreEqual(0f, canvasGroup.alpha, 1e-3f);
            yield return null;
        }

        [UnityTest]
        public IEnumerator Fader_Fade_AnimatesAlphaToTarget()
        {
            var canvasGroup = Fader.Instance.GetComponent<CanvasGroup>();
            Fader.Instance.SetOpaque();

            yield return Fader.Instance.Fade(0f, 0.05f);

            Assert.AreEqual(0f, canvasGroup.alpha, 1e-2f);
        }
    }
}
