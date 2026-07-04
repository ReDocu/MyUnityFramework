using Framework.Economy;
using UnityEngine;

namespace Framework.BuildingPlacement
{
    /// <summary>
    /// Readonly struct handed to every <see cref="IPlacementRule"/>: the candidate
    /// <see cref="WorldPoint"/>, the <see cref="Definition"/> being placed, and the resolved
    /// <see cref="Store"/> (may be null when no economy is present).
    /// <para>
    /// Generalizes urts-course's <c>CommandContext</c> (Commandable/Hit/Button/Owner), trimmed to
    /// exactly what placement validity needs so rules stay stateless and allocation-free.
    /// </para>
    /// </summary>
    public readonly struct PlacementContext
    {
        /// <summary>Candidate world position for the building (already grid-snapped if a snap is active).</summary>
        public readonly Vector3 WorldPoint;

        /// <summary>The building being placed; supplies overlap extents and cost.</summary>
        public readonly BuildingDefinitionSO Definition;

        /// <summary>The resolved resource store, or null when placement is not economy-gated.</summary>
        public readonly ResourceStore Store;

        public PlacementContext(Vector3 worldPoint, BuildingDefinitionSO definition, ResourceStore store)
        {
            WorldPoint = worldPoint;
            Definition = definition;
            Store = store;
        }
    }
}
