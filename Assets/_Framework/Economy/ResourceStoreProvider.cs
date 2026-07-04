using Framework.Core;
using UnityEngine;

namespace Framework.Economy
{
    /// <summary>
    /// Scene-side owner of a <see cref="ResourceStore"/>: seeds starting balances from a serialized
    /// <see cref="ResourceAmount"/> array, registers the store into
    /// <see cref="ServiceLocator"/> in <c>OnEnable</c> and unregisters it in <c>OnDisable</c>, and can
    /// optionally re-broadcast <see cref="ResourceStore.OnResourceChanged"/> onto the Core
    /// <see cref="EventBus{T}"/> for fully decoupled HUD/audit listeners.
    /// <para>
    /// Replaces RealTimeStrategy's Mirror <c>RTSPlayer</c> as the resource holder. Modernized to drop
    /// Mirror/[SyncVar] entirely, own a plain instance store instead of urts-course's static
    /// <c>Supplies</c> dictionaries, and expose the store through the ServiceLocator seam so consumers
    /// never reach into a specific player object. The <see cref="Store"/> is lazily created so it is
    /// safe to read before <c>OnEnable</c> (edit-mode tolerance); nothing static survives domain reload.
    /// </para>
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class ResourceStoreProvider : MonoBehaviour
    {
        [Tooltip("Currencies and amounts this store starts with.")]
        [SerializeField] private ResourceAmount[] _startingBalances;

        [Tooltip("Also re-raise every balance change on the Core EventBus<ResourceChange> for decoupled UI/audit.")]
        [SerializeField] private bool _broadcastOnEventBus = false;

        private ResourceStore _store;

        /// <summary>
        /// The store this provider owns. Lazily created (the <c>_store ??= new(...)</c> idiom) so it is
        /// non-null even if read before the play-mode lifecycle registers it.
        /// </summary>
        public ResourceStore Store => _store ??= new ResourceStore(_startingBalances);

        private void OnEnable()
        {
            // Touch Store to force lazy creation, then publish it for consumers.
            ServiceLocator.Register(Store);
            if (_broadcastOnEventBus) Store.OnResourceChanged += Rebroadcast;
        }

        private void OnDisable()
        {
            if (_store == null) return;

            if (_broadcastOnEventBus) _store.OnResourceChanged -= Rebroadcast;

            ServiceLocator.UnregisterIf(_store);
        }

        private static void Rebroadcast(ResourceChange change) => EventBus<ResourceChange>.Raise(change);
    }
}
