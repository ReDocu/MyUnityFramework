using Framework.UI;
using UnityEngine;

namespace Framework.Inventory.UI
{
    /// <summary>
    /// Root equipment panel that rebinds its <see cref="EquipmentSlotUI"/> children whenever
    /// <see cref="Equipment"/> changes. Extends
    /// <see cref="Framework.UI.PresenterBase{TModel}"/> of <see cref="Equipment"/>, generalizing the
    /// per-slot redraw the example scattered across <c>EquipmentSlotUI.Awake/Start</c> into a single
    /// presenter driven by <see cref="Framework.UI.IObservableModel"/>.
    /// </summary>
    public class EquipmentPresenter : PresenterBase<Equipment>
    {
        [Tooltip("The equipment slot views this panel drives.")]
        [SerializeField] private EquipmentSlotUI[] _slots;

        /// <summary>Bind each child slot view to the current equipment model.</summary>
        protected override void Refresh()
        {
            if (Model == null || _slots == null) return;

            foreach (EquipmentSlotUI slot in _slots)
                if (slot != null) slot.Setup(Model);
        }
    }
}
