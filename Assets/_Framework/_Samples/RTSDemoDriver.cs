using Framework.BuildingPlacement;
using Framework.Core;
using Framework.Economy;
using Framework.Selection;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Framework.Samples
{
    /// <summary>
    /// Scene orchestrator for the RTS demo: marquee/click selection via
    /// <see cref="SelectionInputController"/>, right-click move commands fanned out through
    /// <see cref="SelectionManager.IssueCommand"/>, and building placement with live resource
    /// costs. Verification paths (<see cref="PlaceImmediately"/>, <see cref="CommandMove"/>) are
    /// public and synchronous, so the demo is checkable with the editor unfocused; device input
    /// in <see cref="Update"/> only makes the same calls interactive.
    /// </summary>
    public sealed class RTSDemoDriver : MonoBehaviour
    {
        [SerializeField] private SelectionManager _selectionManager;
        [SerializeField] private SelectionInputController _selectionInput;
        [SerializeField] private ResourceStoreProvider _storeProvider;
        [SerializeField] private BuildingPlacer _placer;
        [SerializeField] private BuildingDefinitionSO[] _buildings;

        /// <summary>Number of <see cref="BuildingPlacedEvent"/>s observed — a verification counter.</summary>
        public int BuildingsPlaced { get; private set; }

        /// <summary>Number of <see cref="ResourceChange"/> bus events observed — a verification counter.</summary>
        public int ResourceChanges { get; private set; }

        public SelectionManager Selection => _selectionManager;
        public BuildingPlacer Placer => _placer;
        public BuildingDefinitionSO[] Buildings => _buildings;
        public ResourceStore Store => _storeProvider != null ? _storeProvider.Store : null;

        private void OnEnable()
        {
            EventBus<BuildingPlacedEvent>.Subscribe(OnBuildingPlaced);
            EventBus<ResourceChange>.Subscribe(OnResourceChanged);
        }

        private void OnDisable()
        {
            EventBus<BuildingPlacedEvent>.Unsubscribe(OnBuildingPlaced);
            EventBus<ResourceChange>.Unsubscribe(OnResourceChanged);
        }

        /// <summary>Start ghost placement for building [<paramref name="index"/>] (keys 1..N do the same).</summary>
        public void BeginPlacement(int index)
        {
            if (_placer != null && IsValidIndex(index)) _placer.BeginPlacement(_buildings[index]);
        }

        /// <summary>
        /// Synchronous placement for verification: begin + commit at <paramref name="point"/> in one
        /// call. Returns the built instance, or <c>null</c> when a rule (overlap/affordability) refused.
        /// </summary>
        public GameObject PlaceImmediately(int index, Vector3 point)
        {
            if (_placer == null || !IsValidIndex(index)) return null;

            _placer.BeginPlacement(_buildings[index]);
            GameObject built = _placer.Commit(point);
            if (built == null) _placer.Cancel();
            return built;
        }

        /// <summary>Issue a move command at a ground point to the current selection (right-click path).</summary>
        public void CommandMove(Vector3 worldPoint)
        {
            if (_selectionManager != null) _selectionManager.IssueCommand(new SelectionCommandContext(worldPoint));
        }

        private bool IsValidIndex(int index)
        {
            return _buildings != null && index >= 0 && index < _buildings.Length && _buildings[index] != null;
        }

        private void OnBuildingPlaced(BuildingPlacedEvent evt) => BuildingsPlaced++;

        private void OnResourceChanged(ResourceChange evt) => ResourceChanges++;

        private void Update()
        {
            Mouse mouse = Mouse.current;
            Keyboard keyboard = Keyboard.current;
            if (mouse == null) return;

            bool placing = _placer != null && _placer.IsPlacing;

            // Marquee/click selection — suppressed while placing so left-click commits the ghost instead.
            if (_selectionInput != null && !placing)
            {
                bool additive = keyboard != null && keyboard.leftShiftKey.isPressed;
                Vector2 pointer = mouse.position.ReadValue();

                if (mouse.leftButton.wasPressedThisFrame) _selectionInput.BeginDrag(pointer);
                else if (mouse.leftButton.isPressed) _selectionInput.UpdateDrag(pointer);
                else if (mouse.leftButton.wasReleasedThisFrame) _selectionInput.EndDrag(pointer, additive);
            }

            // Right-click: move command at the ground point under the cursor.
            if (!placing && mouse.rightButton.wasPressedThisFrame)
            {
                UnityEngine.Camera cam = UnityEngine.Camera.main;
                if (cam != null)
                {
                    Ray ray = cam.ScreenPointToRay(mouse.position.ReadValue());
                    var ground = new Plane(Vector3.up, Vector3.zero);
                    if (ground.Raycast(ray, out float distance)) CommandMove(ray.GetPoint(distance));
                }
            }

            if (keyboard != null)
            {
                if (keyboard.digit1Key.wasPressedThisFrame) BeginPlacement(0);
                if (keyboard.digit2Key.wasPressedThisFrame) BeginPlacement(1);
            }
        }
    }
}
