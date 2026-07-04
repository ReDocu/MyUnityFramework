using System.Collections.Generic;
using Framework.Core;
using Framework.Economy;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace Framework.BuildingPlacement
{
    /// <summary>
    /// The reusable ghost-lifecycle controller. <see cref="BeginPlacement"/> spawns a ghost;
    /// <c>Update</c> raycasts the floor mask, moves (and optionally <see cref="IGridSnap"/>-snaps) the
    /// ghost, evaluates the <see cref="IPlacementRule"/> list and tints valid/invalid; a left-click
    /// commits (spend + instantiate + raise <see cref="BuildingPlacedEvent"/>), right-click or Escape
    /// cancels. Commit and validity are also exposed as explicit point-argument methods so they are
    /// PlayMode-testable without simulating input.
    /// <para>
    /// Merges RealTimeStrategy's <c>BuildingButton.Update</c>/<c>UpdateBuildingPreview</c>/<c>OnPointerUp</c>
    /// (BuildingButton.cs:35-84) with urts-course's <c>PlayerInput.HandleGhost</c>/<c>ActivateAction</c>
    /// (PlayerInput.cs:117-141,303-330). Modernized to the new Input System, ServiceLocator-resolved
    /// resources (no <c>RTSPlayer</c>/Mirror coupling), a composable rule list, a parameterized shader
    /// tint, and both cancel gestures (Escape + right-click) alongside left-click commit.
    /// </para>
    /// </summary>
    [DisallowMultipleComponent]
    public class BuildingPlacer : MonoBehaviour
    {
        private const float MaxRayDistance = 1000f;

        [Tooltip("Camera used to raycast the cursor onto the floor. Defaults to Camera.main when unset.")]
        [SerializeField] private UnityEngine.Camera _camera;

        [Tooltip("Surfaces the ghost is allowed to follow (the ground).")]
        [SerializeField] private LayerMask _floorMask = ~0;

        [Tooltip("Layers that block placement when they overlap the building footprint.")]
        [SerializeField] private LayerMask _blockingLayers;

        [Tooltip("Overlap query shape used by the built-in overlap rule.")]
        [SerializeField] private OverlapPlacementRule.OverlapStyle _overlapStyle = OverlapPlacementRule.OverlapStyle.Box;

        [Tooltip("Shader color property tinted to show validity (URP Lit uses _BaseColor; Standard uses _Color).")]
        [SerializeField] private string _tintColorProperty = "_BaseColor";

        [Tooltip("Ghost tint when the current position is placeable.")]
        [SerializeField] private Color _validColor = Color.green;

        [Tooltip("Ghost tint when the current position is blocked or unaffordable.")]
        [SerializeField] private Color _invalidColor = Color.red;

        private BuildingDefinitionSO _definition;
        private GameObject _ghost;
        private Renderer _ghostRenderer;
        private MaterialPropertyBlock _propertyBlock;
        private IGridSnap _gridSnap;

        private readonly List<IPlacementRule> _rules = new();
        private OverlapPlacementRule _overlapRule;
        private AffordabilityRule _affordabilityRule;
        private bool _rulesBuilt;

        private int _tintPropertyId;
        private bool _tintPropertyIdResolved;

        /// <summary>True while a definition is selected and a ghost is being positioned.</summary>
        public bool IsPlacing => _definition != null;

        /// <summary>The live ghost instance while placing, or null.</summary>
        public GameObject Ghost => _ghost;

        /// <summary>The validity tint most recently applied to the ghost (green when placeable, red when blocked).</summary>
        public Color CurrentTint { get; private set; }

        private void OnEnable() => ServiceLocator.Register(this);

        private void OnDisable() => ServiceLocator.UnregisterIf(this);

        /// <summary>Begin placing <paramref name="definition"/>: spawns and prepares the ghost preview.</summary>
        public void BeginPlacement(BuildingDefinitionSO definition)
        {
            if (definition == null) return;

            ClearGhost();
            _definition = definition;
            EnsureRules();

            var prefab = definition.GhostOrPrefab;
            if (prefab == null) return;

            _ghost = Instantiate(prefab);
            // The ghost must never fail its own overlap test — disable its colliders so it is invisible
            // to the physics footprint query (RTS avoided this by never testing the preview's collider).
            DisableColliders(_ghost);

            _ghostRenderer = _ghost.GetComponentInChildren<Renderer>();
            // sharedMaterial: assigning .material would clone an instance that is never destroyed,
            // and the per-frame tint goes through a MaterialPropertyBlock anyway.
            if (_ghostRenderer != null && definition.PlacementMaterial != null)
                _ghostRenderer.sharedMaterial = definition.PlacementMaterial;
        }

        /// <summary>
        /// Pure validity query: true when a building may be placed at <paramref name="point"/> —
        /// every <see cref="IPlacementRule"/> passes (an empty rule set with no store ⇒ placeable).
        /// No visual side effects, so it is safe for headless checks and AI planners.
        /// </summary>
        public bool IsPlaceable(Vector3 point)
        {
            if (_definition == null) return false;

            EnsureRules();
            var context = new PlacementContext(point, _definition, ResolveStore());

            for (int i = 0; i < _rules.Count; i++)
                if (!_rules[i].IsSatisfied(context))
                    return false;

            return _gridSnap == null || _gridSnap.IsCellFree(point);
        }

        /// <summary>
        /// Like <see cref="IsPlaceable"/>, but also tints the ghost to reflect the result —
        /// the presentation path used by the live preview.
        /// </summary>
        public bool CanPlace(Vector3 point)
        {
            if (_definition == null) return false;

            bool placeable = IsPlaceable(point);
            ApplyTint(placeable);
            return placeable;
        }

        /// <summary>
        /// Commit the placement at <paramref name="point"/>: validates, spends the cost, instantiates the
        /// real building, raises <see cref="BuildingPlacedEvent"/> and ends placement. Returns the new
        /// instance, or null when the point is invalid, unaffordable, or nothing is being placed.
        /// </summary>
        public GameObject Commit(Vector3 point)
        {
            if (_definition == null) return null;
            if (!CanPlace(point)) return null;

            // Resolve the store lazily at commit time — a ResourceStoreProvider may register after Awake.
            var store = ResolveStore();
            if (store != null && !store.TrySpend(_definition.Cost)) return null;

            var prefab = _definition.Prefab;
            if (prefab == null) return null;

            var instance = Instantiate(prefab, point, Quaternion.identity);
            EventBus<BuildingPlacedEvent>.Raise(new BuildingPlacedEvent(_definition, point, instance));

            ClearGhost();
            _definition = null;
            return instance;
        }

        /// <summary>Cancel the current placement and destroy the ghost. Safe to call when nothing is placing.</summary>
        public void Cancel()
        {
            ClearGhost();
            _definition = null;
        }

        private void Update()
        {
            // Only act while a placement is active; never NRE when idle or headless.
            if (_definition == null || _ghost == null) return;

            var mouse = Mouse.current;
            if (mouse == null) return; // no pointer device (tests / headless)

            if (mouse.rightButton.wasPressedThisFrame || EscapePressed())
            {
                Cancel();
                return;
            }

            var cam = ResolveCamera();
            if (cam == null) return;

            Ray ray = cam.ScreenPointToRay(mouse.position.ReadValue());
            if (!Physics.Raycast(ray, out RaycastHit hit, MaxRayDistance, _floorMask)) return;

            Vector3 point = hit.point;
            if (_gridSnap != null) point = _gridSnap.Snap(point);

            _ghost.transform.position = point;
            bool valid = CanPlace(point); // moves tint into sync with the follow position

            if (valid && mouse.leftButton.wasPressedThisFrame && !PointerOverUI())
                Commit(point);
        }

        private void EnsureRules()
        {
            if (_rulesBuilt) return;
            _rulesBuilt = true;

            _overlapRule ??= new OverlapPlacementRule(_blockingLayers, _overlapStyle);
            _affordabilityRule ??= new AffordabilityRule();
            _rules.Add(_overlapRule);
            _rules.Add(_affordabilityRule);

            // Extra rules and an optional snap may be authored as sibling components.
            // GetComponent(s) — not TryGetComponent — is the reliable path for interface lookups.
            var componentRules = GetComponents<IPlacementRule>();
            for (int i = 0; i < componentRules.Length; i++)
                _rules.Add(componentRules[i]);

            _gridSnap = GetComponent<IGridSnap>();
        }

        private ResourceStore ResolveStore()
            => ServiceLocator.TryGet<ResourceStore>(out var store) ? store : null;

        private UnityEngine.Camera ResolveCamera()
        {
            if (_camera == null) _camera = UnityEngine.Camera.main;
            return _camera;
        }

        private void ApplyTint(bool valid)
        {
            CurrentTint = valid ? _validColor : _invalidColor;
            if (_ghostRenderer == null) return;

            _propertyBlock ??= new MaterialPropertyBlock();
            _ghostRenderer.GetPropertyBlock(_propertyBlock);
            _propertyBlock.SetColor(TintPropertyId, CurrentTint);
            _ghostRenderer.SetPropertyBlock(_propertyBlock);
        }

        private int TintPropertyId
        {
            get
            {
                if (!_tintPropertyIdResolved)
                {
                    _tintPropertyId = Shader.PropertyToID(
                        string.IsNullOrEmpty(_tintColorProperty) ? "_BaseColor" : _tintColorProperty);
                    _tintPropertyIdResolved = true;
                }
                return _tintPropertyId;
            }
        }

        private void ClearGhost()
        {
            if (_ghost != null) Destroy(_ghost);
            _ghost = null;
            _ghostRenderer = null;
        }

        private static bool EscapePressed()
        {
            var keyboard = Keyboard.current;
            return keyboard != null && keyboard.escapeKey.wasPressedThisFrame;
        }

        private static bool PointerOverUI()
            => EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();

        private static void DisableColliders(GameObject root)
        {
            var colliders = root.GetComponentsInChildren<Collider>();
            for (int i = 0; i < colliders.Length; i++) colliders[i].enabled = false;
        }
    }
}
