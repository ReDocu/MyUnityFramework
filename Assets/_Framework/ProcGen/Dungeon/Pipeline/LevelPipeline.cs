using System;
using System.Collections.Generic;

namespace Framework.ProcGen.Dungeon
{
    /// <summary>
    /// Ordered list of <see cref="IGenerationStage"/>s run against one
    /// <see cref="LevelContext"/>. Replaces unity-procedural-level-generation's
    /// <c>LevelBuilder.Generate</c> hard-coded sequence with a composable pipeline.
    /// </summary>
    public sealed class LevelPipeline
    {
        private readonly List<IGenerationStage> stages = new List<IGenerationStage>();

        public IReadOnlyList<IGenerationStage> Stages => stages;

        public LevelPipeline Add(IGenerationStage stage)
        {
            if (stage == null) throw new ArgumentNullException(nameof(stage));
            stages.Add(stage);
            return this;
        }

        public void Run(LevelContext context)
        {
            if (context == null) throw new ArgumentNullException(nameof(context));
            foreach (IGenerationStage stage in stages)
            {
                stage.Process(context);
            }
        }
    }
}
