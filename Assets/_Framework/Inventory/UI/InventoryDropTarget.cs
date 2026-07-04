using Framework.UI.Dragging;
using UnityEngine;

namespace Framework.Inventory.UI
{
    /// <summary>
    /// Root-canvas drop target that drops items into the world. From RPG-master's GameDev.tv
    /// <c>InventoryDropTarget</c>: implements <see cref="Framework.UI.Dragging.IDragDestination{T}"/>
    /// of <see cref="InventoryItem"/> and forwards drops to an <see cref="ItemDropper"/>. Must sit
    /// on the Canvas GameObject, because <see cref="Framework.UI.Dragging.DragItem{T}"/> resolves the
    /// canvas-level destination for empty-space drops; on a child object those drops silently no-op.
    /// </summary>
    public class InventoryDropTarget : MonoBehaviour, IDragDestination<InventoryItem>
    {
        [Tooltip("Optional explicit dropper; falls back to the scene's first ItemDropper.")]
        [SerializeField] private ItemDropper _dropper;

        /// <summary>The world accepts any number of items.</summary>
        public int MaxAcceptable(InventoryItem item) => int.MaxValue;

        /// <summary>Drop the items into the world via the resolved <see cref="ItemDropper"/>.</summary>
        public void AddItems(InventoryItem item, int number)
        {
            ItemDropper dropper = _dropper != null ? _dropper : FindAnyObjectByType<ItemDropper>();
            if (dropper != null) dropper.DropItem(item, number);
        }
    }
}
