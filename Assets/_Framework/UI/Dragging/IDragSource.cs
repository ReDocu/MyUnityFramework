namespace Framework.UI.Dragging
{
    /// <summary>
    /// A component that a <see cref="DragItem{T}"/> can be dragged FROM. Ported from
    /// RPG-master's GameDev.tv drag-drop system (already fully generic).
    /// </summary>
    /// <typeparam name="T">The item type being dragged.</typeparam>
    public interface IDragSource<T> where T : class
    {
        /// <summary>The item currently in this source.</summary>
        T GetItem();

        /// <summary>How many items are in this source.</summary>
        int GetNumber();

        /// <summary>Remove a number of items (never more than <see cref="GetNumber"/>).</summary>
        void RemoveItems(int number);
    }
}
