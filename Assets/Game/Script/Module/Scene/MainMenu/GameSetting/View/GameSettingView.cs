using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using TMPro;
using Agate.MVC.Base;


namespace Roguelike.Module.GameSetting 
{
    public class GameSettingView : ObjectView<IGameSettingModel>
    {

        [SerializeField]
        private Transform _gameSettingPopUp;
        [SerializeField]
        private Button _backButton;
        [SerializeField]
        private Toggle _bgmToggle;
        [SerializeField]
        private Toggle _sfxToggle;
        [SerializeField]
        private TextMeshProUGUI _bgmText;
        [SerializeField]
        private TextMeshProUGUI _sfxText;


        public void SetCallbacks(UnityAction<bool> onBgmToggle, UnityAction<bool> onSfxToggle)
        {
            _backButton.onClick.RemoveAllListeners();
            _bgmToggle.onValueChanged.RemoveAllListeners();
            _sfxToggle.onValueChanged.RemoveAllListeners();
            _backButton.onClick.AddListener(OnBack);
            _bgmToggle.onValueChanged.AddListener(onBgmToggle);
            _sfxToggle.onValueChanged.AddListener(onSfxToggle);
        }

        public void Show()
        {
            _gameSettingPopUp.gameObject.SetActive(true);
        }

        protected override void InitRenderModel(IGameSettingModel model)
        {
            UpdateRenderModel(model);
        }

        protected override void UpdateRenderModel(IGameSettingModel model)
        {
            _bgmToggle.isOn = model.IsBgmOn;
            _sfxToggle.isOn = model.IsSfxOn;
            _bgmText.text = model.IsBgmOn ? "On" : "Off";
            _sfxText.text = model.IsSfxOn ? "On" : "Off";
        }

        private void OnBack()
        {
            _gameSettingPopUp.gameObject.SetActive(false);
        }
    }

}

