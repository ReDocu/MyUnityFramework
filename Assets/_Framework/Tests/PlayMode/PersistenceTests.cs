using System.Collections;
using System.Reflection;
using Framework.Persistence;
using Newtonsoft.Json.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Framework.Tests.PlayMode
{
    // Minimal saveable payload used to prove the capture/restore contract.
    public class IntSaveable : MonoBehaviour, ISaveable
    {
        public int Value;
        public JToken CaptureState() => new JValue(Value);
        public void RestoreState(JToken state) => Value = state.ToObject<int>();
    }

    public class PersistenceTests
    {
        [UnityTest]
        public IEnumerator SaveableEntity_CaptureThenRestore_RoundTrips()
        {
            var go = new GameObject("saveable");
            var entity = go.AddComponent<SaveableEntity>();
            var payload = go.AddComponent<IntSaveable>();
            payload.Value = 7;

            JObject state = entity.CaptureState();
            payload.Value = 0;
            entity.RestoreState(state);

            Assert.AreEqual(7, payload.Value);

            UnityEngine.Object.DestroyImmediate(go);
            yield return null;
        }

        [UnityTest]
        public IEnumerator SaveManager_SaveThenLoad_RoundTripsThroughDisk()
        {
            const string saveFile = "__framework_verify";
            var go = new GameObject("saveable");
            var entity = go.AddComponent<SaveableEntity>();
            // Runtime-created entities have no editor-assigned GUID; set one so it re-binds.
            typeof(SaveableEntity)
                .GetField("_uniqueIdentifier", BindingFlags.Instance | BindingFlags.NonPublic)
                .SetValue(entity, "fw-verify-guid");
            var payload = go.AddComponent<IntSaveable>();
            payload.Value = 123;

            SaveManager.Instance.Save(saveFile);
            payload.Value = 0;
            SaveManager.Instance.Load(saveFile);
            yield return null;

            Assert.AreEqual(123, payload.Value);
            Assert.IsTrue(SaveManager.Instance.SaveExists(saveFile));

            // Cleanup: remove the temp file and the DontDestroyOnLoad singleton.
            SaveManager.Instance.Delete(saveFile);
            UnityEngine.Object.DestroyImmediate(go);
            if (SaveManager.HasInstance)
                UnityEngine.Object.DestroyImmediate(SaveManager.Instance.gameObject);
        }
    }
}
