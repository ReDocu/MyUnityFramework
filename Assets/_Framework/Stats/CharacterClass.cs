namespace Framework.Stats
{
    /// <summary>
    /// The archetype dimension of a <see cref="Progression"/> table: the same stat can follow
    /// a different per-level curve for each class. Kept minimal and game-neutral (Player / Enemy);
    /// a specific game extends this enum with its own classes (Mage, Archer, Boss…).
    /// </summary>
    public enum CharacterClass
    {
        Player,
        Enemy
    }
}
