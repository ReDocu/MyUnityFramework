using UnityEngine;

namespace Framework.ProcGen
{
    /// <summary>
    /// RectInt helpers used by the dungeon layout generator. Lifted from
    /// unity-procedural-level-generation's <c>RectIntExtension</c>; modernized to compare
    /// min/max edges directly — the original tested the exclusive max corner with
    /// <c>Contains(Vector2Int)</c>, wrongly rejecting rects flush with the container's edge.
    /// </summary>
    public static class RectIntExtensions
    {
        /// <summary>True if <paramref name="other"/> lies completely inside <paramref name="rect"/>.</summary>
        public static bool Contains(this RectInt rect, RectInt other)
        {
            return other.xMin >= rect.xMin && other.yMin >= rect.yMin &&
                   other.xMax <= rect.xMax && other.yMax <= rect.yMax;
        }
    }
}
