using Agate.MVC.Base;
using Roguelike.Message;

namespace Roguelike.Module.TouchStick
{
    public class TouchStickConnector : BaseConnector
    {
        private TouchStickController _touchStick;

        protected override void Connect()
        {
            Subscribe<GameOverMessage>(_touchStick.OnGameOver);
            Subscribe<GameWonMessage>(_touchStick.OnGameWon);
        }

        protected override void Disconnect()
        {
            Unsubscribe<GameOverMessage>(_touchStick.OnGameOver);
            Unsubscribe<GameWonMessage>(_touchStick.OnGameWon);
        }
    }
}
