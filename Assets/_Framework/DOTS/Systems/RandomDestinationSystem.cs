using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

namespace Framework.DOTS
{
    /// <summary>
    /// Gives entities that arrived at their <see cref="Destination"/> a new random destination
    /// inside their <see cref="WanderArea"/>, using the per-thread <see cref="ThreadRandom"/>
    /// streams so parallel workers never contend on RNG state.
    /// </summary>
    [BurstCompile]
    [UpdateBefore(typeof(MoveToDestinationSystem))]
    public partial struct RandomDestinationSystem : ISystem
    {
        [BurstCompile]
        public void OnCreate(ref SystemState state)
        {
            state.RequireForUpdate<ThreadRandom>();
            state.RequireForUpdate<WanderArea>();
        }

        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            new RandomDestinationJob
            {
                Randoms = SystemAPI.GetSingleton<ThreadRandom>().Randoms
            }.ScheduleParallel();
        }
    }

    /// <summary>Re-rolls the destination of arrived entities inside their wander bounds.</summary>
    [BurstCompile]
    internal partial struct RandomDestinationJob : IJobEntity
    {
        // Safe: each worker only touches Randoms[_threadIndex], its own stream.
        [NativeDisableParallelForRestriction] public NativeArray<Random> Randoms;
        [NativeSetThreadIndex] private int _threadIndex;

        private void Execute(ref Destination destination, in LocalTransform transform, in WanderArea area)
        {
            if (math.distance(destination.Value, transform.Position) >= area.ArrivalThreshold)
            {
                return;
            }

            var random = Randoms[_threadIndex];
            destination.Value = random.NextFloat3(area.Min, area.Max);
            Randoms[_threadIndex] = random;
        }
    }
}
