namespace Framework.Inventory
{
    /// <summary>
    /// Store/shop hook (interface only) that can skim items before they reach inventory slots.
    /// Lifted from RPG-master's GameDev.tv <c>IItemStore</c>. <see cref="Inventory.AddToFirstEmptySlot"/>
    /// iterates <c>GetComponents&lt;IItemStore&gt;()</c> and subtracts what each store accepts before
    /// the remainder lands in slots. Concrete shops / action-bars implement this in game code, not
    /// in this module.
    /// </summary>
    public interface IItemStore
    {
        /// <summary>Accept up to <paramref name="number"/> of <paramref name="item"/>; returns the number consumed.</summary>
        int AddItems(InventoryItem item, int number);
    }
}
