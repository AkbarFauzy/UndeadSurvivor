using Agate.MVC.Base;
using Roguelike.Message;

namespace Roguelike.Module.Menu
{
    public class MenuConnector : BaseConnector
    {
        private MenuController _menu;

        protected override void Connect()
        {
            Subscribe<HideEquipmentMessage>(_menu.OnEquipmentClosed);
        }

        protected override void Disconnect()
        {
            Unsubscribe<HideEquipmentMessage>(_menu.OnEquipmentClosed);
        }
    }
}
