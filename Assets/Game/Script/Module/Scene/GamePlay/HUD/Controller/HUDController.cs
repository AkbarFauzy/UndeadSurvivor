using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Agate.MVC.Base;
using Roguelike.Message;
using Roguelike.Utility;
using Roguelike.Boot;
using Roguelike.Module.Weapon;

namespace Roguelike.Module.HUD 
{
    public class HUDController : ObjectController<HUDController, HUDModel, IHUDModel, HUDView>
    {
        public override IEnumerator Terminate()
        {
            yield return base.Terminate();
            // Game Over stops time; do not carry that into the next scene.
            Time.timeScale = 1;
        }

        public override void SetView(HUDView view)
        {
            base.SetView(view);
            view.SetCallbacks(PlayTimer, OnGamePause, OnGoToMainMenu);
            Time.timeScale = 1;
            SetPowerUpCard();
        }

        public void SetPowerUpCard()
        {
            for (int i = 0; i < 3; i++)
            {
                GameObject card = GameObject.Instantiate(_view.powerUpCardPrefab, _view.powerUpPanel.transform);
                PowerUpCardView cardView = card.GetComponent<PowerUpCardView>();
                PowerUpCardModel cardModel = new PowerUpCardModel();
                PowerUpCardController cardController = new PowerUpCardController();

                InjectDependencies(cardController);

                cardController.Init(cardModel, cardView, this);
                _model.PowerUpCards.Add(cardController);
            }
        }

        public void OnPlayerLevelUp(PlayerLevelUpMessage message) {
            _model.SetLevel(message.Level);
            if (message.Level < 15)
            {
                // Another level-up while the cards are open waits for its own turn.
                if (_view.powerUpPanel.activeSelf)
                {
                    _model.SetPendingPowerUps(_model.PendingPowerUps + 1);
                    return;
                }
                Publish<ShowPowerUpOptionsMessage>(new ShowPowerUpOptionsMessage());
            }
            else {
                Publish<PlayerRestoreHealthMessage>(new PlayerRestoreHealthMessage());
            }
        }

        public void OnHidePowerUpOptions(HidePowerUpOptionsMessage message) {
            _view.powerUpPanel.SetActive(false);
            Time.timeScale = 1;

            if (_model.PendingPowerUps > 0) {
                _model.SetPendingPowerUps(_model.PendingPowerUps - 1);
                Publish<ShowPowerUpOptionsMessage>(new ShowPowerUpOptionsMessage());
            }
        }

        public void OnPowerUpSelection(PowerUpSelectionMessage message) {
            // Every weapon is at max level, so there is nothing to choose.
            if (message.PowerUpSelection.Length == 0) {
                Publish<PlayerRestoreHealthMessage>(new PlayerRestoreHealthMessage());
                return;
            }

            UpdatePowerUpCard(message.PowerUpSelection);
            _view.powerUpPanel.SetActive(true);
            Time.timeScale = 0;
        }

        private void UpdatePowerUpCard(WeaponController[] weapons)
        {
            for (int i = 0; i < _model.PowerUpCards.Count; i++)
            {
                if (i < weapons.Length)
                {
                    _model.PowerUpCards[i].UpdateCard(weapons[i]);
                }
                else
                {
                    _model.PowerUpCards[i].HideCard();
                }
            }
        }

        public void OnPlayerGainingExp(PlayerGainingExperience message) {
            _view._expBar.fillAmount = (float)message.Exp / (float)message.MaxExp;
        }

        private void PlayTimer() {
            _model.AddTime(Time.deltaTime);
        }

        public void OnGamePause() {
            Publish<ShowGamePauseMessage>(new ShowGamePauseMessage());
        }

        public void OnGameOver(GameOverMessage message)
        {
            Time.timeScale = 0;
            _view.powerUpPanel.SetActive(false);
            _view._gameOverPanel.SetActive(true);
        }

        public void OnGoToMainMenu() {
            SceneLoader.Instance.LoadScene(GameScene.MainMenu);
        }

    }
}

