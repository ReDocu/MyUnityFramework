namespace Framework.Combat
{
    /// <summary>
    /// Optional source of a character's maximum health. When a component implementing this sits
    /// on the same GameObject, <see cref="Health"/> uses it instead of its serialized fallback —
    /// the seam that lets the Stats module drive max HP without Combat referencing Stats (a game
    /// or bridge component adapts <c>BaseStats.GetStat(Stat.Health)</c> to this interface).
    /// </summary>
    public interface IMaxHealthProvider
    {
        float GetMaxHealth();
    }
}
