using System.Collections.Generic;
using Framework.ProcGen.Streaming;
using NUnit.Framework;
using UnityEngine;
using Random = System.Random;

namespace Framework.Tests.EditMode
{
    public class TrackMathTests
    {
        [Test]
        public void NextSpawnZ_EmptyTrack_UsesOrigin()
        {
            Assert.AreEqual(5f, TrackMath.NextSpawnZ(5f, 999f, 0, 10f));
        }

        [Test]
        public void NextSpawnZ_NonEmpty_AppendsOneChunkLength()
        {
            Assert.AreEqual(40f, TrackMath.NextSpawnZ(0f, 30f, 3, 10f));
        }

        [Test]
        public void ShouldRecycle_OnlyOnceFullyBehindAnchor()
        {
            Assert.IsTrue(TrackMath.ShouldRecycle(-10f, 0f, 10f), "exactly one length behind");
            Assert.IsTrue(TrackMath.ShouldRecycle(-10.1f, 0f, 10f));
            Assert.IsFalse(TrackMath.ShouldRecycle(-9.9f, 0f, 10f));
            Assert.IsTrue(TrackMath.ShouldRecycle(-6f, 4f, 10f), "anchor offset respected");
        }

        [Test]
        public void ClampSpeed_RespectsRange()
        {
            Assert.AreEqual(11f, TrackMath.ClampSpeed(8f, 3f, 2f, 20f));
            Assert.AreEqual(20f, TrackMath.ClampSpeed(8f, 100f, 2f, 20f));
            Assert.AreEqual(2f, TrackMath.ClampSpeed(8f, -100f, 2f, 20f));
        }

        [Test]
        public void Step_ScrollsTowardNegativeZ()
        {
            Assert.AreEqual(6f, TrackMath.Step(10f, 8f, 0.5f));
        }
    }

    public class LaneOccupancyTests
    {
        [Test]
        public void OccupiesWithoutReplacement_UntilExhausted()
        {
            var lanes = new LaneOccupancy(-2.5f, 0f, 2.5f);
            var random = new Random(7);
            var picked = new HashSet<int>();

            for (int i = 0; i < 3; i++)
            {
                Assert.IsTrue(lanes.TryOccupyRandomLane(random, out int laneIndex, out float lanePosition));
                Assert.IsTrue(picked.Add(laneIndex), "no lane may be handed out twice");
                Assert.AreEqual(lanes.GetLanePosition(laneIndex), lanePosition);
            }

            Assert.AreEqual(0, lanes.AvailableCount);
            Assert.IsFalse(lanes.TryOccupyRandomLane(random, out _, out _));
        }

        [Test]
        public void Reset_FreesAllLanes()
        {
            var lanes = new LaneOccupancy(-1f, 1f);
            var random = new Random(1);
            lanes.TryOccupyRandomLane(random, out _, out _);
            lanes.TryOccupyRandomLane(random, out _, out _);

            lanes.Reset();
            Assert.AreEqual(2, lanes.AvailableCount);
            Assert.IsTrue(lanes.TryOccupyRandomLane(random, out _, out _));
        }
    }

    public class CheckpointIntervalChunkSelectorTests
    {
        [Test]
        public void EveryNthSpawn_IsCheckpoint_ButNeverTheFirst()
        {
            var chunkA = new GameObject("chunkA");
            var checkpoint = new GameObject("checkpoint");
            try
            {
                var selector = new CheckpointIntervalChunkSelector(new[] { chunkA }, checkpoint, 4);
                var random = new Random(3);

                Assert.AreEqual(chunkA, selector.SelectChunk(0, random), "index 0 is never a checkpoint");
                Assert.AreEqual(chunkA, selector.SelectChunk(3, random));
                Assert.AreEqual(checkpoint, selector.SelectChunk(4, random));
                Assert.AreEqual(chunkA, selector.SelectChunk(5, random));
                Assert.AreEqual(checkpoint, selector.SelectChunk(8, random));
            }
            finally
            {
                Object.DestroyImmediate(chunkA);
                Object.DestroyImmediate(checkpoint);
            }
        }

        [Test]
        public void RandomPick_ComesFromChunkPool_Deterministically()
        {
            var a = new GameObject("a");
            var b = new GameObject("b");
            try
            {
                var selector = new CheckpointIntervalChunkSelector(new[] { a, b }, null, 0);
                var first = new List<string>();
                var second = new List<string>();
                var randomA = new Random(42);
                var randomB = new Random(42);
                for (int i = 0; i < 20; i++)
                {
                    first.Add(selector.SelectChunk(i, randomA).name);
                    second.Add(selector.SelectChunk(i, randomB).name);
                    CollectionAssert.Contains(new[] { "a", "b" }, first[i]);
                }
                CollectionAssert.AreEqual(first, second, "same seed → same sequence");
            }
            finally
            {
                Object.DestroyImmediate(a);
                Object.DestroyImmediate(b);
            }
        }

        [Test]
        public void EmptyChunkPool_FallsBackToCheckpoint_OrNull()
        {
            var checkpoint = new GameObject("checkpoint");
            try
            {
                var withCheckpoint = new CheckpointIntervalChunkSelector(new GameObject[0], checkpoint, 8);
                Assert.AreEqual(checkpoint, withCheckpoint.SelectChunk(1, new Random(1)));

                var bare = new CheckpointIntervalChunkSelector(new GameObject[0]);
                Assert.IsNull(bare.SelectChunk(1, new Random(1)));
            }
            finally
            {
                Object.DestroyImmediate(checkpoint);
            }
        }
    }
}
