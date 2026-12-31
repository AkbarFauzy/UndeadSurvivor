using Agate.MVC.Base;
using Roguelike.Message;

namespace Roguelike.Module.Run
{
    public class RunConnector : BaseConnector
    {
        private RunController _run;

        protected override void Connect()
        {
            Subscribe<EnemyDefeatedMessage>(_run.OnEnemyDefeated);
            Subscribe<GameWonMessage>(_run.OnGameWon);
            Subscribe<GameOverMessage>(_run.OnGameOver);
        }

        protected override void Disconnect()
        {
            Unsubscribe<EnemyDefeatedMessage>(_run.OnEnemyDefeated);
            Unsubscribe<GameWonMessage>(_run.OnGameWon);
            Unsubscribe<GameOverMessage>(_run.OnGameOver);
        }
    }
}
