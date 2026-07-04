using System.Collections.Generic;
using Newtonsoft.Json.Linq;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Framework.Persistence
{
    /// <summary>
    /// Place on any GameObject whose <see cref="ISaveable"/> components need saving. Owns a
    /// scene-unique GUID (auto-assigned in the editor) used as the save key, so captured
    /// state re-binds to the same object across sessions. Set the id manually only to link
    /// objects across scenes (the player, recurring NPCs); do not set it on a prefab unless
    /// every instance should share state.
    /// <para>Modernized from RPG-master's <c>SaveableEntity</c> (GUID + editor auto-id).</para>
    /// </summary>
    [ExecuteAlways]
    [DisallowMultipleComponent]
    public class SaveableEntity : MonoBehaviour
    {
        [Tooltip("Auto-generated per scene when left empty. Set manually only to link objects " +
                 "across scenes; never set on a prefab unless all instances should be linked.")]
        [SerializeField] private string _uniqueIdentifier = "";

        private static readonly Dictionary<string, SaveableEntity> GlobalLookup = new();

        public string UniqueIdentifier => _uniqueIdentifier;

        /// <summary>Capture every <see cref="ISaveable"/> on this object, keyed by component type.</summary>
        public JObject CaptureState()
        {
            var state = new JObject();
            foreach (ISaveable saveable in GetComponents<ISaveable>())
                state[saveable.GetType().ToString()] = saveable.CaptureState();
            return state;
        }

        /// <summary>Restore state previously produced by <see cref="CaptureState"/>.</summary>
        public void RestoreState(JObject state)
        {
            foreach (ISaveable saveable in GetComponents<ISaveable>())
            {
                string key = saveable.GetType().ToString();
                if (state.TryGetValue(key, out JToken value)) saveable.RestoreState(value);
            }
        }

#if UNITY_EDITOR
        private void Update()
        {
            if (Application.IsPlaying(gameObject)) return;            // runtime: never mutate
            if (string.IsNullOrEmpty(gameObject.scene.path)) return;  // prefab asset, not a scene object

            var serialized = new SerializedObject(this);
            SerializedProperty property = serialized.FindProperty(nameof(_uniqueIdentifier));
            if (string.IsNullOrEmpty(property.stringValue) || !IsUnique(property.stringValue))
            {
                property.stringValue = System.Guid.NewGuid().ToString();
                serialized.ApplyModifiedProperties();
            }
            GlobalLookup[property.stringValue] = this;
        }
#endif

        private bool IsUnique(string candidate)
        {
            if (!GlobalLookup.TryGetValue(candidate, out SaveableEntity other)) return true;
            if (other == this) return true;
            if (other == null) { GlobalLookup.Remove(candidate); return true; }
            if (other.UniqueIdentifier != candidate) { GlobalLookup.Remove(candidate); return true; }
            return false;
        }
    }
}
