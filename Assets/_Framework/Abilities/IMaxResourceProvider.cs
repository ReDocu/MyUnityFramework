namespace Framework.Abilities
{
    /// <summary>
    /// Optional stat-driven maximum for <see cref="ResourcePool"/>. The direct analogue of Combat's
    /// <c>IMaxHealthProvider</c> (IMaxHealthProvider.cs): when a component implementing this sits on the
    /// same GameObject, <see cref="ResourcePool.Max"/> uses it instead of the serialized fallback, so a
    /// game/bridge can adapt <c>BaseStats.GetStat(Stat.Mana)</c> without <see cref="ResourcePool"/>
    /// referencing Framework.Stats (RPG-master's <c>Mana</c> hard-wired that at Mana.cs:34).
    /// </summary>
    public interface IMaxResourceProvider
    {
        /// <summary>The current maximum resource value (e.g. from a stats system).</summary>
        float GetMaxResource();
    }
}
