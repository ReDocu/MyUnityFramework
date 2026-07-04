namespace Framework.BuildingPlacement
{
    /// <summary>
    /// One composable placement constraint. The <see cref="BuildingPlacer"/> evaluates a list of these
    /// and a point is placeable only when every rule is satisfied (an empty list ⇒ placeable).
    /// <para>
    /// Generalizes urts-course's <c>BuildingRestrictionSO</c> invoked through
    /// <c>BaseCommand.AllRestrictionsPass</c> over a rule array (BaseCommand.cs:35-36) and
    /// RealTimeStrategy's inline <c>CanPlaceBuilding</c> checks (RTSPlayer.cs:65-86). Modernized into a
    /// pure interface so overlap, affordability, grid-cell-free, navmesh and build-range become
    /// independent, testable rules rather than one hard-coded method.
    /// </para>
    /// </summary>
    public interface IPlacementRule
    {
        /// <summary>True when this rule permits placement in the given <paramref name="context"/>.</summary>
        bool IsSatisfied(in PlacementContext context);
    }
}
