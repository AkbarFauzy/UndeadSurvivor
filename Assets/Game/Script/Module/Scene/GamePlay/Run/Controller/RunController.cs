using System;
using Agate.MVC.Base;
using Roguelike.Boot;
using Roguelike.Message;
using Roguelike.Module.HUD;
using Roguelike.Module.MapProgress;
using Roguelike.Module.PassiveTree;
using Roguelike.Module.Player;
using Roguelike.Module.Stats;
using Roguelike.Utility;
using UnityEngine;

namespace Roguelike.Module.Run
{
    // Pause, win and loss, and where to go from there.
    public class RunController : ObjectController<RunController, RunModel, IRunModel, RunView>
    {
        private MapProgressController _mapProgress;
        private PassiveTreeController _passiveTree;
        private PlayerController _player;
        private HUDController _hud;
        private StatsController _stats;
        private bool _isLeaving;

        public override void SetView(RunView view)
        {
            MapEffects effects = _mapProgress.Model.Effects;
            _model.SetMap(_mapProgress.Model.Selected.Name, _mapProgress.Model.HasNext, effects.ItemBonus);
            view.SetCallbacks(OnPause, OnResume, OnRetry, OnNextMap, OnMainMenu, OnBack);
            base.SetView(view);
            _stats.AddModifiers(effects.Player);
        }

        public void OnEnemyDefeated(EnemyDefeatedMessage message)
        {
            _model.AddKill();
        }

        public void OnItemFound(ItemFoundMessage message)
        {
            _model.AddItem();
        }

        public void OnGameWon(GameWonMessage message)
        {
            if (End(RunState.Won)) _mapProgress.CompleteSelected();
        }

        public void OnGameOver(GameOverMessage message)
        {
            End(RunState.Lost);
        }

        // The boss and the player can die in the same moment; the first result counts.
        private bool End(RunState result)
        {
            if (_isLeaving || _model.State == RunState.Won || _model.State == RunState.Lost) return false;

            Time.timeScale = 0f;
            _model.SetResult(_player.Model.Level, _hud.Model.Time);
            _model.SetState(result);
            return true;
        }

        private void OnPause()
        {
            // Time is already stopped by the upgrade cards or the passive tree.
            if (_model.State != RunState.Playing || Time.timeScale == 0f) return;

            Time.timeScale = 0f;
            _model.SetResult(_player.Model.Level, _hud.Model.Time);
            _model.SetState(RunState.Paused);
        }

        private void OnResume()
        {
            if (_model.State != RunState.Paused || _isLeaving) return;

            _model.SetState(RunState.Playing);
            Time.timeScale = 1f;
        }

        // Esc closes what is open, or pauses when nothing is.
        private void OnBack()
        {
            if (_passiveTree.Model.IsOpen) _passiveTree.Close();
            else if (_model.State == RunState.Paused) OnResume();
            else OnPause();
        }

        private void OnRetry()
        {
            Leave(() => SceneLoader.Instance.LoadScene(GameScene.GamePlay));
        }

        private void OnNextMap()
        {
            if (_model.State != RunState.Won) return;

            Leave(() =>
            {
                _mapProgress.Select(_mapProgress.Model.SelectedIndex + 1);
                SceneLoader.Instance.LoadScene(GameScene.GamePlay);
            });
        }

        private void OnMainMenu()
        {
            Leave(() => SceneLoader.Instance.LoadScene(GameScene.MainMenu));
        }

        // The scene takes a moment to change; a second tap must not do it twice.
        private void Leave(Action changeScene)
        {
            if (_isLeaving) return;

            _isLeaving = true;
            changeScene();
        }
    }
}
