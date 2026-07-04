using UnityEngine;
using Random = System.Random;

namespace Framework.ProcGen.Dungeon
{
    /// <summary>
    /// Composite rule that fires only when every child rule can fire, then applies them all
    /// (e.g. "table AND chairs"). Lifted from unity-procedural-level-generation's
    /// <c>AndDecoratorRule</c>.
    /// </summary>
    [CreateAssetMenu(menuName = "Framework/ProcGen/Decorator Rules/And", fileName = "AndDecoratorRule")]
    public class AndDecoratorRule : BaseDecoratorRule
    {
        [SerializeField] private BaseDecoratorRule[] childRules = new BaseDecoratorRule[0];

        /// <summary>Programmatic setup for tests and runtime-built rule sets.</summary>
        public void Configure(params BaseDecoratorRule[] children) => childRules = children;

        public override bool CanBeApplied(TileGrid tiles, Room room)
        {
            foreach (BaseDecoratorRule rule in childRules)
            {
                if (rule == null || !rule.CanBeApplied(tiles, room)) return false;
            }
            return true;
        }

        public override void Apply(TileGrid tiles, Room room, Random random, IDecorationSpawner spawner)
        {
            foreach (BaseDecoratorRule rule in childRules)
            {
                rule.Apply(tiles, room, random, spawner);
            }
        }
    }
}
