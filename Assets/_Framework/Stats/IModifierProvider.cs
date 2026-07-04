using System.Collections.Generic;

namespace Framework.Stats
{
    /// <summary>
    /// Implement on any component that contributes bonuses to a character's stats
    /// (equipment, buffs, traits…). <see cref="BaseStats"/> discovers every provider on the
    /// same GameObject via <c>GetComponents</c> and folds their modifiers into the final value —
    /// the single decoupling seam of the stats system, so <see cref="BaseStats"/> never needs to
    /// know about any specific bonus source. Lifted verbatim in shape from RPG-master.
    /// </summary>
    public interface IModifierProvider
    {
        /// <summary>Flat bonuses added before the percentage multiplier.</summary>
        IEnumerable<float> GetAdditiveModifiers(Stat stat);

        /// <summary>Percentage bonuses (e.g. return 15 for +15%). Summed, then applied once.</summary>
        IEnumerable<float> GetPercentageModifiers(Stat stat);
    }
}
