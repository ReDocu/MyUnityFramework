using System;

namespace Framework.UI
{
    /// <summary>
    /// A model that notifies when its state changes, so a <see cref="PresenterBase{TModel}"/> can
    /// refresh its view. Generalizes the per-model change events the corpus hand-rolled
    /// (<c>onHealthChange</c>, <c>onExperienceChange</c>) into one contract.
    /// </summary>
    public interface IObservableModel
    {
        event Action Changed;
    }
}
