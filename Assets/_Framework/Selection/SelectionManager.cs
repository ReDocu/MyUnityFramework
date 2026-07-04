using System;
using System.Collections.Generic;
using Framework.Core;
using UnityEngine;

namespace Framework.Selection
{
    /// <summary>
    /// Instance-scoped owner of the current selection and the world's known selectables. Registered in
    /// the Core <see cref="ServiceLocator"/> (NOT static, NOT a MonoSingleton) so any system resolves it
    /// without <c>FindObjectOfType</c>. Consolidates the state that RealTimeStrategy-master scattered on
    /// <c>UnitSelectionHandler</c> and urts scattered on <c>PlayerInput</c> (list + static Bus plumbing),
    /// replacing both with an instance <see cref="OnSelectionChanged"/> event — no static bus, nothing to
    /// reset. Exposes additive select, a screen-rect marquee (via <see cref="SelectionBox"/>), an optional
    /// <see cref="CanSelect"/> predicate (generalizing RTS ownership filtering), and a movement-free
    /// <see cref="IssueCommand"/> fan-out across the <see cref="ISelectionCommandReceiver"/> seam.
    /// </summary>
    [DisallowMultipleComponent]
    public class SelectionManager : MonoBehaviour
    {
        // Lazily created — reference-type field initializers are unreliable for components added in the
        // editor (the managed constructor may not run), and this keeps the manager usable before Awake.
        private List<ISelectable> _selected;
        private List<ISelectable> SelectedList => _selected ??= new List<ISelectable>();

        private List<ISelectable> _selectables;
        private List<ISelectable> SelectablesList => _selectables ??= new List<ISelectable>();

        private Func<ISelectable, bool> _canSelect;

        /// <summary>The current selection, in selection order. Read-only view over the live list.</summary>
        public IReadOnlyList<ISelectable> Selected => SelectedList;

        /// <summary>Raised after any selection mutation, carrying the read-only current selection.</summary>
        public event Action<IReadOnlyList<ISelectable>> OnSelectionChanged;

        /// <summary>
        /// Predicate gating what may enter the selection (default: everything). Generalizes RTS'
        /// ownership/authority filter without baking Owner/team into the framework. Never null.
        /// </summary>
        public Func<ISelectable, bool> CanSelect
        {
            get => _canSelect ??= _ => true;
            set => _canSelect = value ?? (_ => true);
        }

        private void Awake()
        {
            ServiceLocator.Register(this);

            // Backfill any SelectableEntity whose OnEnable ran before this Awake registered the manager.
            var existing = FindObjectsByType<SelectableEntity>();
            for (int i = 0; i < existing.Length; i++)
                RegisterSelectable(existing[i]);
        }

        private void OnDestroy() => ServiceLocator.UnregisterIf(this);

        /// <summary>Add a selectable to the candidate set consulted by the marquee. Deduplicated.</summary>
        public void RegisterSelectable(ISelectable s)
        {
            if (s == null) return;
            if (!SelectablesList.Contains(s)) SelectablesList.Add(s);
        }

        /// <summary>Remove a selectable from the candidate set and from the live selection if present.</summary>
        public void UnregisterSelectable(ISelectable s)
        {
            if (s == null) return;
            SelectablesList.Remove(s);
            if (SelectedList.Remove(s))
                RaiseSelectionChanged();
        }

        /// <summary>
        /// Select <paramref name="s"/>. When <paramref name="additive"/> is false the existing selection
        /// is cleared first. Blocked by <see cref="CanSelect"/>. Raises <see cref="OnSelectionChanged"/>.
        /// </summary>
        public void Select(ISelectable s, bool additive = false)
        {
            if (s == null || !CanSelect(s)) return;

            if (!additive) DeselectAllInternal();

            if (!SelectedList.Contains(s))
            {
                SelectedList.Add(s);
                s.Select();
            }
            RaiseSelectionChanged();
        }

        /// <summary>Remove <paramref name="s"/> from the selection (no-op if it is not selected).</summary>
        public void Deselect(ISelectable s)
        {
            if (s == null) return;
            if (SelectedList.Remove(s))
            {
                s.Deselect();
                RaiseSelectionChanged();
            }
        }

        /// <summary>
        /// Select every registered selectable whose transform projects inside <paramref name="screenRect"/>
        /// through <paramref name="camera"/>. Points behind the camera (WorldToScreenPoint z &lt;= 0) are
        /// rejected before the containment test — the behind-camera bug both corpora shipped.
        /// </summary>
        public void SelectInScreenRect(Rect screenRect, UnityEngine.Camera camera, bool additive = false)
        {
            if (camera == null) return;

            if (!additive) DeselectAllInternal();

            var candidates = SelectablesList;
            for (int i = 0; i < candidates.Count; i++)
            {
                var s = candidates[i];
                if (s == null) continue;
                var t = s.Transform;
                if (t == null || !CanSelect(s)) continue;

                Vector3 screenPoint = camera.WorldToScreenPoint(t.position);
                if (screenPoint.z <= 0f) continue; // behind the camera — never a valid marquee hit
                if (!SelectionBox.Contains(screenRect, new Vector2(screenPoint.x, screenPoint.y))) continue;

                if (!SelectedList.Contains(s))
                {
                    SelectedList.Add(s);
                    s.Select();
                }
            }
            RaiseSelectionChanged();
        }

        /// <summary>Clear the whole selection (no-op if already empty). Raises <see cref="OnSelectionChanged"/>.</summary>
        public void ClearSelection()
        {
            if (SelectedList.Count == 0) return;
            DeselectAllInternal();
            RaiseSelectionChanged();
        }

        /// <summary>
        /// Fan <paramref name="context"/> out to each selected entity's
        /// <see cref="ISelectionCommandReceiver"/> (resolved via <c>GetComponent</c>). Movement/attack
        /// live in the game-side receiver — the framework never chooses the branch.
        /// </summary>
        public void IssueCommand(in SelectionCommandContext context)
        {
            var list = SelectedList;
            for (int i = 0; i < list.Count; i++)
            {
                var s = list[i];
                var t = s?.Transform;
                if (t == null) continue;

                // GetComponent (not TryGetComponent) — the latter is unreliable for interfaces.
                var receiver = t.GetComponent<ISelectionCommandReceiver>();
                if (receiver != null) receiver.ReceiveCommand(context);
            }
        }

        private void DeselectAllInternal()
        {
            for (int i = SelectedList.Count - 1; i >= 0; i--)
                SelectedList[i]?.Deselect();
            SelectedList.Clear();
        }

        private void RaiseSelectionChanged() => OnSelectionChanged?.Invoke(SelectedList);
    }
}
