using UnityEngine;
using Random = System.Random;

namespace Framework.ProcGen.Dungeon
{
    /// <summary>
    /// Prop variation: activates exactly one of the listed child objects (e.g. one of three
    /// tabletop clutters). Lifted from unity-procedural-level-generation's
    /// <c>PropSelectionXor</c> with injected RNG and an empty-list guard.
    /// </summary>
    public class PropSelectionXor : MonoBehaviour
    {
        [SerializeField] private GameObject[] gameObjects = new GameObject[0];

        public void GenerateVariation(Random random)
        {
            if (gameObjects == null || gameObjects.Length == 0) return;

            foreach (GameObject go in gameObjects)
            {
                if (go != null) go.SetActive(false);
            }
            GameObject selected = gameObjects[random.Next(0, gameObjects.Length)];
            if (selected != null) selected.SetActive(true);
        }
    }
}
