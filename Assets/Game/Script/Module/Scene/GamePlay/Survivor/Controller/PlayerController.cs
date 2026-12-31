using System.Collections;
using UnityEngine;
using Agate.MVC.Base;
using Roguelike.Message;
using Roguelike.Module.Exp;

namespace Roguelike.Module.Player
{
    public class PlayerController : ObjectController<PlayerController, PlayerModel, IPlayerModel, PlayerView>
    {
        private Rigidbody2D rbody;
        private LevelManagerController _levelManager;

        public override void SetView(PlayerView view)
        {
            base.SetView(view);
            view.SetCallbacks(OnTriggerItem);
            rbody = view.gameObject.GetComponent<Rigidbody2D>();
            _model.SetHealth(view.Stats.MaxHealth);
        }

        public void OnMovePlayer(MovePlayerMessage message)
        {
            Vector2 direction = message.Direction;
            rbody.linearVelocity = direction * _model.Speed;
        }

        public void OnPickupExp(PickupExpOrbMessage message)
        {
            if (_model.CurrentHealth <= 0) return;

            _model.AddExperience(message.Experience);
            while (_model.Experience >= _levelManager.GetXPForLevel(_model.Level)) {
                _model.SubstractExperience(_levelManager.GetXPForLevel(_model.Level));
                _model.LevelUp();
                Publish<PlayerLevelUpMessage>(new PlayerLevelUpMessage(_model.Level));
            }
            Publish<PlayerGainingExperience>(new PlayerGainingExperience(_model.Experience, _levelManager.GetXPForLevel(_model.Level)));
        }

        public void PlayerTakeDamage(PlayerTakeDamageMessage message)
        {
            if (_model.CurrentHealth <= 0) return;
            if (Time.time < _model.InvulnerableUntil) return;

            _model.TakeDamage(message.Damage);
            if (_model.CurrentHealth <= 0) {                                    
                Publish<GameOverMessage>(new GameOverMessage());
                return;
            }

            float duration = _view.Stats.InvulnerabilityDuration;
            _model.SetInvulnerableUntil(Time.time + duration);
            _view.Flash(duration, _view.Stats.FlashInterval);
        }

        public void PlayerRestoreHealth(PlayerRestoreHealthMessage message)
        {
            _model.RestoreMaxHealth();
        }

        private void OnTriggerItem(GameObject triggeredItem) {
            Publish<TriggerItemMessage>(new TriggerItemMessage(triggeredItem));
        }

    }

}
