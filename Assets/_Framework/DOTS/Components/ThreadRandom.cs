using Unity.Collections;
using Unity.Entities;

namespace Framework.DOTS
{
    /// <summary>
    /// Singleton component holding one <see cref="Unity.Mathematics.Random"/> stream per job
    /// worker thread, so parallel jobs can generate random numbers without contention.
    /// Index the array with a <c>[NativeSetThreadIndex]</c> field and write the advanced
    /// stream back after use. Created automatically by <see cref="ThreadRandomSystem"/>,
    /// or manually (e.g. in tests) via <see cref="ThreadRandomUtility.CreateRandomArray(uint, Allocator)"/>.
    /// </summary>
    public struct ThreadRandom : IComponentData
    {
        /// <summary>One random stream per worker thread, length = <c>JobsUtility.ThreadIndexCount</c>.</summary>
        public NativeArray<Unity.Mathematics.Random> Randoms;
    }
}
