using UnityEngine;

namespace Framework.ProcGen.Dungeon
{
    /// <summary>
    /// Presentation seam for decorator rules: rules compute *where* in grid space a prop
    /// belongs; the spawner owns instantiation, grid→world conversion and prop variation.
    /// Lets rule matching run in EditMode tests with a recording fake; the scene
    /// implementation is <see cref="PrefabDecorationSpawner"/>.
    /// </summary>
    public interface IDecorationSpawner
    {
        /// <param name="prefab">Prop prefab chosen by the rule.</param>
        /// <param name="gridCenter">Center of the matched pattern in grid space.</param>
        /// <param name="yRotation">Extra Y rotation in degrees.</param>
        void SpawnDecoration(GameObject prefab, Vector2 gridCenter, float yRotation);
    }
}
