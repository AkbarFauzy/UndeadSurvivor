using UnityEngine;
using Agate.MVC.Base;
using Roguelike.Message;


namespace Roguelike.Module.Menu
{
    public class MenuController : ObjectController<MenuController, MenuView>
    {
        public override void SetView(MenuView view)
        {
            base.SetView(view);
            view.SetCallbacks(OnPlay, OnShowEquipment, OnShowSetting, OnExit);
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
