using Unity.Collections;
using Unity.Jobs.LowLevel.Unsafe;
using Unity.Mathematics;

namespace Framework.DOTS
{
    /// <summary>
    /// Pure factory for per-thread <see cref="Random"/> stream arrays. Deterministic for a given
    /// seed, so tests can create a <see cref="ThreadRandom"/> singleton with reproducible streams.
    /// </summary>
    public static class ThreadRandomUtility
    {
        /// <summary>
        /// Creates one random stream per job worker thread (<c>JobsUtility.ThreadIndexCount</c> entries).
        /// The caller owns the returned array and must dispose it.
        /// </summary>
        /// <param name="seed">Master seed; each thread stream is derived from it deterministically.</param>
        /// <param name="allocator">Allocator for the returned array.</param>
        public static NativeArray<Random> CreateRandomArray(uint seed, Allocator allocator = Allocator.Persistent)
        {
            return CreateRandomArray(seed, JobsUtility.ThreadIndexCount, allocator);
        }

        /// <summary>
        /// Creates <paramref name="count"/> independent random streams derived from
        /// <paramref name="seed"/>. Uses <see cref="Random.CreateFromIndex"/> so consecutive
        /// indices yield uncorrelated, never-zero states.
        /// </summary>
        public static NativeArray<Random> CreateRandomArray(uint seed, int count, Allocator allocator)
        {
            var randoms = new NativeArray<Random>(count, allocator, NativeArrayOptions.UninitializedMemory);
            for (int i = 0; i < count; i++)
            {
                randoms[i] = Random.CreateFromIndex(unchecked(seed + (uint)i));
            }

            return randoms;
        }
    }
}
