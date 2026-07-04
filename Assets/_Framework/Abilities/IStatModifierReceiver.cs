namespace Framework.Abilities
{
    /// <summary>
    /// Target-side seam letting <see cref="StatModifierEffect"/> apply buffs/debuffs without
    /// Framework.Abilities referencing Framework.Stats. Modeled on RPG-master's <c>IModifierProvider</c>
    /// decoupling (IModifierProvider.cs): a game bridge implements this and feeds the payload into
    /// <c>BaseStats</c>' modifier pipeline.
    /// </summary>
    public interface IStatModifierReceiver
    {
        /// <summary>Apply a stat modifier (additive/percentage, optionally timed) to the receiver.</summary>
        void ApplyModifier(in AbilityStatModifier modifier);
    }
}
