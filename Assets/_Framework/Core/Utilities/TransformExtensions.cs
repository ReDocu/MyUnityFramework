using UnityEngine;

namespace Framework.Core
{
    /// <summary>Common transform helpers reused across the example corpus.</summary>
    public static class TransformExtensions
    {
        /// <summary>Destroy all child GameObjects (runtime-safe).</summary>
        public static void DestroyChildren(this Transform transform)
        {
            for (int i = transform.childCount - 1; i >= 0; i--)
                Object.Destroy(transform.GetChild(i).gameObject);
        }

        /// <summary>Immediately destroy all children (safe to call in edit mode / tools).</summary>
        public static void DestroyChildrenImmediate(this Transform transform)
        {
            for (int i = transform.childCount - 1; i >= 0; i--)
                Object.DestroyImmediate(transform.GetChild(i).gameObject);
        }

        /// <summary>Reset local position, rotation and scale to identity.</summary>
        public static void ResetLocal(this Transform transform)
        {
            transform.localPosition = Vector3.zero;
            transform.localRotation = Quaternion.identity;
            transform.localScale = Vector3.one;
        }

        /// <summary>Set only the specified world-position components, leaving others intact.</summary>
        public static void SetPosition(this Transform transform, float? x = null, float? y = null, float? z = null)
        {
            Vector3 p = transform.position;
            transform.position = new Vector3(x ?? p.x, y ?? p.y, z ?? p.z);
        }
    }
}
