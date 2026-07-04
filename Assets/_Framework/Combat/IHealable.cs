namespace Framework.Combat
{
    /// <summary>
    /// Anything whose health can be restored. Split from <see cref="IDamageable"/> so healers and
    /// damage dealers stay on separate seams — a healer cannot damage and a dealer cannot heal.
    /// <see cref="Health"/> implements both.
    /// </summary>
    public interface IHealable
    {
        /// <summary>Restore up to <paramref name="amount"/> health (implementations clamp at max).</summary>
        void Heal(float amount);
    }
}
