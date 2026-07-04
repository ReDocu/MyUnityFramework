using System;

namespace Framework.Grid
{
    /// <summary>
    /// A cell coordinate on a 2D grid (x across, z depth). Immutable value type with value
    /// equality and +/- operators, so it is a safe dictionary key and cheap to pass. Pure C# —
    /// no Unity dependency. Lifted from the Turn-Based-Strategy corpus' <c>GridPosition</c>.
    /// </summary>
    public readonly struct GridPosition : IEquatable<GridPosition>
    {
        public readonly int X;
        public readonly int Z;

        public GridPosition(int x, int z)
        {
            X = x;
            Z = z;
        }

        public bool Equals(GridPosition other) => X == other.X && Z == other.Z;
        public override bool Equals(object obj) => obj is GridPosition other && Equals(other);
        public override int GetHashCode() => HashCode.Combine(X, Z);
        public override string ToString() => $"({X}, {Z})";

        public static bool operator ==(GridPosition a, GridPosition b) => a.Equals(b);
        public static bool operator !=(GridPosition a, GridPosition b) => !a.Equals(b);
        public static GridPosition operator +(GridPosition a, GridPosition b) => new(a.X + b.X, a.Z + b.Z);
        public static GridPosition operator -(GridPosition a, GridPosition b) => new(a.X - b.X, a.Z - b.Z);
    }
}
