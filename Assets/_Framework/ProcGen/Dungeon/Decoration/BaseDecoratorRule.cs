using UnityEngine;
using Random = System.Random;

namespace Framework.ProcGen.Dungeon
{
    /// <summary>
    /// Strategy base for room decoration: a rule inspects the tile grid, says whether it can
    /// fire in a room, and mutates tiles / spawns props when applied.
    /// <see cref="RoomTypes"/> gates which rooms the rule may run in (defaults to all —
    /// the original defaulted to none, a footgun). Lifted from
    /// unity-procedural-level-generation's <c>BaseDecoratorRule</c>; RNG and instantiation
    /// are injected instead of pulled from singletons.
    /// </summary>
    public abstract class BaseDecoratorRule : ScriptableObject
    {
        [SerializeField, EnumFlags] private RoomType roomTypes = (RoomType)~0;

        /// <summary>Room roles this rule applies to. Settable for runtime-built rule sets.</summary>
        public RoomType RoomTypes
        {
            get => roomTypes;
            set => roomTypes = value;
        }

        public abstract bool CanBeApplied(TileGrid tiles, Room room);

        public abstract void Apply(TileGrid tiles, Room room, Random random, IDecorationSpawner spawner);
    }
}
