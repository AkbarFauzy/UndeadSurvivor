using System.Collections;
using Agate.MVC.Base;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Roguelike.Module.Run
{
    public class RunView : ObjectView<IRunModel>
    {
        [SerializeField] private Button _pauseButton;
        [SerializeField] private GameObject _panel;
        [SerializeField] private TextMeshProUGUI _titleText;
        [SerializeField] private TextMeshProUGUI _statsText;
        [SerializeField] private Button _resumeButton;
        [SerializeField] private Button _nextMapButton;
        [SerializeField] private Button _retryButton;
        [SerializeField] private Button _mainMenuButton;

        // Seconds to watch the last death before the result covers it.
        private const float ResultDelay = 1.3f;

        private UnityAction _onPause;
        private UnityAction _onBack;
        private bool _isResultDelayed;

        public void SetCallbacks(UnityAction onPause, UnityAction onResume, UnityAction onRetry, UnityAction onNextMap, UnityAction onMainMenu, UnityAction onBack)
        {
            _onPause = onPause;
            _onBack = onBack;
            _pauseButton.onClick.AddListener(onPause);
            _resumeButton.onClick.AddListener(onResume);
            _retryButton.onClick.AddListener(onRetry);
            _nextMapButton.onClick.AddListener(onNextMap);
            _mainMenuButton.onClick.AddListener(onMainMenu);
        }

        protected override void InitRenderModel(IRunModel model)
        {
        }

        protected override void UpdateRenderModel(IRunModel model)
        {
            bool isResult = model.State == RunState.Won || model.State == RunState.Lost;
            if (isResult && !_isResultDelayed)
            {
                _isResultDelayed = true;
                StartCoroutine(ShowPanelLater());
            }
            if (!isResult) _panel.SetActive(model.State == RunState.Paused);
            if (model.State == RunState.Playing) return;

            _titleText.text = GetTitle(model.State);
            string itemBonus = model.ItemBonus > 0f ? $" (+{model.ItemBonus:0}%)" : "";
            _statsText.text = $"{model.MapName}\nTime {Mathf.FloorToInt(model.Time / 60f):00}:{Mathf.FloorToInt(model.Time % 60f):00}\nLevel {model.Level}\nKills {model.Kills}   Items {model.ItemsFound}{itemBonus}";
            _resumeButton.gameObject.SetActive(model.State == RunState.Paused);
            _nextMapButton.gameObject.SetActive(model.State == RunState.Won && model.HasNextMap);
        }

        // The game's time is stopped by now, so wait in real time.
        private IEnumerator ShowPanelLater()
        {
            yield return new WaitForSecondsRealtime(ResultDelay);
            _panel.SetActive(true);
        }

        private static string GetTitle(RunState state)
        {
            switch (state)
            {
                case RunState.Won: return "Map cleared";
                case RunState.Lost: return "Game over";
                default: return "Paused";
            }
        }

        private void Update()
        {
            // Hidden while cards, the passive tree or a result are on screen.
            _pauseButton.gameObject.SetActive(Time.timeScale > 0f);

            // The web page covers the game while a phone is held upright.
            if (Application.isMobilePlatform && Screen.height > Screen.width) _onPause?.Invoke();
            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame) _onBack?.Invoke();
        }
    }
}
