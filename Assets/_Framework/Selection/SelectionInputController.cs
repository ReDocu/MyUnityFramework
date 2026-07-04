using Framework.Core;
using UnityEngine;

namespace Framework.Selection
{
    /// <summary>
    /// Input-agnostic selection driver: turns screen positions into <see cref="SelectionManager"/> calls,
    /// drives the marquee visual RectTransform, does the single-click raycast, and distinguishes click vs
    /// drag by a pixel threshold. Ports the flow of RealTimeStrategy-master's <c>UnitSelectionHandler</c>
    /// and urts' <c>PlayerInput</c> drag-select, but takes <see cref="Vector2"/> screen positions plus an
    /// explicit <c>additive</c> bool instead of polling <c>Mouse.current</c>/<c>Keyboard.current</c> — so
    /// the module references no input package. A game/sample adapter reads the device (and skips these
    /// calls when the pointer is over UI) and forwards into these methods. The manager is resolved via the
    /// <see cref="ServiceLocator"/>; raycasts/projection use the SAME camera that renders.
    /// </summary>
    [DisallowMultipleComponent]
    public class SelectionInputController : MonoBehaviour
    {
        [Tooltip("Camera used to raycast and project; falls back to Camera.main when unset.")]
        [SerializeField] private UnityEngine.Camera _camera;

        [Tooltip("Layers considered for single-click selection raycasts.")]
        [SerializeField] private LayerMask _selectableMask;

        [Tooltip("Optional full-screen-overlay RectTransform sized to visualize the marquee.")]
        [SerializeField] private RectTransform _marqueeVisual;

        [Tooltip("Start->end pixel distance above which a drag is treated as a marquee (not a click).")]
        [SerializeField, Min(0f)] private float _dragThreshold = 6f;

        private Vector2 _dragStart;
        private bool _dragging;

        /// <summary>Begin a drag at <paramref name="screenPos"/>: record the start and show/zero the marquee.</summary>
        public void BeginDrag(Vector2 screenPos)
        {
            _dragStart = screenPos;
            _dragging = true;
            if (_marqueeVisual != null)
            {
                _marqueeVisual.gameObject.SetActive(true);
                _marqueeVisual.anchoredPosition = screenPos;
                _marqueeVisual.sizeDelta = Vector2.zero;
            }
        }

        /// <summary>Resize the marquee visual to span start..<paramref name="screenPos"/> via <see cref="SelectionBox"/>.</summary>
        public void UpdateDrag(Vector2 screenPos)
        {
            if (!_dragging || _marqueeVisual == null) return;
            Rect rect = SelectionBox.FromCorners(_dragStart, screenPos);
            _marqueeVisual.anchoredPosition = rect.center;
            _marqueeVisual.sizeDelta = rect.size;
        }

        /// <summary>
        /// Finish a drag: hide the marquee, then choose click vs marquee by the pixel
        /// <c>_dragThreshold</c> on the start-&gt;end distance. A click does a single raycast; a marquee
        /// calls <see cref="SelectionManager.SelectInScreenRect"/>.
        /// </summary>
        public void EndDrag(Vector2 screenPos, bool additive)
        {
            _dragging = false;
            if (_marqueeVisual != null) _marqueeVisual.gameObject.SetActive(false);

            if (Vector2.Distance(_dragStart, screenPos) < _dragThreshold)
            {
                TrySelectAtPoint(screenPos, additive);
                return;
            }

            if (!TryGetManager(out var manager)) return;
            var camera = ResolveCamera();
            if (camera == null) return;

            manager.SelectInScreenRect(SelectionBox.FromCorners(_dragStart, screenPos), camera, additive);
        }

        /// <summary>
        /// Raycast <paramref name="screenPos"/> against <c>_selectableMask</c>, resolve an
        /// <see cref="ISelectable"/> via <c>GetComponent</c> (not TryGetComponent — unreliable for
        /// interfaces), and select it. Returns true if a selectable was hit and selected.
        /// </summary>
        public bool TrySelectAtPoint(Vector2 screenPos, bool additive)
        {
            var camera = ResolveCamera();
            if (camera == null) return false;
            if (!TryGetManager(out var manager)) return false;

            Ray ray = camera.ScreenPointToRay(screenPos);
            if (!Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, _selectableMask))
                return false;

            var selectable = hit.collider.GetComponent<ISelectable>();
            if (selectable == null) return false;

            manager.Select(selectable, additive);
            return true;
        }

        private UnityEngine.Camera ResolveCamera()
        {
            if (_camera == null) _camera = UnityEngine.Camera.main;
            return _camera;
        }

        private static bool TryGetManager(out SelectionManager manager)
            => ServiceLocator.TryGet(out manager);
    }
}
