using System.Collections;
using System.Collections.Generic;
using System.IO;
using Framework.Core;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Framework.Persistence
{
    /// <summary>
    /// Disk save/load service. Captures every <see cref="SaveableEntity"/> in the active
    /// scene into a JSON file (keyed by GUID) and restores it, remembering the last saved
    /// scene so a game can resume where it left off. The corpus' one disk-save system
    /// (RPG-master), modernized from BinaryFormatter to Newtonsoft JSON.
    /// </summary>
    public sealed class SaveManager : PersistentSingleton<SaveManager>
    {
        private const string Extension = ".json";
        private const string LastSceneKey = "_lastSceneBuildIndex";

        // ---- File-level API -------------------------------------------------

        /// <summary>Capture the active scene into <paramref name="saveFile"/>, merging with existing state.</summary>
        public void Save(string saveFile)
        {
            JObject state = LoadJson(saveFile);
            CaptureState(state);
            SaveJson(saveFile, state);
        }

        /// <summary>Restore the active scene's objects from <paramref name="saveFile"/>.</summary>
        public void Load(string saveFile) => RestoreState(LoadJson(saveFile));

        /// <summary>Delete a save file if it exists.</summary>
        public void Delete(string saveFile)
        {
            string path = PathFor(saveFile);
            if (File.Exists(path)) File.Delete(path);
        }

        public bool SaveExists(string saveFile) => File.Exists(PathFor(saveFile));

        /// <summary>Enumerate existing save file names (without extension).</summary>
        public IEnumerable<string> ListSaves()
        {
            foreach (string path in Directory.EnumerateFiles(Application.persistentDataPath))
                if (Path.GetExtension(path) == Extension)
                    yield return Path.GetFileNameWithoutExtension(path);
        }

        // ---- Scene-aware load ----------------------------------------------

        /// <summary>Load the last saved scene, then restore its state. Run as a coroutine.</summary>
        public IEnumerator LoadLastScene(string saveFile)
        {
            JObject state = LoadJson(saveFile);
            int buildIndex = SceneManager.GetActiveScene().buildIndex;
            if (state.TryGetValue(LastSceneKey, out JToken token)) buildIndex = token.ToObject<int>();

            yield return SceneManager.LoadSceneAsync(buildIndex);
            RestoreState(state);
        }

        // ---- Capture / restore ---------------------------------------------

        private void CaptureState(JObject state)
        {
            foreach (SaveableEntity entity in FindObjectsByType<SaveableEntity>())
                state[entity.UniqueIdentifier] = entity.CaptureState();
            state[LastSceneKey] = SceneManager.GetActiveScene().buildIndex;
        }

        private void RestoreState(JObject state)
        {
            foreach (SaveableEntity entity in FindObjectsByType<SaveableEntity>())
            {
                string id = entity.UniqueIdentifier;
                if (!string.IsNullOrEmpty(id) && state.TryGetValue(id, out JToken value) && value is JObject obj)
                    entity.RestoreState(obj);
            }
        }

        // ---- Disk I/O -------------------------------------------------------

        private static JObject LoadJson(string saveFile)
        {
            string path = PathFor(saveFile);
            if (!File.Exists(path)) return new JObject();

            using var reader = new JsonTextReader(new StreamReader(path));
            return JObject.Load(reader);
        }

        private static void SaveJson(string saveFile, JObject state)
        {
            string path = PathFor(saveFile);
            using var writer = new JsonTextWriter(new StreamWriter(path)) { Formatting = Formatting.Indented };
            state.WriteTo(writer);
        }

        private static string PathFor(string saveFile) =>
            Path.Combine(Application.persistentDataPath, saveFile + Extension);
    }
}
