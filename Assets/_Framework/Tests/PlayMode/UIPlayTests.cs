using System;
using System.Collections;
using Framework.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Framework.Tests.PlayMode
{
    public class CounterModel : IObservableModel
    {
        public int Count;
        public event Action Changed;
        public void Increment() { Count++; Changed?.Invoke(); }
    }

    public class CounterPresenter : PresenterBase<CounterModel>
    {
        public int RefreshCount;
        public int LastSeen = int.MinValue;
        protected override void Refresh()
        {
            RefreshCount++;
            LastSeen = Model?.Count ?? -1;
        }
    }

    public class PresenterTests
    {
        [UnityTest]
        public IEnumerator Presenter_RefreshesOnBind_AndOnModelChange()
        {
            var go = new GameObject("presenter");
            var presenter = go.AddComponent<CounterPresenter>();
            yield return null; // OnEnable -> Refresh once with no model

            var model = new CounterModel { Count = 5 };
            presenter.Bind(model);
            Assert.AreEqual(5, presenter.LastSeen);

            int before = presenter.RefreshCount;
            model.Increment(); // fires Changed -> Refresh
            Assert.AreEqual(before + 1, presenter.RefreshCount);
            Assert.AreEqual(6, presenter.LastSeen);

            // After unbinding via disable, model changes no longer refresh.
            presenter.enabled = false;
            int afterDisable = presenter.RefreshCount;
            model.Increment();
            Assert.AreEqual(afterDisable, presenter.RefreshCount);

            UnityEngine.Object.DestroyImmediate(go);
        }
    }
}
