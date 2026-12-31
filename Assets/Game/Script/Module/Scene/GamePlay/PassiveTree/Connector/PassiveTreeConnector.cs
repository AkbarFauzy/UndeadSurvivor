using Agate.MVC.Base;
using Roguelike.Message;

namespace Roguelike.Module.PassiveTree
{
    public class PassiveTreeConnector : BaseConnector
    {
        private PassiveTreeController _passiveTree;

        protected override void Connect()
        {
            Subscribe<PlayerLevelUpMessage>(_passiveTree.OnPlayerLevelUp);
        }

        protected override void Disconnect()
        {
            Unsubscribe<PlayerLevelUpMessage>(_passiveTree.OnPlayerLevelUp);
        }
    }
}
