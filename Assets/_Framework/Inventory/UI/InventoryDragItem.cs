using Framework.UI.Dragging;

namespace Framework.Inventory.UI
{
    /// <summary>
    /// Concrete draggable inventory icon. A trivial type-binding subclass, exactly as RPG-master's
    /// GameDev.tv <c>InventoryDragItem</c>, but pointing at the framework's
    /// <see cref="Framework.UI.Dragging.DragItem{T}"/> (which was itself ported from this same drag
    /// system) so no parallel drag implementation exists.
    /// </summary>
    public class InventoryDragItem : DragItem<InventoryItem>
    {
    }
}
