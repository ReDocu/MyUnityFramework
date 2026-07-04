using System;
using UnityEngine;
using Random = System.Random;

namespace Framework.ProcGen.Dungeon
{
    /// <summary>
    /// The prefab choices for one marching-squares corner index; one is picked at random per
    /// placement so repeated tiles don't look stamped. Lifted from
    /// unity-procedural-level-generation's <c>TileVariant</c>; the <c>SharedLevelData</c>
    /// singleton RNG became an injected <see cref="Random"/> and empty slots return null
    /// instead of throwing.
    /// </summary>
    [Serializable]
    public class TileVariant
    {
        [SerializeField] private GameObject[] variants = new GameObject[0];

        public GameObject GetRandomTile(Random random)
        {
            if (variants == null || variants.Length == 0) return null;
            return variants[random.Next(0, variants.Length)];
        }
    }
}
