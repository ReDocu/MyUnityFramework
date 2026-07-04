using System.Text;
using Framework.Core;
using Framework.Economy;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Framework.BuildingPlacement
{
    /// <summary>
    /// Thin UI trigger: on <c>Start</c> it shows the definition's icon and formatted price, and a left
    /// pointer-down begins placement on a <see cref="BuildingPlacer"/> (resolved from a serialized
    /// reference or the <see cref="ServiceLocator"/>). It holds no ghost/validation/commit logic.
    /// <para>
    /// The decoupled, non-networked slice of RealTimeStrategy's monolithic <c>BuildingButton</c>
    /// (icon/price + <c>OnPointerDown</c>, BuildingButton.cs:23-52) and urts-course's UI action button
    /// raising a command-selected event. Modernized to drop the
    /// <c>NetworkClient.connection.identity.GetComponent&lt;RTSPlayer&gt;()</c> coupling — the ghost,
    /// validity and commit responsibilities now live in <see cref="BuildingPlacer"/>.
    /// </para>
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class BuildingButton : MonoBehaviour, IPointerDownHandler
    {
        [Tooltip("The building this button spawns a placement for.")]
        [SerializeField] private BuildingDefinitionSO _definition;

        [Tooltip("Image that displays the building icon.")]
        [SerializeField] private Image _iconImage;

        [Tooltip("Text label that displays the building price.")]
        [SerializeField] private TMP_Text _priceText;

        [Tooltip("Placer that runs the placement; falls back to a ServiceLocator lookup when unset.")]
        [SerializeField] private BuildingPlacer _placer;

        private void Start()
        {
            if (_definition == null) return;

            if (_iconImage != null) _iconImage.sprite = _definition.Icon;
            if (_priceText != null) _priceText.text = FormatPrice(_definition.Cost);
        }

        /// <summary>Left pointer-down begins placement of the configured definition.</summary>
        public void OnPointerDown(PointerEventData eventData)
        {
            if (eventData != null && eventData.button != PointerEventData.InputButton.Left) return;
            if (_definition == null) return;

            var placer = ResolvePlacer();
            if (placer != null) placer.BeginPlacement(_definition);
        }

        private BuildingPlacer ResolvePlacer()
        {
            if (_placer != null) return _placer;
            if (ServiceLocator.TryGet<BuildingPlacer>(out var found)) _placer = found;
            return _placer;
        }

        private static string FormatPrice(ResourceCost cost)
        {
            if (cost.IsFree) return "Free";

            var amounts = cost.Amounts;
            var builder = new StringBuilder();
            for (int i = 0; i < amounts.Length; i++)
            {
                if (i > 0) builder.Append("  ");
                var line = amounts[i];
                builder.Append(line.Amount);
                if (line.Type != null && !string.IsNullOrEmpty(line.Type.DisplayName))
                    builder.Append(' ').Append(line.Type.DisplayName);
            }
            return builder.ToString();
        }
    }
}
