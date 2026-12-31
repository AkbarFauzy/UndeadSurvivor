using System.Collections;
using Agate.MVC.Base;
using Agate.MVC.Core;
using Roguelike.Boot;
using Roguelike.Utility;
using Roguelike.Module.Input;
using Roguelike.Module.Player;
using Roguelike.Module.Exp;
using Roguelike.Module.HUD;
using Roguelike.Module.ObstacleSpawner;
using Roguelike.Module.Arena;
using Roguelike.Module.ItemDrop;
using Roguelike.Module.PassiveTree;
using Roguelike.Module.Run;
using Roguelike.Module.Stats;
using Roguelike.Module.TouchStick;
using Roguelike.Module.EnemySpawner;
using Roguelike.Module.GameplayCamera;
using Roguelike.Module.GameplayAudio;
using Roguelike.Module.Weapon;



namespace Roguelike.Scene.Gameplay
{
    public class GameplayLauncher : SceneLauncher<GameplayLauncher, GameplayView>
    {
        private PlayerController _player;
        private EnemySpawnerController _enemySpawner;
        private ExpOrbPoolController _expOrbPool;
        private LevelManagerController _levelManager;
        private HUDController _hud;
        private CameraController _camera;
        private GameplayAudioController _audio;
        private WeaponManagerController _weaponManager;
        private ObstacleSpawnerController _obstacleSpawner;
        private PassiveTreeController _passiveTree;
        private ArenaController _arena;
        private RunController _run;
        private ItemDropPoolController _itemDropPool;
        private TouchStickController _touchStick;

        public override string SceneName { get { return GameScene.GamePlay; } }

        protected override IConnector[] GetSceneConnectors()
        {
            return new IConnector[] {
               new InputConnector(),
               new PlayerConnector(),
               new EnemySpawnerConnector(),
               new ExpOrbPoolConnector(),
               new HUDConnector(),
               new WeaponManagerConnector(),
               new GameplayAudioConnector(),
               new PassiveTreeConnector(),
               new RunConnector(),
               new ItemDropPoolConnector(),
               new TouchStickConnector(),
            };
        }

        protected override IController[] GetSceneDependencies()
        {
            return new IController[] {
               new InputController(),
               new StatsController(),
               new PlayerController(),
               new ObstacleSpawnerController(),
               new EnemySpawnerController(),
               new ExpOrbPoolController(),
               new LevelManagerController(),
               new HUDController(),
               new CameraController(),
               new GameplayAudioController(),
               new WeaponManagerController(),
               new PassiveTreeController(),
               new ArenaController(),
               new RunController(),
               new ItemDropPoolController(),
               new TouchStickController(),
               new AimController(),
            };
        }

        protected override IEnumerator InitSceneObject()
        {
            _arena.SetView(_view.ArenaView);
            _player.SetView(_view.PlayerView);
            _obstacleSpawner.SetView(_view.ObstacleSpawnerView);
            _enemySpawner.SetView(_view.EnemySpawnerView);
            _audio.SetView(_view.AudioView);
            _expOrbPool.SetView(_view.ExpOrbPoolView);
            _levelManager.SetView(_view.LevelManagerView);
            _hud.SetView(_view.HUDView);
            _camera.SetView(_view.CameraView);
            // Before the weapons, which aim with it.
            _touchStick.SetView(_view.TouchStickView);
            _weaponManager.SetView(_view.WeaponManagerView);
            _passiveTree.SetView(_view.PassiveTreeView);
            // After the player and the weapons: it applies the chosen map modifiers to them.
            _run.SetView(_view.RunView);
            // Last: it applies the worn items to the player and the weapons.
            _itemDropPool.SetView(_view.ItemDropPoolView);
            yield return null;
        }

        protected override IEnumerator LaunchScene()
        {
            yield return null;
        }
    }
}
