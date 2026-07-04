using UnityEngine;
using Random = System.Random;

namespace Framework.ProcGen.Dungeon
{
    /// <summary>
    /// Maps the 16 marching-squares corner indices to tile prefab variants. Index 0 (fully
    /// open) and 15 (fully solid) typically stay empty. Lifted from
    /// unity-procedural-level-generation's <c>Tileset</c> with injected RNG and bounds guards.
    /// </summary>
    [CreateAssetMenu(menuName = "Framework/ProcGen/Tileset", fileName = "Tileset")]
    public class Tileset : ScriptableObject
    {
        [SerializeField] private TileVariant[] tiles = new TileVariant[16];

        /// <summary>Prefab for the given corner index, or null when the slot is empty.</summary>
        public GameObject GetTile(int tileIndex, Random random)
        {
            if (tiles == null || tileIndex < 0 || tileIndex >= tiles.Length) return null;
            return tiles[tileIndex]?.GetRandomTile(random);
        }
    }
}
