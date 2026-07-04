using Framework.UI;
using UnityEngine;

namespace Framework.Inventory.UI
{
    /// <summary>
    /// Root inventory panel that spawns one <see cref="InventorySlotUI"/> per inventory slot.
    /// Modernized from RPG-master's GameDev.tv <c>InventoryUI</c>: extends
    /// <see cref="Framework.UI.PresenterBase{TModel}"/> of <see cref="Inventory"/>, so
    /// subscription/unsubscription to <see cref="Inventory.OnInventoryUpdated"/> is handled by the
    /// base via <see cref="Framework.UI.IObservableModel"/> (replacing the manual
    /// <c>inventoryUpdated += Redraw</c> in <c>Awake</c>). <see cref="Refresh"/> rebuilds the slot
    /// views.
    /// </summary>
    public class InventoryPresenter : PresenterBase<Inventory>
    {
        [Tooltip("Slot view prefab instantiated once per inventory slot.")]
        [SerializeField] private InventorySlotUI _slotPrefab;

        /// <summary>Destroy existing slot views and rebuild one per inventory slot.</summary>
        protected override void Refresh()
        {
            if (Model == null || _slotPrefab == null) return;

            foreach (Transform child in transform)
                Destroy(child.gameObject);

            for (int i = 0; i < Model.GetSize(); i++)
            {
                InventorySlotUI slot = Instantiate(_slotPrefab, transform);
                slot.Setup(Model, i);
            }
        }
    }
}
