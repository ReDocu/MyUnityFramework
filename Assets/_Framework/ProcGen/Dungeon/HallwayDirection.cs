namespace Framework.ProcGen.Dungeon
{
    /// <summary>
    /// Side of a room a doorway faces, in layout space (+y is Top). Lifted from
    /// unity-procedural-level-generation's <c>HallwayDirection</c>; the color↔direction maps
    /// (markers painted into room layout textures) were dropped with the texture data-bus.
    /// </summary>
    public enum HallwayDirection
    {
        Undefined,
        Left,
        Right,
        Top,
        Bottom
    }

    /// <summary>Direction helpers for doorway matching.</summary>
    public static class HallwayDirectionExtensions
    {
        /// <summary>The facing side an adjacent room's doorway must have to connect to this one.</summary>
        public static HallwayDirection GetOppositeDirection(this HallwayDirection direction)
        {
            switch (direction)
            {
                case HallwayDirection.Left: return HallwayDirection.Right;
                case HallwayDirection.Right: return HallwayDirection.Left;
                case HallwayDirection.Top: return HallwayDirection.Bottom;
                case HallwayDirection.Bottom: return HallwayDirection.Top;
                default: return HallwayDirection.Undefined;
            }
        }
    }
}
