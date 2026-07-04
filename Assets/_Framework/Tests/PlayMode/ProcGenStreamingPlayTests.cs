using System.Collections.Generic;
using System.Reflection;
using Framework.Core;
using Framework.Pooling;
using Framework.ProcGen.Streaming;
using NUnit.Framework;
using UnityEngine;
using Random = System.Random;

namespace Framework.Tests.PlayMode
{
    // Chunk content stub: drops one pooled marker per populate so reuse/repopulation is observable.
    public class MarkerChunk : PooledChunk
    {
        public GameObject MarkerPrefab;
        public int PopulateCount;

        protected override void OnPopulate(Random random)
        {
            PopulateCount++;
            SpawnContent(MarkerPrefab, transform.position, Quaternion.identity);
        }
    }

    public class ProcGenStreamingPlayTests
    {
        private GameObject _streamerGO;
        private GameObject _chunkTemplate;
        private GameObject _markerTemplate;
        private GameObject _anchor;

        private static void Set(object obj, string field, object value)
            => obj.GetType().GetField(field, BindingFlags.Instance | BindingFlags.NonPublic).SetValue(obj, value);

        [SetUp]
        public void SetUp()
        {
            _markerTemplate = new GameObject("Marker");
            _chunkTemplate = new GameObject("ChunkTemplate");
            _chunkTemplate.AddComponent<MarkerChunk>().MarkerPrefab = _markerTemplate;
            _anchor = new GameObject("Anchor");
        }

        [TearDown]
        public void TearDown()
        {
            EventBusRegistry.ClearAllBuses();
            if (PoolManager.HasInstance)
                Object.DestroyImmediate(PoolManager.Instance.gameObject);
            foreach (var go in new[] { _streamerGO, _chunkTemplate, _markerTemplate, _anchor })
                if (go != null) Object.DestroyImmediate(go);
        }

        private ChunkStreamer MakeStreamer(int startingChunks, float chunkLength, float moveSpeed)
        {
            _streamerGO = new GameObject("Streamer");
            var streamer = _streamerGO.AddComponent<ChunkStreamer>();
            Set(streamer, "beginOnStart", false);
            Set(streamer, "startingChunkCount", startingChunks);
            Set(streamer, "chunkLength", chunkLength);
            Set(streamer, "moveSpeed", moveSpeed);
            Set(streamer, "recycleAnchor", _anchor.transform);
            streamer.Selector = new CheckpointIntervalChunkSelector(new[] { _chunkTemplate }, null, 0);
            return streamer;
        }

        [Test]
        public void BeginWithSeed_LaysOutStartingChunks_AtChunkLengthIntervals()
        {
            ChunkStreamer streamer = MakeStreamer(4, 10f, 8f);
            streamer.BeginWithSeed(123);

            Assert.IsTrue(streamer.IsRunning);
            Assert.AreEqual(4, streamer.ActiveChunks.Count);
            Assert.AreEqual(4, streamer.ChunksSpawned);
            for (int i = 0; i < 4; i++)
            {
                Assert.AreEqual(i * 10f, streamer.ActiveChunks[i].transform.position.z, 0.001f);
            }
            Assert.AreEqual(1, streamer.ActiveChunks[0].GetComponent<MarkerChunk>().PopulateCount);
        }

        [Test]
        public void Advance_RecyclesBehindAnchor_ReusingPooledChunk_WithRepopulation()
        {
            ChunkStreamer streamer = MakeStreamer(3, 10f, 10f);
            streamer.BeginWithSeed(7);

            var recycled = new List<GameObject>();
            streamer.ChunkRecycled += recycled.Add;

            // dz = 10: chunks 0/10/20 → -10/0/10; the first sits exactly one length behind the anchor.
            streamer.Advance(1f);

            Assert.AreEqual(1, recycled.Count);
            Assert.AreEqual(3, streamer.ActiveChunks.Count, "recycled chunk must be replaced at the end");
            Assert.AreEqual(4, streamer.ChunksSpawned);
            Assert.AreEqual(20f, streamer.ActiveChunks[^1].transform.position.z, 0.001f,
                "replacement appends one chunk length past the last survivor");
            Assert.AreSame(recycled[0], streamer.ActiveChunks[^1],
                "with one free instance in the pool, the recycled chunk itself is reused");

            var marker = streamer.ActiveChunks[^1].GetComponent<MarkerChunk>();
            Assert.AreEqual(2, marker.PopulateCount, "content must re-randomize on reuse, not once in Start");

            int activeMarkers = 0;
            foreach (Transform child in streamer.ActiveChunks[^1].transform)
                if (child.gameObject.activeSelf) activeMarkers++;
            Assert.AreEqual(1, activeMarkers, "old content is cleared on despawn; exactly one fresh marker remains");
        }

        [Test]
        public void SpeedRequests_ViaEventBus_ClampAndRaiseChangedOnce()
        {
            ChunkStreamer streamer = MakeStreamer(1, 10f, 8f);
            Set(streamer, "minMoveSpeed", 2f);
            Set(streamer, "maxMoveSpeed", 20f);
            streamer.BeginWithSeed(1);

            var changes = new List<TrackSpeedChanged>();
            EventBus<TrackSpeedChanged>.Subscribe(changes.Add);

            EventBus<TrackSpeedChangeRequest>.Raise(new TrackSpeedChangeRequest(100f));
            Assert.AreEqual(20f, streamer.MoveSpeed, "clamped to max");
            Assert.AreEqual(1, changes.Count);
            Assert.AreEqual(8f, changes[0].OldSpeed);
            Assert.AreEqual(20f, changes[0].NewSpeed);

            EventBus<TrackSpeedChangeRequest>.Raise(new TrackSpeedChangeRequest(5f));
            Assert.AreEqual(20f, streamer.MoveSpeed);
            Assert.AreEqual(1, changes.Count, "no event when the clamp swallows the change");

            EventBus<TrackSpeedChangeRequest>.Raise(new TrackSpeedChangeRequest(-100f));
            Assert.AreEqual(2f, streamer.MoveSpeed, "clamped to min");
            Assert.AreEqual(2, changes.Count);
        }
    }
}
