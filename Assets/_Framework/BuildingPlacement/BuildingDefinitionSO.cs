using Framework.Economy;
using UnityEngine;

namespace Framework.BuildingPlacement
{
    /// <summary>
    /// Sealed data ScriptableObject describing one placeable building: its real <see cref="Prefab"/>,
    /// an optional <see cref="GhostPrefab"/> (falls back to the real prefab), a UI <see cref="Icon"/>,
    /// a multi-currency <see cref="ResourceCost"/>, an optional <see cref="PlacementMaterial"/> for the
    /// ghost, and the overlap-test <see cref="OverlapExtents"/> (stored as HALF-extents).
    /// <para>
    /// Consolidates RealTimeStrategy's <c>Building</c> data holder (buildingPreview/icon/id/price on a
    /// NetworkBehaviour prefab, Building.cs:9-12), urts-course's <c>BuildingSO.PlacementMaterial</c>
    /// (BuildingSO.cs:8) and <c>SupplyCostSO</c> cost into a single sealed asset. Modernized to drop the
    /// network component, generalize the single <c>int price</c> to a <see cref="ResourceCost"/>, and use
    /// the framework's <c>[field: SerializeField]</c> data-SO convention.
    /// </para>
    /// </summary>
    [CreateAssetMenu(menuName = "Framework/BuildingPlacement/Building Definition", fileName = "BuildingDefinition")]
    public sealed class BuildingDefinitionSO : ScriptableObject
    {
        /// <summary>The real building instantiated on a successful commit.</summary>
        [field: SerializeField] public GameObject Prefab { get; private set; }

        /// <summary>Optional translucent preview instantiated during placement; falls back to <see cref="Prefab"/> when unset.</summary>
        [field: SerializeField] public GameObject GhostPrefab { get; private set; }

        /// <summary>Icon shown on the spawning <see cref="BuildingButton"/>; optional.</summary>
        [field: SerializeField] public Sprite Icon { get; private set; }

        /// <summary>What this building costs across any mix of currencies.</summary>
        [field: SerializeField] public ResourceCost Cost { get; private set; }

        /// <summary>Optional material applied to the ghost renderer while placing (translucent/holographic look).</summary>
        [field: SerializeField] public Material PlacementMaterial { get; private set; }

        /// <summary>
        /// HALF-extents of the overlap box tested for placement validity — Unity's
        /// <c>Physics.CheckBox</c>/<c>OverlapBox</c> take half sizes, so this field is already halved.
        /// </summary>
        [field: SerializeField] public Vector3 OverlapExtents { get; private set; } = Vector3.one;

        /// <summary>The prefab to show as the ghost — <see cref="GhostPrefab"/> when set, otherwise the real <see cref="Prefab"/>.</summary>
        public GameObject GhostOrPrefab => GhostPrefab != null ? GhostPrefab : Prefab;
    }
}
