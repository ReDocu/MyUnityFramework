using System.Collections;
using Framework.DOTS;
using NUnit.Framework;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;
using UnityEngine;
using UnityEngine.TestTools;

namespace Framework.Tests.PlayMode
{
    /// <summary>
    /// PlayMode integration tests for Framework.DOTS running against the default world, where
    /// all module systems (and the ThreadRandom singleton) are created automatically.
    /// NOTE: these tests need real frames, so the editor must be focused while they run.
    /// </summary>
    public class DOTSPlayTests
    {
        private const float TimeoutSeconds = 5f;

        [UnityTest]
        public IEnumerator LifetimeEntity_IsDestroyed_InDefaultWorld()
        {
            var world = World.DefaultGameObjectInjectionWorld;
            Assert.IsNotNull(world, "default ECS world should exist in play mode");
            var em = world.EntityManager;

            var entity = em.CreateEntity();
            em.AddComponentData(entity, new Lifetime { Value = 0.05f });

            try
            {
                float deadline = Time.realtimeSinceStartup + TimeoutSeconds;
                while (em.Exists(entity) && Time.realtimeSinceStartup < deadline)
                {
                    yield return null;
                }

                Assert.IsFalse(em.Exists(entity), "expired Lifetime entity should be destroyed");
            }
            finally
            {
                if (em.Exists(entity))
                {
                    em.DestroyEntity(entity);
                }
            }
        }

        [UnityTest]
        public IEnumerator WanderingAgent_GetsDestinationAndMoves_InDefaultWorld()
        {
            var world = World.DefaultGameObjectInjectionWorld;
            Assert.IsNotNull(world, "default ECS world should exist in play mode");
            var em = world.EntityManager;

            var entity = em.CreateEntity();
            em.AddComponentData(entity, LocalTransform.FromPosition(float3.zero));
            em.AddComponentData(entity, new Destination { Value = float3.zero });
            em.AddComponentData(entity, new MovementSpeed { Value = 5f });
            em.AddComponentData(entity, new WanderArea
            {
                Min = new float3(-50f, 0f, -50f),
                Max = new float3(50f, 0f, 50f),
                ArrivalThreshold = 0.5f
            });

            try
            {
                float deadline = Time.realtimeSinceStartup + TimeoutSeconds;
                float3 position = float3.zero;
                while (Time.realtimeSinceStartup < deadline)
                {
                    yield return null;
                    position = em.GetComponentData<LocalTransform>(entity).Position;
                    if (math.length(position) > 0.01f)
                    {
                        break;
                    }
                }

                Assert.Greater(math.length(position), 0.01f,
                    "agent should receive a random destination and start moving");
            }
            finally
            {
                if (em.Exists(entity))
                {
                    em.DestroyEntity(entity);
                }
            }
        }
    }
}
