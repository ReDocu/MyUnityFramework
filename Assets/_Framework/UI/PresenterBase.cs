using UnityEngine;

namespace Framework.UI
{
    /// <summary>
    /// Base for MVP presenters: holds a model, (re)subscribes to it while enabled, and refreshes
    /// the view on change. Generalized from the corpus' <c>HealthPresenter</c>/<c>LevelPresenter</c>
    /// (which subscribed in <c>Start</c> and never unsubscribed); this uses <c>OnEnable</c>/
    /// <c>OnDisable</c> for correct lifecycle and adds runtime <see cref="Bind"/> for pooled UI.
    /// </summary>
    /// <typeparam name="TModel">The model type; implement <see cref="IObservableModel"/> for auto-refresh.</typeparam>
    public abstract class PresenterBase<TModel> : MonoBehaviour where TModel : class
    {
        [SerializeField] protected TModel model;

        public TModel Model => model;

        protected virtual void OnEnable()
        {
            Subscribe();
            Refresh();
        }

        protected virtual void OnDisable() => Unsubscribe();

        /// <summary>Swap the model at runtime (e.g. when reusing a pooled UI element).</summary>
        public void Bind(TModel newModel)
        {
            if (isActiveAndEnabled) Unsubscribe();
            model = newModel;
            if (isActiveAndEnabled)
            {
                Subscribe();
                Refresh();
            }
        }

        private void Subscribe()
        {
            if (model is IObservableModel observable) observable.Changed += Refresh;
        }

        private void Unsubscribe()
        {
            if (model is IObservableModel observable) observable.Changed -= Refresh;
        }

        /// <summary>Push the model's current state into the view.</summary>
        protected abstract void Refresh();
    }
}
