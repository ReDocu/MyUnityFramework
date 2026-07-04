using System.Collections.Generic;
using UnityEngine;
using Random = System.Random;

namespace Framework.ProcGen.Dungeon
{
    /// <summary>
    /// Decorator rule that slides a <see cref="TileType"/> pattern over a room (plus a
    /// one-tile border so wall-hugging props can match), picks a random occurrence, writes
    /// the fill pattern back (skipping <see cref="TileType.Noop"/>) and asks the spawner to
    /// place the prop at the pattern center. Lifted from unity-procedural-level-generation's
    /// <c>PatternMatchingDecoratorRule</c>; world-space math moved behind
    /// <see cref="IDecorationSpawner"/> so matching is EditMode-testable.
    /// </summary>
    [CreateAssetMenu(menuName = "Framework/ProcGen/Decorator Rules/Pattern Matching", fileName = "PatternDecoratorRule")]
    public class PatternMatchingDecoratorRule : BaseDecoratorRule
    {
        [SerializeField] private GameObject prefab;
        [SerializeField] private float prefabRotation;
        [SerializeField] private Array2DWrapper<TileType> placement = new Array2DWrapper<TileType>(1, 1);
        [SerializeField] private Array2DWrapper<TileType> fill = new Array2DWrapper<TileType>(1, 1);
        [SerializeField] private bool centerHorizontally;
        [SerializeField] private bool centerVertically;

        /// <summary>Programmatic setup for tests and runtime-built rule sets.</summary>
        public void Configure(GameObject prefab, Array2DWrapper<TileType> placement, Array2DWrapper<TileType> fill,
            float prefabRotation = 0f, bool centerHorizontally = false, bool centerVertically = false)
        {
            this.prefab = prefab;
            this.placement = placement;
            this.fill = fill;
            this.prefabRotation = prefabRotation;
            this.centerHorizontally = centerHorizontally;
            this.centerVertically = centerVertically;
        }

        public override bool CanBeApplied(TileGrid tiles, Room room)
        {
            return FindOccurrences(tiles, room).Count > 0;
        }

        public override void Apply(TileGrid tiles, Room room, Random random, IDecorationSpawner spawner)
        {
            IReadOnlyList<Vector2Int> occurrences = FindOccurrences(tiles, room);
            if (occurrences.Count == 0) return;

            Vector2Int occurrence = occurrences[random.Next(0, occurrences.Count)];
            for (int y = 0; y < placement.Height; y++)
            {
                for (int x = 0; x < placement.Width; x++)
                {
                    TileType fillType = fill[x, y];
                    if (fillType != TileType.Noop)
                    {
                        tiles[occurrence.x + x, occurrence.y + y] = fillType;
                    }
                }
            }

            var gridCenter = new Vector2(
                occurrence.x + placement.Width / 2f,
                occurrence.y + placement.Height / 2f);
            spawner?.SpawnDecoration(prefab, gridCenter, prefabRotation);
        }

        /// <summary>All positions in/around the room where the placement pattern matches.</summary>
        public IReadOnlyList<Vector2Int> FindOccurrences(TileGrid tiles, Room room)
        {
            var occurrences = new List<Vector2Int>();
            int centerX = room.Area.position.x + room.Area.width / 2 - placement.Width / 2;
            int centerY = room.Area.position.y + room.Area.height / 2 - placement.Height / 2;

            for (int y = room.Area.position.y - 1; y < room.Area.position.y + room.Area.height + 2 - placement.Height; y++)
            {
                for (int x = room.Area.position.x - 1; x < room.Area.position.x + room.Area.width + 2 - placement.Width; x++)
                {
                    if (centerHorizontally && x != centerX) continue;
                    if (centerVertically && y != centerY) continue;
                    if (IsPatternAtPosition(tiles, x, y))
                    {
                        occurrences.Add(new Vector2Int(x, y));
                    }
                }
            }
            return occurrences;
        }

        private bool IsPatternAtPosition(TileGrid tiles, int startX, int startY)
        {
            for (int y = 0; y < placement.Height; y++)
            {
                for (int x = 0; x < placement.Width; x++)
                {
                    TileType expected = placement[x, y];
                    if (expected == TileType.Noop) continue;
                    if (!tiles.InBounds(startX + x, startY + y)) return false;
                    if (tiles[startX + x, startY + y] != expected) return false;
                }
            }
            return true;
        }
    }
}
