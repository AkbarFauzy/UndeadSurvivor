using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using Agate.MVC.Base;

namespace Roguelike.Module.Menu
{
    public class MenuView : BaseView
    {
        [SerializeField]
        private Button _playButton;
        [SerializeField]
        private Button _equipmentButton;
        [SerializeField]
        private Button _settingButton;
        [SerializeField]
        private Button _exitGameButton;

        public void SetCallbacks(UnityAction onPlay, UnityAction onEquipment, UnityAction onSetting, UnityAction onExit)
        {
            _playButton.onClick.RemoveAllListeners();
            _equipmentButton.onClick.RemoveAllListeners();
            _settingButton.onClick.RemoveAllListeners();
            _exitGameButton.onClick.RemoveAllListeners();
            _playButton.onClick.AddListener(onPlay);
            _equipmentButton.onClick.AddListener(onEquipment);
            _settingButton.onClick.AddListener(onSetting);
            _exitGameButton.onClick.AddListener(onExit);
#if UNITY_WEBGL
            // A browser tab cannot be closed from inside the game.
            _exitGameButton.gameObject.SetActive(false);
#endif
        }

    }
}
