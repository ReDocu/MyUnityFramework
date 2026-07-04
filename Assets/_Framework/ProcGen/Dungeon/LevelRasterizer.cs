using System;
using UnityEngine;

namespace Framework.ProcGen.Dungeon
{
    /// <summary>
    /// Stamps a layout graph into a <see cref="TileGrid"/>: walls everywhere, floor under
    /// room rects, floor lines along hallways. In-memory replacement for
    /// unity-procedural-level-generation's <c>DrawLayout</c> + <c>Texture2DExtension</c>
    /// pipeline, which rendered the layout into a texture asset and re-read its pixels.
    /// </summary>
    public static class LevelRasterizer
    {
        public static TileGrid Rasterize(Level level)
        {
            if (level == null) throw new ArgumentNullException(nameof(level));

            var tiles = new TileGrid(level.Width, level.Length, TileType.Wall);
            foreach (Room room in level.Rooms)
            {
                FillRect(tiles, room.Area, TileType.Floor);
            }
            foreach (Hallway hallway in level.Hallways)
            {
                DrawLine(tiles, hallway.StartPositionAbsolute, hallway.EndPositionAbsolute, TileType.Floor);
            }
            return tiles;
        }

        public static void FillRect(TileGrid tiles, RectInt rect, TileType type)
        {
            for (int y = rect.yMin; y < rect.yMax; y++)
            {
                for (int x = rect.xMin; x < rect.xMax; x++)
                {
                    Set(tiles, x, y, type);
                }
            }
        }

        /// <summary>
        /// Bresenham line port of the original texture <c>DrawLine</c>, including its extra
        /// step pixel on diagonals so corridors stay connected for marching squares.
        /// </summary>
        public static void DrawLine(TileGrid tiles, Vector2Int p0, Vector2Int p1, TileType type)
        {
            int dx = Mathf.Abs(p1.x - p0.x);
            int dy = Mathf.Abs(p1.y - p0.y);
            int sx = p0.x < p1.x ? 1 : -1;
            int sy = p0.y < p1.y ? 1 : -1;
            int err = dx - dy;

            while (p0 != p1)
            {
                Set(tiles, p0.x, p0.y, type);

                int e2 = 2 * err;
                if (e2 > -dy && e2 < dx)
                {
                    Set(tiles, p0.x + sx, p0.y, type);
                }
                if (e2 > -dy)
                {
                    err -= dy;
                    p0.x += sx;
                }
                if (e2 < dx)
                {
                    err += dx;
                    p0.y += sy;
                }
            }
            Set(tiles, p0.x, p0.y, type);
        }

        private static void Set(TileGrid tiles, int x, int y, TileType type)
        {
            if (tiles.InBounds(x, y)) tiles[x, y] = type;
        }
    }
}
