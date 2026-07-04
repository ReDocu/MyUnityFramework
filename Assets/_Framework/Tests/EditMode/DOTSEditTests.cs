using Framework.DOTS;
using NUnit.Framework;
using Unity.Collections;
using Unity.Core;
using Unity.Entities;
using Unity.Jobs.LowLevel.Unsafe;
using Unity.Mathematics;
using Unity.Transforms;
using Random = Unity.Mathematics.Random;

namespace Framework.Tests.EditMode
{
    /// <summary>
    /// EditMode tests for the Framework.DOTS module: deterministic per-thread RNG streams,
    /// ThreadRandom singleton ownership, lifetime-driven destruction via ECB, and the
    /// destination movement / wander systems, all running in throwaway ECS worlds.
    /// </summary>
    public class DOTSEditTests
    {
        private const uint Seed = 42u;

        // ---------- ThreadRandomUtility ----------

        [Test]
        public void ThreadRandomUtility_CreatesRequestedCount()
        {
            using var randoms = ThreadRandomUtility.CreateRandomArray(Seed, 8, Allocator.Temp);
            Assert.AreEqual(8, randoms.Length);
        }

        [Test]
        public void ThreadRandomUtility_DefaultCount_MatchesThreadIndexCount()
        {
            using var randoms = ThreadRandomUtility.CreateRandomArray(Seed, Allocator.Temp);
            Assert.AreEqual(JobsUtility.ThreadIndexCount, randoms.Length);
        }

        [Test]
        public void ThreadRandomUtility_SameSeed_ProducesIdenticalStreams()
        {
            using var first = ThreadRandomUtility.CreateRandomArray(Seed, 4, Allocator.Temp);
            using var second = ThreadRandomUtility.CreateRandomArray(Seed, 4, Allocator.Temp);

            for (int i = 0; i < first.Length; i++)
            {
                Random a = first[i];
                Random b = second[i];
                Assert.AreEqual(a.NextFloat(), b.NextFloat(), $"stream {i} diverged");
            }
        }

        [Test]
        public void ThreadRandomUtility_DifferentIndices_ProduceDistinctStates()
        {
            using var randoms = ThreadRandomUtility.CreateRandomArray(Seed, 8, Allocator.Temp);

            for (int i = 0; i < randoms.Length; i++)
            {
                Assert.AreNotEqual(0u, randoms[i].state, $"stream {i} has zero state");

                for (int j = i + 1; j < randoms.Length; j++)
                {
                    Assert.AreNotEqual(randoms[i].state, randoms[j].state, $"streams {i} and {j} share state");
                }
            }
        }

        // ---------- ThreadRandomSystem ----------

        [Test]
        public void ThreadRandomSystem_CreatesSingleton_WhenAbsent()
        {
            using var world = new World("DOTSTest");
            world.CreateSystem<ThreadRandomSystem>();

            using var query = world.EntityManager.CreateEntityQuery(typeof(ThreadRandom));
            Assert.AreEqual(1, query.CalculateEntityCount());

            var randoms = query.GetSingleton<ThreadRandom>().Randoms;
            Assert.IsTrue(randoms.IsCreated);
            Assert.AreEqual(JobsUtility.ThreadIndexCount, randoms.Length);
        }

        [Test]
        public void ThreadRandomSystem_LeavesExternalSingleton_Untouched()
        {
            var randoms = ThreadRandomUtility.CreateRandomArray(Seed, Allocator.Persistent);

            var world = new World("DOTSTest");
            world.EntityManager.CreateSingleton(new ThreadRandom { Randoms = randoms });
            world.CreateSystem<ThreadRandomSystem>();

            using (var query = world.EntityManager.CreateEntityQuery(typeof(ThreadRandom)))
            {
                Assert.AreEqual(1, query.CalculateEntityCount(), "system must not create a second singleton");
            }

            world.Dispose();

            // The system never owned the array, so disposing the world must not have disposed it.
            Assert.DoesNotThrow(() => randoms.Dispose());
        }

        // ---------- LifetimeSystem ----------

        [Test]
        public void LifetimeSystem_TicksDown_AndSurvivesWhilePositive()
        {
            using var world = CreateLifetimeWorld(out var sim);
            var em = world.EntityManager;

            var entity = em.CreateEntity();
            em.AddComponentData(entity, new Lifetime { Value = 0.1f });

            Step(world, sim, 0.06f);

            Assert.IsTrue(em.Exists(entity));
            Assert.AreEqual(0.04f, em.GetComponentData<Lifetime>(entity).Value, 1e-4f);
        }

        [Test]
        public void LifetimeSystem_DestroysEntity_WhenExpired()
        {
            using var world = CreateLifetimeWorld(out var sim);
            var em = world.EntityManager;

            var entity = em.CreateEntity();
            em.AddComponentData(entity, new Lifetime { Value = 0.1f });

            Step(world, sim, 0.06f);
            Step(world, sim, 0.06f);

            Assert.IsFalse(em.Exists(entity));
        }

        // ---------- MoveToDestinationSystem ----------

        [Test]
        public void MoveToDestination_MovesTowardTarget_ByStep()
        {
            using var world = CreateMovementWorld(out var sim);
            var em = world.EntityManager;

            var entity = CreateAgent(em, position: float3.zero, destination: new float3(10f, 0f, 0f), speed: 2f);

            Step(world, sim, 0.5f);

            float3 position = em.GetComponentData<LocalTransform>(entity).Position;
            Assert.AreEqual(1f, position.x, 1e-3f);
            Assert.AreEqual(0f, position.y, 1e-3f);
            Assert.AreEqual(0f, position.z, 1e-3f);
        }

