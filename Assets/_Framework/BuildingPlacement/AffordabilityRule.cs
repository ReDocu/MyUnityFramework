namespace Framework.BuildingPlacement
{
    /// <summary>
    /// Built-in rule that permits placement only when the resolved store can afford the definition's
    /// <see cref="BuildingDefinitionSO.Cost"/>. A null store (or null definition) is treated as
    /// unconstrained, so placement stays placeable when no economy is wired up.
    /// <para>
    /// Replaces RealTimeStrategy's <c>player.GetResources() &lt; building.GetPrice()</c>
    /// (BuildingButton.cs:46) and urts-course's <c>HasEnoughSupplies</c> reading the static
    /// <c>Supplies</c> dictionary (BuildBuildingCommand.cs:52-56). Modernized to be currency-agnostic —
    /// it defers entirely to <see cref="Framework.Economy.ResourceStore.CanAfford(in Framework.Economy.ResourceCost)"/>,
    /// bridging the Economy module into placement without a hard component reference.
    /// </para>
    /// </summary>
    public sealed class AffordabilityRule : IPlacementRule
    {
        public bool IsSatisfied(in PlacementContext context)
            => context.Store == null
               || context.Definition == null
               || context.Store.CanAfford(context.Definition.Cost);
    }
}
