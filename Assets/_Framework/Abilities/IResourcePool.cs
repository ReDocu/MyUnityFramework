namespace Framework.Abilities
{
    /// <summary>
    /// The mana/energy seam an <see cref="Ability"/> spends against. Replaces RPG-master's direct
    /// <c>user.GetComponent&lt;Mana&gt;()</c> plus <c>Mana.GetMaxMana -&gt; BaseStats.GetStat(Stat.Mana)</c>
    /// coupling (Ability.cs:20-21, Mana.cs:34) so Abilities need not reference Framework.Stats — the
    /// same decoupling philosophy Combat uses for max HP via <c>IMaxHealthProvider</c>. A game may bridge
    /// this to <c>BaseStats</c> without Abilities knowing about stats.
    /// </summary>
    public interface IResourcePool
    {
        /// <summary>Current available resource.</summary>
        float Current { get; }

        /// <summary>Maximum resource (may be stat-driven via a provider).</summary>
        float Max { get; }

        /// <summary>True when at least <paramref name="amount"/> is available (no mutation).</summary>
        bool HasEnough(float amount);

        /// <summary>Spend <paramref name="amount"/> if affordable; returns false and leaves state unchanged otherwise.</summary>
        bool TrySpend(float amount);
    }
}
