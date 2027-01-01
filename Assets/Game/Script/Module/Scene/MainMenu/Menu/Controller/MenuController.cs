using UnityEngine;
using Agate.MVC.Base;
using Roguelike.Message;
using Roguelike.Module.Items;


namespace Roguelike.Module.Menu
{
    public class MenuController : ObjectController<MenuController, MenuView>
    {
        private ItemStashController _stash;

        public override void SetView(MenuView view)
        {
            base.SetView(view);
            view.SetCallbacks(OnPlay, OnShowEquipment, OnShowSetting, OnExit);
            view.SetEquipmentMark(_stash.Model.CanFillEmptySlot);
        }

        public void OnEquipmentClosed(HideEquipmentMessage message)
        {
            _view.SetEquipmentMark(_stash.Model.CanFillEmptySlot);
        }

        private void OnPlay()
        {
            Publish<ShowMapSelectMessage>(new ShowMapSelectMessage());
        }

        private void OnShowEquipment()
        {
            Publish<ShowEquipmentMessage>(new ShowEquipmentMessage());
        }

        private void OnShowSetting()
        {
            Publish<ShowSettingMessage>(new ShowSettingMessage());
        }

        private void OnExit()
        {
            Application.Quit();
        }
    }
}
