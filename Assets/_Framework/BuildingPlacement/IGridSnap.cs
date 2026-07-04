using UnityEngine;

namespace Framework.BuildingPlacement
{
    /// <summary>
    /// Optional seam that lets the ghost lock to grid cell centers and reject already-occupied cells,
    /// WITHOUT a hard dependency on Framework.Grid. A concrete adapter wrapping
    /// <c>GridSystem.WorldToGrid</c>/<c>GridToWorld</c> (GridSystem.cs:47-48) ships in the sample, so the
    /// placement assembly references only Core + Economy + UI/TMP/Input.
    /// <para>
    /// New capability — neither corpus example snaps; both place freely at the raw raycast point
    /// (BuildingButton.cs:68-84, PlayerInput.cs:117-141). Kept as an interface here so grid snapping is a
    /// pluggable extension rather than a baked-in requirement.
    /// </para>
    /// </summary>
    public interface IGridSnap
    {
        /// <summary>Snap a raw world point to the nearest grid cell center.</summary>
        Vector3 Snap(Vector3 world);

        /// <summary>True when the cell containing <paramref name="world"/> is free to build on.</summary>
        bool IsCellFree(Vector3 world);
    }
}
