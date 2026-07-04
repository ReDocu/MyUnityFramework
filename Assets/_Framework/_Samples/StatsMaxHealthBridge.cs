using Framework.Combat;
using Framework.Stats;
using UnityEngine;

namespace Framework.Samples
{
    /// <summary>
    /// Sample adapter that feeds <see cref="Combat.Health"/> its maximum HP from the Stats module,
    /// demonstrating the <see cref="IMaxHealthProvider"/> seam that lets Combat and Stats cooperate
    /// without either module referencing the other. Put it next to a <see cref="BaseStats"/> and a
    /// <see cref="Combat.Health"/>; Health will then use <c>BaseStats.GetStat(Stat.Health)</c>.
    /// </summary>
    [RequireComponent(typeof(BaseStats))]
    public sealed class StatsMaxHealthBridge : MonoBehaviour, IMaxHealthProvider
    {
        private BaseStats _stats;

        private void Awake() => _stats = GetComponent<BaseStats>();

        public float GetMaxHealth()
        {
            if (_stats == null) _stats = GetComponent<BaseStats>();
            return _stats.GetStat(Stat.Health);
        }
    }
}
