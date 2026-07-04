namespace Framework.Inventory
{
    /// <summary>
    /// Lets a UI slot expose the item it currently holds so a tooltip trigger can read it.
    /// From RPG-master's GameDev.tv <c>IItemHolder</c>. Bridged to
    /// <see cref="Framework.UI.TooltipTrigger.SetContent(string)"/> rather than the example's
    /// bespoke <c>ItemTooltip</c>/<c>ItemTooltipSpawner</c> panel.
    /// </summary>
    public interface IItemHolder
    {
        /// <summary>The item currently displayed by this holder, or <c>null</c> if empty.</summary>
        InventoryItem GetItem();
    }
}
