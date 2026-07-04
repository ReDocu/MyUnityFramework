using UnityEngine;

namespace Framework.Economy
{
    /// <summary>
    /// Identity/key for one currency (minerals, gas, gold, wood). A sealed data
    /// ScriptableObject carrying an optional display name and icon; instances are used as the
    /// dictionary key inside <see cref="ResourceStore"/>, so a single store supports N currencies.
    /// <para>
    /// Generalized from urts-course's <c>SupplySO</c> (used as a dictionary key via
    /// <c>evt.Supply.Equals(mineralsSO)</c> in <c>Supplies.cs</c>) and RealTimeStrategy's single
    /// anonymous <c>int resources</c>. Modernized to a first-class, designer-authored currency
    /// asset following the framework's <c>[field: SerializeField]</c> data-SO convention.
    /// </para>
    /// </summary>
    [CreateAssetMenu(menuName = "Framework/Economy/Resource Type", fileName = "ResourceType")]
    public sealed class ResourceType : ScriptableObject
    {
        /// <summary>Human-readable name for HUD/tooltips; optional.</summary>
        [field: SerializeField] public string DisplayName { get; private set; }

        /// <summary>Icon shown next to the balance in UI; optional.</summary>
        [field: SerializeField] public Sprite Icon { get; private set; }
    }
}
