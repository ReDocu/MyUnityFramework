using Framework.Audio;
using Framework.Input;
using Framework.Persistence;
using Newtonsoft.Json.Linq;
using NUnit.Framework;
using UnityEngine;

namespace Framework.Tests.EditMode
{
    // ---- JTokenExtensions ---------------------------------------------------

    public class JTokenExtensionsTests
    {
        [Test]
        public void Vector3_RoundTripsThroughJson()
        {
            var v = new Vector3(1.5f, -2.25f, 3.75f);
            Vector3 result = v.ToToken().ToVector3();

            Assert.AreEqual(v.x, result.x, 1e-4f);
            Assert.AreEqual(v.y, result.y, 1e-4f);
            Assert.AreEqual(v.z, result.z, 1e-4f);
        }

        [Test]
        public void Quaternion_RoundTripsThroughJson()
        {
            Quaternion q = Quaternion.Euler(15, 30, 45);
            Quaternion result = q.ToToken().ToQuaternion();

            Assert.AreEqual(q.x, result.x, 1e-4f);
            Assert.AreEqual(q.y, result.y, 1e-4f);
            Assert.AreEqual(q.z, result.z, 1e-4f);
            Assert.AreEqual(q.w, result.w, 1e-4f);
        }

        [Test]
        public void MalformedToken_FallsBackToDefaults()
        {
            JToken bad = new JValue(5);
            Assert.AreEqual(Vector3.zero, bad.ToVector3());
            Assert.AreEqual(Quaternion.identity, bad.ToQuaternion());
        }
    }

    // ---- Audio ScriptableObjects -------------------------------------------

    public class AudioDataTests
    {
        [Test]
        public void SoundSO_HasSaneDefaults_AndResolvesPitch()
        {
            var sound = ScriptableObject.CreateInstance<SoundSO>();

            Assert.AreEqual(SoundSO.AudioChannel.Sfx, sound.Channel);
            Assert.AreEqual(1f, sound.Volume, 1e-4f);
            Assert.AreEqual(1f, sound.Pitch, 1e-4f);
            // RandomizePitch defaults false -> ResolvePitch returns exactly Pitch.
            Assert.AreEqual(1f, sound.ResolvePitch(), 1e-4f);

            UnityEngine.Object.DestroyImmediate(sound);
        }

        [Test]
        public void SoundsCollection_ReturnsFalse_ForUnknownId()
        {
            var collection = ScriptableObject.CreateInstance<SoundsCollectionSO>();

            Assert.IsFalse(collection.TryGet("missing", out SoundSO[] sounds));
            Assert.IsNull(sounds);
            Assert.IsNull(collection.Get("missing"));

            UnityEngine.Object.DestroyImmediate(collection);
        }
    }

    // ---- Input reader defaults ---------------------------------------------

    public class GameplayInputReaderTests
    {
        [Test]
        public void UnconfiguredReader_ReportsNeutralInput()
        {
            var reader = ScriptableObject.CreateInstance<GameplayInputReader>();

            Assert.AreEqual(Vector2.zero, reader.MoveInput);
            Assert.AreEqual(Vector2.zero, reader.LookInput);
            Assert.IsFalse(reader.IsSprinting);
            Assert.IsFalse(reader.IsCrouching);

            UnityEngine.Object.DestroyImmediate(reader);
        }
    }
}
