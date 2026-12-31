using System.Collections;
using UnityEngine;
using Agate.MVC.Base;
using Agate.MVC.Core;
using Roguelike.Boot;
using Roguelike.Utility;
using Roguelike.Module.Menu;
using Roguelike.Module.GameSetting;
using Roguelike.Module.MapSelect;
using Roguelike.Module.Equipment;


namespace Roguelike.Scene.MainMenu {

    public class MainMenuLauncher : SceneLauncher<MainMenuLauncher, MainMenuView>
    {
        private MenuController _menu;
        private GameSettingController _gameSetting;
        private MapSelectController _mapSelect;
        private EquipmentController _equipment;

        public override string SceneName { get { return GameScene.MainMenu; } }

        protected override IConnector[] GetSceneConnectors()
        {
            return new IConnector[] {
                new MenuConnector(),
                new GameSettingConnector(),
                new MapSelectConnector(),
                new EquipmentConnector()
            };
        }

        protected override IController[] GetSceneDependencies()
        {
            return new IController[] {
                new MenuController(),
                new GameSettingController(),
                new MapSelectController(),
                new EquipmentController()
            };
        }

        protected override IEnumerator InitSceneObject()
        {
            _menu.SetView(_view.MenuView);
            _gameSetting.SetView(_view.GameSettingView);
            _mapSelect.SetView(_view.MapSelectView);
            _equipment.SetView(_view.EquipmentView);
            yield return null;
        }

        protected override IEnumerator LaunchScene()
        {
            yield return null;
        }


    }
}

