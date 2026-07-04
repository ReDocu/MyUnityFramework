using System.Collections;
using System.Reflection;
using Framework.Audio;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Framework.Tests.PlayMode
{
    public class AudioTests
    {
        private AudioClip _clip;
        private SoundSO _sound;

        [SetUp]
        public void SetUp()
        {
            _clip = AudioClip.Create("verify", 4410, 1, 44100, false);
            _sound = ScriptableObject.CreateInstance<SoundSO>();
            // Clip has a private setter ([field: SerializeField]); inject via its backing field.
            typeof(SoundSO)
                .GetField("<Clip>k__BackingField", BindingFlags.Instance | BindingFlags.NonPublic)
                .SetValue(_sound, _clip);
        }

        [TearDown]
        public void TearDown()
        {
            if (AudioManager.HasInstance)
                UnityEngine.Object.DestroyImmediate(AudioManager.Instance.gameObject);
            if (_sound != null) UnityEngine.Object.DestroyImmediate(_sound);
            if (_clip != null) UnityEngine.Object.DestroyImmediate(_clip);
        }

        [UnityTest]
        public IEnumerator Play_ReturnsPooledSource_ConfiguredWithClip()
        {
            AudioSource source = AudioManager.Instance.Play(_sound);
            yield return null;

            Assert.IsNotNull(source, "Play should return a pooled AudioSource for a valid sound.");
            Assert.AreEqual(_clip, source.clip);
        }

        [UnityTest]
        public IEnumerator Play_Null_ReturnsNull()
        {
            AudioSource source = AudioManager.Instance.Play((SoundSO)null);
            yield return null;

            Assert.IsNull(source);
        }
    }
}
