using Framework.DOTS;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;
using UnityEngine;

namespace Framework.Samples
{
    /// <summary>
    /// Spawns a wandering ECS crowd for the DOTS demo: entities with LocalTransform +
    /// <see cref="Destination"/>/<see cref="MovementSpeed"/>/<see cref="WanderArea"/>, driven by
    /// the auto-created Framework.DOTS systems (per-thread RNG destinations, Burst movement).
    /// <see cref="SpawnInto"/> is the world-injectable verification path; <c>Start</c> targets the
    /// default world.
    /// </summary>
    public sealed class DotsCrowdSpawner : MonoBehaviour
    {
        [SerializeField, Min(1)] private int _count = 400;
        [SerializeField] private Vector2 _areaHalfExtents = new Vector2(20f, 20f);
        [SerializeField] private Vector2 _speedRange = new Vector2(2f, 6f);
        [SerializeField, Min(0f)] private float _arrivalThreshold = 0.5f;
        [SerializeField] private int _seed = 1234;

        /// <summary>Entities created in the default world on Start.</summary>
        public int SpawnedCount { get; private set; }

        private void Start()
        {
            World world = World.DefaultGameObjectInjectionWorld;
            if (world != null) SpawnedCount = SpawnInto(world);
        }

        /// <summary>Deterministically spawn the crowd into <paramref name="world"/>; returns the count.</summary>
        public int SpawnInto(World world)
        {
            EntityManager em = world.EntityManager;
            var archetype = em.CreateArchetype(
                typeof(LocalTransform), typeof(Destination), typeof(MovementSpeed), typeof(WanderArea));

            using NativeArray<Entity> entities = em.CreateEntity(archetype, _count, Allocator.Temp);

            var random = new System.Random(_seed);
            var min = new float3(-_areaHalfExtents.x, 0f, -_areaHalfExtents.y);
            var max = new float3(_areaHalfExtents.x, 0f, _areaHalfExtents.y);

            foreach (Entity entity in entities)
            {
                var position = new float3(
                    Mathf.Lerp(min.x, max.x, (float)random.NextDouble()),
                    0f,
                    Mathf.Lerp(min.z, max.z, (float)random.NextDouble()));

                em.SetComponentData(entity, LocalTransform.FromPosition(position));
                em.SetComponentData(entity, new Destination { Value = position });
                em.SetComponentData(entity, new MovementSpeed
                {
                    Value = Mathf.Lerp(_speedRange.x, _speedRange.y, (float)random.NextDouble())
                });
                em.SetComponentData(entity, new WanderArea
                {
                    Min = min,
                    Max = max,
                    ArrivalThreshold = _arrivalThreshold
                });
            }

            return _count;
        }
    }
}
