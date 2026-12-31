using Agate.MVC.Base;
using Roguelike.Message;

namespace Roguelike.Module.EnemySpawner
{
    public class EnemySpawnerConnector : BaseConnector
    {
        private EnemySpawnerController _enemySpawner;

        protected override void Connect()
        {
            Subscribe<EnemyDefeatedMessage>(_enemySpawner.OnEnemyDied);
            Subscribe<GameOverMessage>(_enemySpawner.OnGameOver);
        }

        protected override void Disconnect()
        {
            Unsubscribe<EnemyDefeatedMessage>(_enemySpawner.OnEnemyDied);
            Unsubscribe<GameOverMessage>(_enemySpawner.OnGameOver);
        }
    }
}
