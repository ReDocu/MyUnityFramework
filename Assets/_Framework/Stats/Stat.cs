namespace Framework.Stats
{
    /// <summary>
    /// Identifiers for the character stats a <see cref="Progression"/> curve can define.
    /// Kept intentionally small and game-neutral; a specific game extends this enum (or forks
    /// it) to add domain stats like Mana or MoveSpeed. Two members are structural to the
    /// leveling system and must be kept: <see cref="ExperienceReward"/> (XP granted to a killer)
    /// and <see cref="ExperienceToLevelUp"/> (the per-level XP curve read by <see cref="BaseStats"/>).
    /// <para>Generalized from RPG-master's <c>Stat</c> enum, dropping RPG-specific members
    /// (Mana, ManaRegenRate, TotalTraitPoints, BuyingDiscountPercentage).</para>
    /// </summary>
    public enum Stat
    {
        Health,
        Damage,
        Defence,
        ExperienceReward,
        ExperienceToLevelUp
    }
}
