namespace Framework.ProcGen.Dungeon
{
    /// <summary>
    /// One step of dungeon generation, reading/writing the shared <see cref="LevelContext"/>.
    /// The original corpus only implied this seam as <c>LevelBuilder</c>'s hard-coded
    /// four-call sequence; making it explicit lets games insert or replace stages.
    /// </summary>
    public interface IGenerationStage
    {
        void Process(LevelContext context);
    }
}
