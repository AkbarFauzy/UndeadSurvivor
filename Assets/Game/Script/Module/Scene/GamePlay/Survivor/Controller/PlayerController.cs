using System.Collections;
using UnityEngine;
using Agate.MVC.Base;
using Roguelike.Message;
using Roguelike.Module.Exp;
using Roguelike.Module.Stats;

namespace Roguelike.Module.Player
{
    public class PlayerController : ObjectController<PlayerController, PlayerModel, IPlayerModel, PlayerView>
    {
        private Rigidbody2D rbody;
        private LevelManagerController _levelManager;
        private StatsController _stats;
        private CircleCollider2D _magnet;
        private Vector2 _direction;

        public override void SetView(PlayerView view)
        {
            base.SetView(view);
            view.SetCallbacks(OnTriggerItem, OnTick);
            rbody = view.gameObject.GetComponent<Rigidbody2D>();
            _model.SetHealth(view.Stats.MaxHealth);
            // Only the Magnet child has a circle collider now; weapons are attached later.
            _magnet = view.GetComponentInChildren<CircleCollider2D>();
            _model.SetMagnetRange(_magnet.radius);
        }

        public void OnMovePlayer(MovePlayerMessage message)
        {
            _direction = message.Direction;
            Move();
        }

        private void Move()
        {
            // A key can be pressed while the scene is still loading.
            if (rbody == null) return;

            rbody.linearVelocity = _direction * _stats.Get(StatType.MoveSpeed, _model.Speed);
        }

        public void OnStatsChanged(StatsChangedMessage message)
        {
            // Whole numbers, so that the health bar shows what the player has.
            _model.ChangeMaxHealth(Mathf.Max(1f, Mathf.Round(_stats.Get(StatType.MaxHealth, _model.BaseMaxHealth))));
            _magnet.radius = _stats.Get(StatType.PickupRange, _model.MagnetRange);
            Move();
        }

        public void OnEnemyDefeated(EnemyDefeatedMessage message)
        {
            Heal(_stats.Get(StatType.HealthOnKill, 0f));
        }

        private void OnTick()
        {
            // Bumping into enemies changes the velocity, so set it again every frame.
            Move();
            Heal(_stats.Get(StatType.HealthRegen, 0f) * Time.deltaTime);
        }

        private void Heal(float amount)
        {
            if (amount <= 0f || _model.CurrentHealth <= 0f) return;
            _model.Heal(amount);
        }

        public void OnPickupExp(PickupExpOrbMessage message)
        {
            if (_model.CurrentHealth <= 0) return;

            _model.AddExperience(_stats.Get(StatType.Experience, message.Experience));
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

            _model.TakeDamage(_stats.Get(StatType.DamageTaken, message.Damage));
            if (_model.CurrentHealth <= 0) {                                    
                if (_view != null) _view.ShowDeath();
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
