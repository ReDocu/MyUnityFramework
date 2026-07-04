using UnityEngine;
using Random = System.Random;

namespace Framework.ProcGen.Dungeon
{
    /// <summary>
    /// Prop variation: each listed child object is independently active with the given
    /// probability (0..1). Lifted from unity-procedural-level-generation's
    /// <c>PropVariationOr</c> with injected RNG.
    /// </summary>
    public class PropVariationOr : MonoBehaviour
    {
        [SerializeField] private GameObject[] gameObjects = new GameObject[0];
        [SerializeField, Range(0f, 1f)] private float probability = 0.5f;

        public void GenerateVariation(Random random)
        {
            if (gameObjects == null) return;

            foreach (GameObject go in gameObjects)
            {
                if (go != null) go.SetActive(random.NextDouble() <= probability);
            }
        }
    }
}
