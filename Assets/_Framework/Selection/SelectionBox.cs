using System.Collections.Generic;
using UnityEngine;

namespace Framework.Selection
{
    /// <summary>
    /// Pure, allocation-light screen-space marquee math — the unit-testable core the framework
    /// isolates out of input code. Normalizes two drag corners into a <see cref="Rect"/> and tests
    /// screen-point containment, replacing RealTimeStrategy-master's inlined min/max + four float
    /// compares and urts' fragile 3D-Bounds-from-RectTransform approach. No Camera, no MonoBehaviour,
    /// no play loop — exercised entirely in EditMode. Uses Unity's <see cref="Rect.Contains(Vector2)"/>
    /// (inclusive-min / exclusive-max), pinning down the containment rule the corpus left ambiguous.
    /// </summary>
    public static class SelectionBox
    {
        /// <summary>Normalize two drag corners (in any direction) into a positive-extent <see cref="Rect"/>.</summary>
        public static Rect FromCorners(Vector2 a, Vector2 b)
        {
            float xMin = Mathf.Min(a.x, b.x);
            float yMin = Mathf.Min(a.y, b.y);
            float width = Mathf.Abs(a.x - b.x);
            float height = Mathf.Abs(a.y - b.y);
            return new Rect(xMin, yMin, width, height);
        }

        /// <summary>Inclusive-min / exclusive-max screen-point containment test.</summary>
        public static bool Contains(in Rect rect, Vector2 screenPoint) => rect.Contains(screenPoint);

        /// <summary>
        /// Fill <paramref name="results"/> with the indices of <paramref name="screenPoints"/> inside
        /// <paramref name="rect"/>. Clears <paramref name="results"/> first and allocates nothing.
        /// </summary>
        public static void GetContained(in Rect rect, IReadOnlyList<Vector2> screenPoints, List<int> results)
        {
            if (results == null) return;
            results.Clear();
            if (screenPoints == null) return;
            for (int i = 0; i < screenPoints.Count; i++)
                if (rect.Contains(screenPoints[i]))
                    results.Add(i);
        }
    }
}
