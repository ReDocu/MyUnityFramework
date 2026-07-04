using Framework.Core;
using Framework.Persistence;
using Framework.SceneFlow;
using UnityEngine;

namespace Framework.Samples
{
    /// <summary>
    /// Boots the Phase 1 demo: registers the tracker in the Core <see cref="ServiceLocator"/>,
    /// reveals the scene with a SceneFlow <see cref="Fader"/> fade-in, and loads the persisted
    /// spawn total via the Persistence <see cref="SaveManager"/>. Saves on quit. Shows how the
    /// foundation modules bootstrap a scene.
    /// </summary>
    public sealed class Phase1DemoBootstrap : MonoBehaviour
    {
        [SerializeField] private SpawnTracker _tracker;
        [SerializeField] private float _fadeInTime = 1f;
        [SerializeField] private string _saveFile = "phase1_demo";

        private void Start()
        {
            if (_tracker != null) ServiceLocator.Register(_tracker);

            Fader fader = Fader.Instance;
            fader.SetOpaque();
            fader.FadeIn(_fadeInTime);

            if (SaveManager.Instance.SaveExists(_saveFile))
                SaveManager.Instance.Load(_saveFile);
        }

        /// <summary>Persist the current spawn total to disk (JSON).</summary>
        public void Save() => SaveManager.Instance.Save(_saveFile);

        // Guard with HasInstance: during teardown a PersistentSingleton's Instance returns null
        // (it must not resurrect itself while quitting).
        private void OnApplicationQuit()
        {
            if (SaveManager.HasInstance) SaveManager.Instance.Save(_saveFile);
        }
    }
}
