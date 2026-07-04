using Unity.Burst;
using Unity.Entities;

namespace Framework.DOTS
{
    /// <summary>
    /// Ticks every <see cref="Lifetime"/> down by delta time and destroys expired entities via
    /// the end-of-simulation entity command buffer, so destruction is deferred and thread-safe.
    /// </summary>
    [BurstCompile]
    public partial struct LifetimeSystem : ISystem
    {
        [BurstCompile]
        public void OnCreate(ref SystemState state)
        {
            state.RequireForUpdate<Lifetime>();
            state.RequireForUpdate<EndSimulationEntityCommandBufferSystem.Singleton>();
        }

        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            var ecb = SystemAPI.GetSingleton<EndSimulationEntityCommandBufferSystem.Singleton>()
                .CreateCommandBuffer(state.WorldUnmanaged)
                .AsParallelWriter();

            new LifetimeJob
            {
                DeltaTime = SystemAPI.Time.DeltaTime,
                Ecb = ecb
            }.ScheduleParallel();
        }
    }

    /// <summary>Decrements lifetimes and queues expired entities for destruction.</summary>
    [BurstCompile]
    internal partial struct LifetimeJob : IJobEntity
    {
        public float DeltaTime;
        public EntityCommandBuffer.ParallelWriter Ecb;

        private void Execute([ChunkIndexInQuery] int chunkIndex, Entity entity, ref Lifetime lifetime)
        {
            lifetime.Value -= DeltaTime;

            if (lifetime.Value <= 0f)
            {
                Ecb.DestroyEntity(chunkIndex, entity);
            }
        }
    }
}
