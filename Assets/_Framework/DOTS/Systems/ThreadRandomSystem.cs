using Unity.Collections;
using Unity.Entities;

namespace Framework.DOTS
{
    /// <summary>
    /// Ensures a <see cref="ThreadRandom"/> singleton exists for the world. If another party
    /// (e.g. a test fixture) already created one, this system leaves it untouched and does not
    /// take ownership; otherwise it creates a time-seeded singleton and disposes it with the world.
    /// </summary>
    [UpdateInGroup(typeof(InitializationSystemGroup))]
    public partial struct ThreadRandomSystem : ISystem
    {
        private bool _ownsSingleton;
        private Entity _singletonEntity;

        public void OnCreate(ref SystemState state)
        {
            var existing = state.GetEntityQuery(ComponentType.ReadOnly<ThreadRandom>());
            if (existing.CalculateEntityCount() > 0)
            {
                return;
            }

            uint seed = (uint)System.Diagnostics.Stopwatch.GetTimestamp();
            _singletonEntity = state.EntityManager.CreateSingleton(
                new ThreadRandom { Randoms = ThreadRandomUtility.CreateRandomArray(seed) },
                "ThreadRandomSingleton");
            _ownsSingleton = true;
        }

        public void OnDestroy(ref SystemState state)
        {
            if (!_ownsSingleton || !state.EntityManager.Exists(_singletonEntity))
            {
                return;
            }

            var randoms = state.EntityManager.GetComponentData<ThreadRandom>(_singletonEntity).Randoms;
            if (randoms.IsCreated)
            {
                randoms.Dispose();
            }

            state.EntityManager.DestroyEntity(_singletonEntity);
        }
    }
}