        [Test]
        public void MoveToDestination_SnapsToTarget_WhenStepOvershoots()
        {
            using var world = CreateMovementWorld(out var sim);
            var em = world.EntityManager;

            var destination = new float3(0.1f, 0f, 0f);
            var entity = CreateAgent(em, position: float3.zero, destination: destination, speed: 10f);

            Step(world, sim, 0.5f);

            float3 position = em.GetComponentData<LocalTransform>(entity).Position;
            Assert.AreEqual(destination.x, position.x, 1e-6f, "arriving step must snap exactly, never overshoot");
        }

        [Test]
        public void MoveToDestination_FacesMovementDirection()
        {
            using var world = CreateMovementWorld(out var sim);
            var em = world.EntityManager;

            var entity = CreateAgent(em, position: float3.zero, destination: new float3(10f, 0f, 0f), speed: 2f);

            Step(world, sim, 0.5f);

            float3 forward = math.forward(em.GetComponentData<LocalTransform>(entity).Rotation);
            Assert.AreEqual(1f, forward.x, 1e-3f);
        }

        // ---------- RandomDestinationSystem ----------

        [Test]
        public void RandomDestination_RerollsWithinBounds_WhenArrived()
        {
            var randoms = ThreadRandomUtility.CreateRandomArray(Seed, Allocator.Persistent);

            try
            {
                using var world = CreateWanderWorld(randoms, out var sim);
                var em = world.EntityManager;

                var start = new float3(5f, 0f, 5f);
                var entity = CreateAgent(em, position: start, destination: start, speed: 2f);
                em.AddComponentData(entity, new WanderArea
                {
                    Min = float3.zero,
                    Max = new float3(20f, 0f, 20f),
                    ArrivalThreshold = 0.5f
                });

                Step(world, sim, 0.016f);

                float3 destination = em.GetComponentData<Destination>(entity).Value;
                Assert.IsFalse(math.all(destination == start), "arrived entity must get a new destination");
                Assert.GreaterOrEqual(destination.x, 0f);
                Assert.LessOrEqual(destination.x, 20f);
                Assert.AreEqual(0f, destination.y, "flat wander area must keep y at 0");
                Assert.GreaterOrEqual(destination.z, 0f);
                Assert.LessOrEqual(destination.z, 20f);
            }
            finally
            {
                randoms.Dispose();
            }
        }

        [Test]
        public void RandomDestination_KeepsDestination_WhenFar()
        {
            var randoms = ThreadRandomUtility.CreateRandomArray(Seed, Allocator.Persistent);

            try
            {
                using var world = CreateWanderWorld(randoms, out var sim);
                var em = world.EntityManager;

                var destination = new float3(10f, 0f, 10f);
                var entity = CreateAgent(em, position: float3.zero, destination: destination, speed: 2f);
                em.AddComponentData(entity, new WanderArea
                {
                    Min = float3.zero,
                    Max = new float3(20f, 0f, 20f),
                    ArrivalThreshold = 0.5f
                });

                Step(world, sim, 0.016f);

                Assert.IsTrue(math.all(em.GetComponentData<Destination>(entity).Value == destination));
            }
            finally
            {
                randoms.Dispose();
            }
        }

        // ---------- helpers ----------

        private static World CreateLifetimeWorld(out SimulationSystemGroup sim)
        {
            var world = new World("DOTSTest");
            sim = world.GetOrCreateSystemManaged<SimulationSystemGroup>();
            sim.AddSystemToUpdateList(world.GetOrCreateSystemManaged<EndSimulationEntityCommandBufferSystem>());
            sim.AddSystemToUpdateList(world.CreateSystem<LifetimeSystem>());
            sim.SortSystems();
            return world;
        }

        private static World CreateMovementWorld(out SimulationSystemGroup sim)
        {
            var world = new World("DOTSTest");
            sim = world.GetOrCreateSystemManaged<SimulationSystemGroup>();
            sim.AddSystemToUpdateList(world.CreateSystem<MoveToDestinationSystem>());
            sim.SortSystems();
            return world;
        }

        private static World CreateWanderWorld(NativeArray<Random> randoms, out SimulationSystemGroup sim)
        {
            var world = new World("DOTSTest");
            world.EntityManager.CreateSingleton(new ThreadRandom { Randoms = randoms });
            sim = world.GetOrCreateSystemManaged<SimulationSystemGroup>();
            sim.AddSystemToUpdateList(world.CreateSystem<RandomDestinationSystem>());
            sim.SortSystems();
            return world;
        }

        private static Entity CreateAgent(EntityManager em, float3 position, float3 destination, float speed)
        {
            var entity = em.CreateEntity();
            em.AddComponentData(entity, LocalTransform.FromPosition(position));
            em.AddComponentData(entity, new Destination { Value = destination });
            em.AddComponentData(entity, new MovementSpeed { Value = speed });
            return entity;
        }

        private static void Step(World world, SimulationSystemGroup sim, float deltaTime)
        {
            world.SetTime(new TimeData(world.Time.ElapsedTime + deltaTime, deltaTime));
            sim.Update();
        }
    }
}
