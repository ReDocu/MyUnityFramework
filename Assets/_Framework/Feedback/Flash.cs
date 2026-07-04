using System.Collections;
using UnityEngine;

namespace Framework.Feedback
{
    /// <summary>
    /// Briefly tints a set of <see cref="SpriteRenderer"/>s (self + optionally children) to a flash
    /// colour, then restores the originals. A generic, decoupled feedback primitive — it knows
    /// nothing about combat; anything (hit, pickup, warning) can call <see cref="StartFlash()"/>.
    /// <para>Modernized from the game-feel/2D-RPG <c>Flash</c>: uses <see cref="SpriteRenderer.color"/>
    /// (URP-safe, no bespoke flash material/shader) instead of swapping whole materials, and
    /// captures the real runtime colours rather than serializing a default.</para>
    /// </summary>
    [DisallowMultipleComponent]
    public class Flash : MonoBehaviour
    {
        [SerializeField] private Color _flashColor = Color.white;
        [SerializeField, Min(0f)] private float _flashTime = 0.1f;
        [SerializeField] private bool _includeChildren = true;
        [Tooltip("Flash on unscaled time so it plays through hit-stop / pause.")]
        [SerializeField] private bool _useUnscaledTime;

        private SpriteRenderer[] _renderers;
        private Color[] _originalColors;
        private Coroutine _routine;

        public bool IsFlashing { get; private set; }

        private void Awake() => CacheRenderers();

        private void CacheRenderers()
        {
            if (_renderers != null) return;
            _renderers = _includeChildren
                ? GetComponentsInChildren<SpriteRenderer>(true)
                : GetComponents<SpriteRenderer>();
            _originalColors = new Color[_renderers.Length];
            for (int i = 0; i < _renderers.Length; i++)
                _originalColors[i] = _renderers[i].color;
        }

        public void StartFlash() => StartFlash(_flashTime);

        public void StartFlash(float duration)
        {
            CacheRenderers();
            if (_renderers.Length == 0) return;
            if (_routine != null) StopCoroutine(_routine);
            _routine = StartCoroutine(FlashRoutine(duration));
        }

        /// <summary>Cancel any active flash and restore original colours immediately.</summary>
        public void StopFlash()
        {
            if (_routine != null) { StopCoroutine(_routine); _routine = null; }
            RestoreColors();
            IsFlashing = false;
        }

        private IEnumerator FlashRoutine(float duration)
        {
            IsFlashing = true;
            for (int i = 0; i < _renderers.Length; i++)
                if (_renderers[i] != null) _renderers[i].color = _flashColor;

            if (_useUnscaledTime) yield return new WaitForSecondsRealtime(duration);
            else yield return new WaitForSeconds(duration);

            RestoreColors();
            IsFlashing = false;
            _routine = null;
        }

        private void RestoreColors()
        {
            if (_renderers == null) return;
            for (int i = 0; i < _renderers.Length; i++)
                if (_renderers[i] != null) _renderers[i].color = _originalColors[i];
        }
    }
}
