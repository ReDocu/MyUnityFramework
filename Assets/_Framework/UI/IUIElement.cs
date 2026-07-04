namespace Framework.UI
{
    /// <summary>
    /// Contract for a reusable UI widget that can be enabled to represent an item (and optionally
    /// a context and/or a callback) or disabled. Ported verbatim in shape from urts' generic
    /// <c>IUIElement</c> overloads.
    /// </summary>
    public interface IUIElement<in T>
    {
        void EnableFor(T item);
        void Disable();
    }

    public interface IUIElement<in T1, in T2>
    {
        void EnableFor(T1 item, T2 callback);
        void Disable();
    }

    public interface IUIElement<in T1, in T2, in T3>
    {
        void EnableFor(T1 item, T2 context, T3 callback);
        void Disable();
    }
}
