using UnityEngine;
using Random = System.Random;

namespace Framework.ProcGen.Dungeon
{
    /// <summary>
    /// Entry point for per-prop cosmetic variety: runs every <see cref="PropSelectionXor"/>
    /// and <see cref="PropVariationOr"/> on this prop when it is spawned. Lifted from
    /// unity-procedural-level-generation's <c>PropVariationGenerator</c> with the RNG
    /// injected by the spawner.
    /// </summary>
    public class PropVariationGenerator : MonoBehaviour
    {
        public void GenerateVariation(Random random)
        {
            foreach (PropSelectionXor selection in GetComponents<PropSelectionXor>())
            {
                selection.GenerateVariation(random);
            }
            foreach (PropVariationOr variation in GetComponents<PropVariationOr>())
            {
                variation.GenerateVariation(random);
            }
        }
    }
}
