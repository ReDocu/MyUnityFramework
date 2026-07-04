using System.Collections;
using Framework.Core;
using UnityEngine;

namespace Framework.SceneFlow
{
    /// <summary>
    /// Full-screen fade overlay driven by a <see cref="CanvasGroup"/>'s alpha. Persists
    /// across scene loads so it can cover a transition end-to-end. Generalized from
    /// RPG-master's <c>Fader</c>; fades use unscaled delta time so they run while paused.
    /// <para>Place on a full-screen Canvas &gt; CanvasGroup (with an opaque Image) in your
    /// boot scene, or let it be created on demand via <see cref="PersistentSingleton{T}.Instance"/>.</para>
    /// </summary>
    [RequireComponent(typeof(CanvasGroup))]
    public sealed class Fader : PersistentSingleton<Fader>
    {
        private CanvasGroup _canvasGroup;
        private Coroutine _activeFade;

        // Lazily resolved so the fader works even if accessed (via Instance) before its Awake runs.
        private CanvasGroup CanvasGroup => _canvasGroup != null ? _canvasGroup : (_canvasGroup = GetComponent<CanvasGroup>());

        protected override void OnSingletonAwake() => _canvasGroup = GetComponent<CanvasGroup>();

        /// <summary>Instantly hide the screen (fully opaque).</summary>
        public void SetOpaque() => CanvasGroup.alpha = 1f;

        /// <summary>Instantly reveal the screen (fully transparent).</summary>
        public void SetClear() => CanvasGroup.alpha = 0f;

        /// <summary>Fade to opaque (hide) over <paramref name="time"/> seconds.</summary>
        public Coroutine FadeOut(float time) => Fade(1f, time);

        /// <summary>Fade to transparent (reveal) over <paramref name="time"/> seconds.</summary>
        public Coroutine FadeIn(float time) => Fade(0f, time);

        /// <summary>Fade the overlay alpha to <paramref name="target"/>, cancelling any in-progress fade.</summary>
        public Coroutine Fade(float target, float time)
        {
            if (_activeFade != null) StopCoroutine(_activeFade);
            _activeFade = StartCoroutine(FadeRoutine(target, time));
            return _activeFade;
        }

        private IEnumerator FadeRoutine(float target, float time)
        {
            if (time <= 0f)
            {
                CanvasGroup.alpha = target;
                yield break;
            }
            while (!Mathf.Approximately(CanvasGroup.alpha, target))
            {
                CanvasGroup.alpha = Mathf.MoveTowards(CanvasGroup.alpha, target, Time.unscaledDeltaTime / time);
                yield return null;
            }
        }
    }
}
