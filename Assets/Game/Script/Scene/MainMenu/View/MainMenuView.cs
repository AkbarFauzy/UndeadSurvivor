using UnityEngine;
using Agate.MVC.Base;
using Roguelike.Module.Menu;
using Roguelike.Module.GameSetting;
using Roguelike.Module.MapSelect;
using Roguelike.Module.Equipment;

namespace Roguelike.Scene.MainMenu
{
    public class MainMenuView : BaseSceneView
    {
        [SerializeField]
        public MenuView MenuView;
        [SerializeField]
        public GameSettingView GameSettingView;
        [SerializeField]
        public MapSelectView MapSelectView;
        [SerializeField]
        public EquipmentView EquipmentView;
    }

}
