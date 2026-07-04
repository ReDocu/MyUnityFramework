using UnityEngine;

namespace Framework.BuildingPlacement
{
    /// <summary>
    /// Pure snap/extent math with no Unity-physics or Grid dependency, so the whole grid-snap and
    /// half-extent convention is EditMode-testable without a play loop.
    /// <para>
    /// <see cref="SnapToCell"/> mirrors the square world↔grid rounding of Framework.Grid's
    /// <c>GridSystem.GridToWorld</c>/<c>WorldToGrid</c> (GridSystem.cs:47-48) on the XZ plane, and
    /// <see cref="HalfExtents"/> guards the <c>Physics.CheckBox</c> half-extent convention that both
    /// corpus examples applied inconsistently (RTSPlayer.cs:69 halves; BuildingRestrictionSO.cs:27 does not).
    /// </para>
    /// </summary>
    public static class PlacementMath
    {
        /// <summary>
        /// Round a world point to the nearest cell center of a square XZ grid defined by
        /// <paramref name="cellSize"/> and <paramref name="origin"/>. The Y component is preserved
        /// (buildings sit on terrain height). A non-positive cell size returns the point unchanged.
        /// </summary>
        public static Vector3 SnapToCell(Vector3 world, float cellSize, Vector3 origin)
        {
            if (cellSize <= 0f) return world;

            float x = Mathf.Round((world.x - origin.x) / cellSize) * cellSize + origin.x;
            float z = Mathf.Round((world.z - origin.z) / cellSize) * cellSize + origin.z;
            return new Vector3(x, world.y, z);
        }

        /// <summary>Half of a full box size — the value <c>Physics.CheckBox</c>/<c>OverlapBox</c> expect.</summary>
        public static Vector3 HalfExtents(Vector3 fullSize) => fullSize * 0.5f;
    }
}
