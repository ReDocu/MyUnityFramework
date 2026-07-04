using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Framework.UI
{
    /// <summary>
    /// A fill-amount-driven progress/health bar over a uGUI <see cref="Image"/> (type = Filled),
    /// with an optional percentage label. Canonical form synthesized from the corpus'
    /// <c>HealthPresenter</c> (fillAmount) and urts' mask-offset <c>ProgressBar</c> (the SetProgress API).
    /// </summary>
    public sealed class ProgressBar : MonoBehaviour
    {
        [SerializeField] private Image _fillImage;
        [Range(0f, 1f)][SerializeField] private float _value = 1f;
        [Tooltip("Optional label; shows an integer percentage.")]
        [SerializeField] private TMP_Text _label;

        public float Value => _value;

        /// <summary>Set the bar to a 0..1 progress value.</summary>
        public void SetProgress(float progress01)
        {
            _value = Mathf.Clamp01(progress01);
            if (_fillImage != null) _fillImage.fillAmount = _value;
            if (_label != null) _label.text = $"{Mathf.RoundToInt(_value * 100f)}%";
        }

        /// <summary>Set the bar from a current/max pair.</summary>
        public void SetProgress(float current, float max)
            => SetProgress(max <= 0f ? 0f : current / max);
    }
}
