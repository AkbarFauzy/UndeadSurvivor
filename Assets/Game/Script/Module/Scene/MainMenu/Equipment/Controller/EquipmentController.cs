using Agate.MVC.Base;
using Roguelike.Message;
using Roguelike.Module.Items;

namespace Roguelike.Module.Equipment
{
    public class EquipmentController : ObjectController<EquipmentController, EquipmentModel, IEquipmentModel, EquipmentView>
    {
        private ItemStashController _stash;

        public override void SetView(EquipmentView view)
        {
            // The view makes one cell per stash place as soon as it gets the model.
            _model.SetItems(_stash.Model.Items, _stash.Model.List.StashSize);
            view.SetCallbacks(OnSelect, OnToggleEquip, OnDestroyItem, OnClose);
            base.SetView(view);
        }

        public void OnShow(ShowEquipmentMessage message)
        {
            _model.SetSelected(null);
            _model.SetIsOpen(true);
        }

        private void OnClose()
        {
            _model.SetIsOpen(false);
            Publish<HideEquipmentMessage>(new HideEquipmentMessage());
        }

        private void OnSelect(Item item)
        {
            _model.SetSelected(item);
        }

        private void OnToggleEquip()
        {
            Item item = _model.Selected;
            if (item == null) return;

            if (item.IsEquipped) _stash.Unequip(item);
            else _stash.Equip(item);
            _model.SetSelected(item);
        }

        // Destroying cannot be undone, so it takes two taps.
        private void OnDestroyItem()
        {
            if (_model.Selected == null) return;
            if (!_model.IsDestroyArmed)
            {
                _model.ArmDestroy();
                return;
            }

            _stash.Remove(_model.Selected);
            _model.SetSelected(null);
        }
    }
}
