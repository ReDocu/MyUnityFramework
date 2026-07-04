using System;
using System.Collections;
using Framework.Core;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Framework.SceneFlow
{
    /// <summary>
    /// Async scene-loading service with optional fade and progress reporting — the single
    /// canonical version of the <c>SceneLoader</c> that ~20 example projects each re-implemented.
    /// When a <see cref="Fader"/> exists, single-mode loads are wrapped in a fade-out/fade-in.
    /// </summary>
    public sealed class SceneLoader : PersistentSingleton<SceneLoader>
    {
        [Tooltip("Default fade duration (seconds) for faded transitions.")]
        [SerializeField] private float _fadeTime = 0.5f;

        /// <summary>Raised when a load begins, with the target scene name (or build index as text).</summary>
        public event Action<string> LoadStarted;

        /// <summary>Raised during load with normalized progress in 0..1.</summary>
        public event Action<float> LoadProgress;

        /// <summary>Raised once the target scene is active.</summary>
        public event Action<string> LoadCompleted;

        public bool IsLoading { get; private set; }

        // ---- Public API -----------------------------------------------------

        public Coroutine LoadScene(int buildIndex, bool useFade = true, LoadSceneMode mode = LoadSceneMode.Single)
            => StartCoroutine(LoadRoutine(buildIndex, null, useFade, mode));

        public Coroutine LoadScene(string sceneName, bool useFade = true, LoadSceneMode mode = LoadSceneMode.Single)
            => StartCoroutine(LoadRoutine(-1, sceneName, useFade, mode));

        public Coroutine ReloadActiveScene(bool useFade = true)
            => LoadScene(SceneManager.GetActiveScene().buildIndex, useFade);

        public Coroutine UnloadScene(string sceneName) => StartCoroutine(UnloadRoutine(sceneName));

        // ---- Routines -------------------------------------------------------

        private IEnumerator LoadRoutine(int buildIndex, string sceneName, bool useFade, LoadSceneMode mode)
        {
            if (IsLoading) yield break;
            IsLoading = true;

            string label = sceneName ?? buildIndex.ToString();
            LoadStarted?.Invoke(label);

            bool fade = useFade && mode == LoadSceneMode.Single && Fader.HasInstance;
            if (fade) yield return Fader.Instance.FadeOut(_fadeTime);

            AsyncOperation op = sceneName != null
                ? SceneManager.LoadSceneAsync(sceneName, mode)
                : SceneManager.LoadSceneAsync(buildIndex, mode);

            while (op != null && !op.isDone)
            {
                LoadProgress?.Invoke(op.progress);
                yield return null;
            }
            LoadProgress?.Invoke(1f);

            if (fade) yield return Fader.Instance.FadeIn(_fadeTime);

            IsLoading = false;
            LoadCompleted?.Invoke(label);
        }

        private static IEnumerator UnloadRoutine(string sceneName)
        {
            AsyncOperation op = SceneManager.UnloadSceneAsync(sceneName);
            while (op != null && !op.isDone) yield return null;
        }
    }
}
