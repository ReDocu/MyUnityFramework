using Framework.Stats;
using Newtonsoft.Json.Linq;
using NUnit.Framework;
using UnityEngine;

namespace Framework.Tests.EditMode
{
    public class ProgressionTests
    {
        // Builds a Progression asset without an editor authoring step: Player class with
        // ExperienceToLevelUp=[100,200,300] and Health=[10,20,30]. Enum values serialize as ints
        // (Stat.Health=0, Stat.ExperienceToLevelUp=4; CharacterClass.Player=0).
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

        [Test]
        public void GetStat_ReturnsPerLevelValue_AndClampsBeyondRange()
        {
            var progression = BuildProgression();

            Assert.AreEqual(10f, progression.GetStat(Stat.Health, CharacterClass.Player, 1), 1e-4f);
            Assert.AreEqual(20f, progression.GetStat(Stat.Health, CharacterClass.Player, 2), 1e-4f);
            Assert.AreEqual(30f, progression.GetStat(Stat.Health, CharacterClass.Player, 3), 1e-4f);
            Assert.AreEqual(30f, progression.GetStat(Stat.Health, CharacterClass.Player, 9), 1e-4f);

            UnityEngine.Object.DestroyImmediate(progression);
        }

        [Test]
        public void GetLevels_ReturnsCurveLength_AndZeroWhenUndefined()
        {
            var progression = BuildProgression();

            Assert.AreEqual(3, progression.GetLevels(Stat.ExperienceToLevelUp, CharacterClass.Player));
            Assert.AreEqual(0, progression.GetLevels(Stat.Damage, CharacterClass.Player));
            Assert.AreEqual(0, progression.GetLevels(Stat.Health, CharacterClass.Enemy));

            UnityEngine.Object.DestroyImmediate(progression);
        }
    }

    public class ExperienceTests
    {
        [Test]
        public void GainExperience_Accumulates_AndFiresEvent()
        {
            var go = new GameObject("xp");
            var experience = go.AddComponent<Experience>();
            int fired = 0;
            experience.OnExperienceGained += () => fired++;

            experience.GainExperience(30f);
            experience.GainExperience(20f);

            Assert.AreEqual(50f, experience.GetPoints(), 1e-4f);
            Assert.AreEqual(2, fired);

            UnityEngine.Object.DestroyImmediate(go);
        }

        [Test]
        public void SaveState_RoundTripsPoints()
        {
            var go = new GameObject("xp");
            var experience = go.AddComponent<Experience>();
            experience.GainExperience(123f);

            JToken state = experience.CaptureState();

            var go2 = new GameObject("xp2");
            var restored = go2.AddComponent<Experience>();
            restored.RestoreState(state);

            Assert.AreEqual(123f, restored.GetPoints(), 1e-4f);

            UnityEngine.Object.DestroyImmediate(go);
            UnityEngine.Object.DestroyImmediate(go2);
        }
    }
}
