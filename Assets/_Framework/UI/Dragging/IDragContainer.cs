namespace Framework.UI.Dragging
{
    /// <summary>
    /// Acts as both source and destination, so dragging between two containers can swap items.
    /// Ported from RPG-master's GameDev.tv drag-drop system.
    /// </summary>
    /// <typeparam name="T">The item type being dragged.</typeparam>
    public interface IDragContainer<T> : IDragDestination<T>, IDragSource<T> where T : class
    {
    }
}
