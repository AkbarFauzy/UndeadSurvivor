using Agate.MVC.Base;
using Roguelike.Message;

namespace Roguelike.Module.MapSelect
{
    public class MapSelectConnector : BaseConnector
    {
        private MapSelectController _mapSelect;

        protected override void Connect()
        {
            Subscribe<ShowMapSelectMessage>(_mapSelect.OnShow);
        }

        protected override void Disconnect()
        {
            Unsubscribe<ShowMapSelectMessage>(_mapSelect.OnShow);
        }
    }
}
