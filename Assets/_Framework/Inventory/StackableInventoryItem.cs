using UnityEngine;

namespace Framework.Inventory
{
    /// <summary>
    /// Concrete inventory item whose instances stack in a single slot. Replaces RPG-master's
    /// GameDev.tv <c>[SerializeField] bool stackable</c> flag with a subclass overriding
    /// <see cref="InventoryItem.IsStackable"/> to <c>true</c>, so
    /// <see cref="Inventory"/> groups them by shared SO reference (stacking is by
    /// <c>ReferenceEquals</c>, so every stackable item must be a single shared asset).
    /// </summary>
    [CreateAssetMenu(menuName = "Framework/Inventory/Stackable Item", fileName = "StackableItem")]
    public class StackableInventoryItem : InventoryItem
    {
        /// <inheritdoc/>
        public override bool IsStackable => true;
    }
}
