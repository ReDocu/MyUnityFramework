using System;
using Framework.Core;
using UnityEngine;

namespace Framework.Selection
{
    /// <summary>
    /// Drop-in default <see cref="ISelectable"/>: toggles a serialized <c>_selectionVisual</c>
    /// GameObject and fires <see cref="OnSelected"/>/<see cref="OnDeselected"/> null-safe.
    /// Generalizes urts' <c>AbstractCommandable</c> selection visual (a URP DecalProjector) into an
    /// engine-neutral GameObject toggle so the module needs no URP dependency, and
    /// RealTimeStrategy-master's <c>Unit</c> UnityEvent hooks into C# <see cref="Action"/> events.
    /// Self-registers into the <see cref="SelectionManager"/> candidate set on <c>OnEnable</c> and
    /// unregisters on <c>OnDisable</c>, replacing RTS' static-despawn-event pruning.
    /// </summary>
    [DisallowMultipleComponent]
    public class SelectableEntity : MonoBehaviour, ISelectable
    {
        [Tooltip("Optional GameObject toggled on while selected (ring, decal, outline). " +
                 "Engine-neutral replacement for urts' URP DecalProjector.")]
        [SerializeField] private GameObject _selectionVisual;

        /// <inheritdoc/>
        public bool IsSelected { get; private set; }

        // Unity overloads '==' so 'this == null' is true after the component is destroyed —
        // guard so the marquee projection never dereferences a dead Transform.
        /// <inheritdoc/>
        public Transform Transform => this == null ? null : transform;

        /// <inheritdoc/>
        public event Action OnSelected;

        /// <inheritdoc/>
        public event Action OnDeselected;

        /// <inheritdoc/>
        public void Select()
        {
            if (IsSelected) return;
            IsSelected = true;
            if (_selectionVisual != null) _selectionVisual.SetActive(true);
            OnSelected?.Invoke();
        }

        /// <inheritdoc/>
        public void Deselect()
        {
            if (!IsSelected) return;
            IsSelected = false;
            if (_selectionVisual != null) _selectionVisual.SetActive(false);
            OnDeselected?.Invoke();
        }

        // Resolve the manager lazily: OnEnable may run before the manager's Awake registers it,
        // so no-op if absent (the manager backfills existing entities in its Awake).
        private void OnEnable()
        {
            if (ServiceLocator.TryGet<SelectionManager>(out var manager))
                manager.RegisterSelectable(this);
        }

        private void OnDisable()
        {
            if (ServiceLocator.TryGet<SelectionManager>(out var manager))
                manager.UnregisterSelectable(this);
        }
    }
}
