using System.Reflection;
using Framework.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;

namespace Framework.Tests.EditMode
{
    public class ProgressBarTests
    {
        [Test]
        public void SetProgress_ClampsValue_AndDrivesFillAmount()
        {
            var go = new GameObject("bar");
            var image = go.AddComponent<Image>();
            var bar = go.AddComponent<ProgressBar>();
            typeof(ProgressBar).GetField("_fillImage", BindingFlags.Instance | BindingFlags.NonPublic)
                .SetValue(bar, image);

            bar.SetProgress(0.5f);
            Assert.AreEqual(0.5f, bar.Value, 1e-4f);
            Assert.AreEqual(0.5f, image.fillAmount, 1e-4f);

            bar.SetProgress(30f, 60f);
            Assert.AreEqual(0.5f, bar.Value, 1e-4f);

            bar.SetProgress(2f); // over 1 -> clamped
            Assert.AreEqual(1f, bar.Value, 1e-4f);

            bar.SetProgress(10f, 0f); // divide-by-zero guard -> 0
            Assert.AreEqual(0f, bar.Value, 1e-4f);

            UnityEngine.Object.DestroyImmediate(go);
        }
    }

    public class TooltipTests
    {
        [Test]
        public void ShowAndHide_ToggleActiveState()
        {
            var go = new GameObject("tooltip");
            var tooltip = go.AddComponent<Tooltip>();

            tooltip.Hide();
            Assert.IsFalse(go.activeSelf);

            tooltip.Show();
            Assert.IsTrue(go.activeSelf);

            UnityEngine.Object.DestroyImmediate(go);
        }
    }
}
