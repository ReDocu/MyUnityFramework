namespace Framework.Core
{
    /// <summary>
    /// Marker interface for messages dispatched through <see cref="EventBus{T}"/>.
    /// Implement it on small <c>struct</c>s to keep event payloads allocation-free.
    /// </summary>
    public interface IEvent { }
}
