namespace Framework.UI.Dragging
{
    /// <summary>
    /// A component that a <see cref="DragItem{T}"/> can be dropped ONTO. Ported from
    /// RPG-master's GameDev.tv drag-drop system.
    /// </summary>
    /// <typeparam name="T">The item type being dragged.</typeparam>
    public interface IDragDestination<T> where T : class
    {
        /// <summary>How many of <paramref name="item"/> can be accepted (int.MaxValue if unlimited).</summary>
        int MaxAcceptable(T item);

        /// <summary>Add items here, updating data and UI.</summary>
        void AddItems(T item, int number);
    }
}
