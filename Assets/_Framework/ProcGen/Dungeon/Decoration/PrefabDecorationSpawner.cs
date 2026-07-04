using UnityEngine;
using Random = System.Random;

namespace Framework.ProcGen.Dungeon
{
    /// <summary>
    /// Scene-side <see cref="IDecorationSpawner"/>: instantiates props under a parent using
    /// the level's grid→world convention (<see cref="LevelGeometry.GridToWorld"/>) and triggers
    /// <see cref="PropVariationGenerator"/> on the spawned prop. Extracted from
    /// unity-procedural-level-generation's <c>PatternMatchingDecoratorRule.Apply</c>
    /// world-space half.
    /// </summary>
    public class PrefabDecorationSpawner : SceneSpawnerBase, IDecorationSpawner
    {
        [SerializeField] private Transform decorationParent;

        protected override Transform Parent => decorationParent != null ? decorationParent : transform;

        public void SpawnDecoration(GameObject prefab, Vector2 gridCenter, float yRotation)
        {
            if (prefab == null) return;
            Random ??= new Random();

            GameObject decoration = Instantiate(prefab, Parent);
            decoration.transform.eulerAngles += new Vector3(0f, yRotation, 0f);
            decoration.transform.position = LevelGeometry.GridToWorld(gridCenter, Scale);
            decoration.transform.localScale = Vector3.one * Scale;

            PropVariationGenerator variationGenerator = decoration.GetComponent<PropVariationGenerator>();
            if (variationGenerator != null)
            {
                variationGenerator.GenerateVariation(Random);
            }
        }
    }
}
