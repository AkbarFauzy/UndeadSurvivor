using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Agate.MVC.Base;
using Roguelike.Message;
using Roguelike.Module.EnemySpawner;

namespace Roguelike.Module.Enemy {
    public class EnemyController : ObjectController<EnemyController, EnemyModel, IEnemyModel, EnemyView>
    {
        private Animator _anim;

        public void Init(EnemyModel model, EnemyView view, EnemySpawnerController enemySpawner)
        {
            _model = model;
            SetView(view);
            _model.ResetHealth();
            _anim = _view.gameObject.GetComponent<Animator>();
        }

        public override IEnumerator Finalize()
        {
            yield return base.Finalize();
        }

        public override void SetView(EnemyView view)
        {
            base.SetView(view);
            view.SetCallbacks(OnTakeDamage, OnMove, OnDamagingPlayer, OnTick);
            view.SetEffectCallbacks(_model.Burn, _model.Chill);
        }

        private void OnMove(Transform playerPosition)
        {
            Vector2 position = _view.transform.position;
            Vector2 target = playerPosition.position;
            if (_view.TouchedSolid.HasValue)
            {
                // Step sideways around a solid prop that is in the way, on the side the enemy is already on.
                Vector2 toPlayer = target - position;
                Vector2 fromSolid = position - _view.TouchedSolid.Value;
                Vector2 side = Vector2.Perpendicular(toPlayer);
                if (Vector2.Dot(side, fromSolid) < 0f) side = -side;
                if (Vector2.Dot(toPlayer, fromSolid) < 0f) target = position + side;
            }
            Vector2 pos = Vector2.MoveTowards(position, target, _model.MoveSpeed * Time.fixedDeltaTime);
            _view.rbody.MovePosition(pos);
        }

        private void OnTakeDamage(float damage) 
        {
            _model.TakeDamage(damage);
            _anim.SetTrigger("Hit");
            DieWithoutHealth();
        }

        private void OnTick()
        {
            if (!_model.IsBurning && !_model.IsChilled) return;

            _model.PassEffectTime(Time.deltaTime);
            DieWithoutHealth();
        }

        private void DieWithoutHealth()
        {
            if (_model.Health > 0) return;

            OnEnemyDied(_view.gameObject);
            _model.ResetHealth();
        }

        private void OnDamagingPlayer() {
            Publish<PlayerTakeDamageMessage>(new PlayerTakeDamageMessage(_model.Damage));
        }

        private void OnEnemyDied(GameObject enemy) {
            Publish<EnemyDefeatedMessage>(new EnemyDefeatedMessage(enemy, _model.Exp, _model.IsRespawn));
        }
    }
}


