using UnityEngine;
using Random = System.Random;

namespace Framework.ProcGen.Dungeon
{
    /// <summary>
    /// Scene-side <see cref="ITileSpawner"/>: instantiates <see cref="Tileset"/> prefabs
    /// under a parent at <c>(x·scale, 0, y·scale)</c>. Extracted from
    /// unity-procedural-level-generation's <c>MarchingSquares</c> MonoBehaviour;
    /// <see cref="SceneSpawnerBase.Random"/> and <see cref="SceneSpawnerBase.Scale"/> are
    /// supplied by the caller (<see cref="DungeonBuilder"/>) instead of the
    /// <c>SharedLevelData</c> singleton.
    /// </summary>
    public class TilesetTileSpawner : SceneSpawnerBase, ITileSpawner
    {
        [SerializeField] private Tileset tileset;
        [SerializeField] private Transform tileParent;

        protected override Transform Parent => tileParent != null ? tileParent : transform;

        public void SpawnTile(int x, int y, int tileIndex)
        {
            Random ??= new Random();
            GameObject prefab = tileset != null ? tileset.GetTile(tileIndex, Random) : null;
            if (prefab == null) return;

            GameObject tile = Instantiate(prefab, Parent);
            tile.transform.position = new Vector3(x * Scale, 0f, y * Scale);
            tile.transform.localScale = Vector3.one * Scale;
        }
    }
}
