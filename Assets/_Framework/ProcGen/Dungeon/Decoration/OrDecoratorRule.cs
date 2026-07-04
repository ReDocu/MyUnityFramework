using System.Collections.Generic;
using UnityEngine;
using Random = System.Random;

namespace Framework.ProcGen.Dungeon
{
    /// <summary>
    /// Composite rule that fires when any child rule can, applying one applicable child at
    /// random (e.g. "one of three shelf styles"). Lifted from
    /// unity-procedural-level-generation's <c>OrDecoratorRule</c> with an empty-selection
    /// guard the original lacked.
    /// </summary>
    [CreateAssetMenu(menuName = "Framework/ProcGen/Decorator Rules/Or", fileName = "OrDecoratorRule")]
    public class OrDecoratorRule : BaseDecoratorRule
    {
        [SerializeField] private BaseDecoratorRule[] childRules = new BaseDecoratorRule[0];

        /// <summary>Programmatic setup for tests and runtime-built rule sets.</summary>
        public void Configure(params BaseDecoratorRule[] children) => childRules = children;

        public override bool CanBeApplied(TileGrid tiles, Room room)
        {
            foreach (BaseDecoratorRule rule in childRules)
            {
                if (rule != null && rule.CanBeApplied(tiles, room)) return true;
            }
            return false;
        }

        public override void Apply(TileGrid tiles, Room room, Random random, IDecorationSpawner spawner)
        {
            var applicable = new List<BaseDecoratorRule>();
            foreach (BaseDecoratorRule rule in childRules)
            {
                if (rule != null && rule.CanBeApplied(tiles, room)) applicable.Add(rule);
            }
            if (applicable.Count == 0) return;

            applicable[random.Next(0, applicable.Count)].Apply(tiles, room, random, spawner);
        }
    }
}
