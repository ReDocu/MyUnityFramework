namespace Framework.Inventory
{
    /// <summary>
    /// Value pair (item, count) for one inventory cell. From RPG-master's nested
    /// <c>Inventory.InventorySlot</c> struct; promoted to a top-level public struct so callers
    /// (and tests) can read/build slot contents directly.
    /// </summary>
    public struct InventorySlot
    {
        /// <summary>The item occupying this cell, or <c>null</c> when empty.</summary>
        public InventoryItem Item;

        /// <summary>How many of <see cref="Item"/> are stacked in this cell.</summary>
        public int Number;
    }
}
