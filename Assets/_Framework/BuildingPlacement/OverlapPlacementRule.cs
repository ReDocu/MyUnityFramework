using UnityEngine;

namespace Framework.BuildingPlacement
{
    /// <summary>
    /// Built-in overlap validity: a box (or sphere) of the definition's HALF-<see cref="BuildingDefinitionSO.OverlapExtents"/>
    /// is tested at the candidate point against a blocking <see cref="LayerMask"/> — placement is denied
    /// when anything is inside. This is the required "does something already occupy this footprint" check.
    /// <para>
    /// Ports RealTimeStrategy's <c>Physics.CheckBox(point + center, size/2, ..., buildingBlockLayer)</c>
    /// (RTSPlayer.cs:67-71) and urts-course's <c>OverlapBoxNonAlloc</c> (BuildingRestrictionSO.cs:24-29).
    /// Modernized into a standalone, reusable <see cref="IPlacementRule"/> that lazily allocates its
    /// NonAlloc <see cref="Collider"/> buffer (the <c>_buffer ??= new Collider[1]</c> idiom, since
    /// reference-type field initializers are unreliable for editor-added objects).
    /// </para>
    /// </summary>
    public sealed class OverlapPlacementRule : IPlacementRule
    {
        /// <summary>Shape used for the overlap query.</summary>
        public enum OverlapStyle { Box, Sphere }

        private readonly LayerMask _blockingLayers;
        private readonly OverlapStyle _style;

        // Lazily created — reference-type field initializers are unreliable for objects whose managed
        // constructor may not run (mirrors DamageDealer.cs:19-21). We only need "is anything there?",
        // so a single-slot buffer is enough.
        private Collider[] _buffer;
        private Collider[] Buffer => _buffer ??= new Collider[1];

        public OverlapPlacementRule(LayerMask blockingLayers, OverlapStyle style = OverlapStyle.Box)
        {
            _blockingLayers = blockingLayers;
            _style = style;
        }

        public bool IsSatisfied(in PlacementContext context)
        {
            var definition = context.Definition;
            if (definition == null) return true;

            Vector3 half = definition.OverlapExtents; // already HALF-extents per convention
            int count;
            if (_style == OverlapStyle.Box)
            {
                count = Physics.OverlapBoxNonAlloc(
                    context.WorldPoint, half, Buffer, Quaternion.identity, _blockingLayers);
            }
            else
            {
                float radius = Mathf.Max(half.x, half.y, half.z);
                count = Physics.OverlapSphereNonAlloc(
                    context.WorldPoint, radius, Buffer, _blockingLayers);
            }

            // Placeable when nothing blocking overlaps the footprint.
            return count == 0;
        }
    }
}
