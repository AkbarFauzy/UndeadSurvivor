using Agate.MVC.Base;
using Roguelike.Message;

namespace Roguelike.Module.Equipment
{
    public class EquipmentConnector : BaseConnector
    {
        private EquipmentController _equipment;

        protected override void Connect()
        {
            Subscribe<ShowEquipmentMessage>(_equipment.OnShow);
        }

        protected override void Disconnect()
        {
            Unsubscribe<ShowEquipmentMessage>(_equipment.OnShow);
        }
    }
}
