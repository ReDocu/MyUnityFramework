using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using Framework.Stats;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Framework.Tests.PlayMode
{
    public class StubModifierProvider : MonoBehaviour, IModifierProvider
    {
        public IEnumerable<float> GetAdditiveModifiers(Stat stat)
        {
            if (stat == Stat.Health) yield return 5f;
        }

        public IEnumerable<float> GetPercentageModifiers(Stat stat)
        {
            if (stat == Stat.Health) yield return 100f;
        }
    }

    public class StatsPlayTests
    {
        private static Progression BuildProgression()
        {
            var progression = ScriptableObject.CreateInstance<Progression>();
            const string json =
                "{\"_characterClasses\":[{\"Class\":0,\"Stats\":[" +
                "{\"Stat\":4,\"Levels\":[100,200,300]}," +
                "{\"Stat\":0,\"Levels\":[10,20,30]}]}]}";
            JsonUtility.FromJsonOverwrite(json, progression);
            return progression;
        }

        private static void SetPrivate(object obj, string field, object value)
            => obj.GetType().GetField(field, BindingFlags.Instance | BindingFlags.NonPublic).SetValue(obj, value);

        [UnityTest]
        public IEnumerator BaseStats_LevelsUp_WhenExperienceCrossesThreshold()
        {
            var go = new GameObject("character");
            var experience = go.AddComponent<Experience>();
            var stats = go.AddComponent<BaseStats>();
            var progression = BuildProgression();
            SetPrivate(stats, "_progression", progression);
            yield return null; // Start forces the level to initialize

            Assert.AreEqual(1, stats.GetLevel());

            int leveled = 0;
            stats.OnLevelUp += () => leveled++;

            experience.GainExperience(150f); // past level-1 threshold (100), below level-2 (200)

            Assert.AreEqual(2, stats.GetLevel());
            Assert.AreEqual(1, leveled);
            Assert.AreEqual(20f, stats.GetStat(Stat.Health), 1e-4f); // level-2 Health value

            UnityEngine.Object.DestroyImmediate(go);
            UnityEngine.Object.DestroyImmediate(progression);
        }

        [UnityTest]
        public IEnumerator BaseStats_AppliesAdditiveAndPercentageModifiers()
        {
            var go = new GameObject("character");
            var stats = go.AddComponent<BaseStats>();
            go.AddComponent<StubModifierProvider>();
            var progression = BuildProgression();
            SetPrivate(stats, "_progression", progression);
            SetPrivate(stats, "_useModifiers", true);
            yield return null;

            // level-1 Health base 10, +5 additive, +100% => (10 + 5) * 2 = 30
            Assert.AreEqual(30f, stats.GetStat(Stat.Health), 1e-4f);

            UnityEngine.Object.DestroyImmediate(go);
            UnityEngine.Object.DestroyImmediate(progression);
        }
    }
}
