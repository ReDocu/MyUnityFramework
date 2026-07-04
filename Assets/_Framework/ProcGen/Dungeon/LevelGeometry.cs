using UnityEngine;

namespace Framework.ProcGen.Dungeon
{
    /// <summary>
    /// The dungeon's grid→world convention for cell-centered content:
    /// <c>world = (grid − 1) · scale</c>, matching the original corpus' placement.
    /// Lives in one place so builders and spawners cannot drift apart.
    /// </summary>
    public static class LevelGeometry
    {
        public static Vector3 GridToWorld(Vector2 gridPosition, float scale)
            => new((gridPosition.x - 1f) * scale, 0f, (gridPosition.y - 1f) * scale);
    }
}
