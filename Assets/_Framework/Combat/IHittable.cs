namespace Framework.Combat
{
    /// <summary>
    /// Something that reacts to being hit visually/audibly, independent of taking damage.
    /// Preserves the game-feel corpus' clean split between "feel" (flash, knockback, sfx) and
    /// HP loss: an invulnerable or already-dead target can still show a hit reaction. Implement
    /// alongside (or instead of) <see cref="IDamageable"/>.
    /// </summary>
    public interface IHittable
    {
        void TakeHit(in DamageInfo info);
    }
}
