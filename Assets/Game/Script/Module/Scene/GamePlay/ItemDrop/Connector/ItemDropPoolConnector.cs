using Agate.MVC.Base;
using Roguelike.Message;

namespace Roguelike.Module.ItemDrop
{
    public class ItemDropPoolConnector : BaseConnector
    {
        private ItemDropPoolController _itemDropPool;

        protected override void Connect()
        {
            Subscribe<EnemyDefeatedMessage>(_itemDropPool.OnEnemyDefeated);
        }

        protected override void Disconnect()
        {
            Unsubscribe<EnemyDefeatedMessage>(_itemDropPool.OnEnemyDefeated);
        }
    }
}
