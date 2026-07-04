using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

namespace Framework.DOTS
{
    /// <summary>
    /// Moves entities toward their <see cref="Destination"/> at <see cref="MovementSpeed"/>,
    /// facing the movement direction, and snaps to the destination on the arriving step
    /// so entities never overshoot.
    /// </summary>
    [BurstCompile]
    public partial struct MoveToDestinationSystem : ISystem
    {
        [BurstCompile]
        public void OnCreate(ref SystemState state)
        {
            state.RequireForUpdate<Destination>();
        }

        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            new MoveToDestinationJob
            {
                DeltaTime = SystemAPI.Time.DeltaTime
            }.ScheduleParallel();
        }
    }

    /// <summary>Advances one entity toward its destination by one step.</summary>
    [BurstCompile]
    internal partial struct MoveToDestinationJob : IJobEntity
    {
        private const float ArrivedEpsilonSq = 1e-8f;

        public float DeltaTime;

        private void Execute(ref LocalTransform transform, in Destination destination, in MovementSpeed speed)
        {
            float3 toDestination = destination.Value - transform.Position;
            float distanceSq = math.lengthsq(toDestination);

            if (distanceSq < ArrivedEpsilonSq)
            {
                return;
            }

            transform.Rotation = quaternion.LookRotationSafe(toDestination, math.up());

            float distance = math.sqrt(distanceSq);
            float step = speed.Value * DeltaTime;

            transform.Position = step >= distance
                ? destination.Value
                : transform.Position + toDestination * (step / distance);
        }
    }
}
