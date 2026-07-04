using Newtonsoft.Json.Linq;

namespace Framework.Persistence
{
    /// <summary>
    /// Implement on any component that has state to persist. State is captured to and
    /// restored from a Newtonsoft <see cref="JToken"/> (JSON) — replacing the corpus'
    /// BinaryFormatter approach with a safe, human-readable, forward-compatible format.
    /// </summary>
    public interface ISaveable
    {
        /// <summary>Capture this component's state as a JSON token.</summary>
        JToken CaptureState();

        /// <summary>Restore state previously produced by <see cref="CaptureState"/>.</summary>
        void RestoreState(JToken state);
    }
}
