using System;
using System.Collections.Generic;
using UnityEngine;

namespace Framework.Grid
{
    /// <summary>
    /// Generic dense grid container: a width×height array of <typeparamref name="TGridObject"/>
    /// cells built by a factory delegate, with an <see cref="IGridTopology"/> for world↔grid
    /// conversion. The same container serves game cells, pathfinding nodes, influence maps, etc.
    /// by supplying a different factory — the corpus' cleanest grid abstraction (TBS
    /// <c>GridSystem&lt;T&gt;</c>), de-singletoned into a plain injectable object.
    /// </summary>
    public sealed class GridSystem<TGridObject>
    {
        public int Width { get; }
        public int Height { get; }
        public float CellSize { get; }
        public Vector3 Origin { get; }
        public IGridTopology Topology { get; }

        private readonly TGridObject[,] _objects;

        public GridSystem(int width, int height, float cellSize,
            Func<GridSystem<TGridObject>, GridPosition, TGridObject> factory,
            IGridTopology topology = null, Vector3 origin = default)
        {
            if (factory == null) throw new ArgumentNullException(nameof(factory));

            Width = width;
            Height = height;
            CellSize = cellSize;
            Origin = origin;
            Topology = topology ?? new SquareGridTopology();

            _objects = new TGridObject[width, height];
            for (int x = 0; x < width; x++)
                for (int z = 0; z < height; z++)
                    _objects[x, z] = factory(this, new GridPosition(x, z));
        }

        public TGridObject GetGridObject(GridPosition position) => _objects[position.X, position.Z];

        public bool IsValid(GridPosition position)
            => position.X >= 0 && position.Z >= 0 && position.X < Width && position.Z < Height;

        public Vector3 GridToWorld(GridPosition position) => Topology.GridToWorld(position, CellSize, Origin);
        public GridPosition WorldToGrid(Vector3 world) => Topology.WorldToGrid(world, CellSize, Origin);

        /// <summary>Enumerate every valid grid position (row-major).</summary>
        public IEnumerable<GridPosition> AllPositions()
        {
            for (int x = 0; x < Width; x++)
                for (int z = 0; z < Height; z++)
                    yield return new GridPosition(x, z);
        }
    }
}
