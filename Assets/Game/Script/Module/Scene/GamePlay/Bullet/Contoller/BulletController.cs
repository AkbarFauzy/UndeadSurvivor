using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Agate.MVC.Base;
using Roguelike.Module.Enemy;
using Roguelike.Module.TouchStick;

namespace Roguelike.Module.Bullet 
{
    public class BulletController : ObjectController<BulletController, BulletView>
    {
        private BulletPoolController _bulletPool;
        private AimController _aim;
        private int _pierceLeft;

        public void Init(BulletView view, BulletPoolController pool) {
            _bulletPool = pool;
            SetView(view);
        }

        public override void SetView(BulletView view)
        {
            base.SetView(view);
            view.SetCallbacks(OnMoveBullet, OnDespawnBullet, OnEnemyHit);
        }

        private void OnMoveBullet() 
        {
            _pierceLeft = _bulletPool.Model.Pierce;
            Vector2 direction = _aim.GetDirection(_bulletPool.Model.SpawnPoint.position);
            _view.GetComponent<Rigidbody2D>().linearVelocity = direction * 10f;
        }

        private void OnDespawnBullet() 
        {
            _bulletPool.DespawnBullet(_view.gameObject);
        }

        private void OnEnemyHit(EnemyView enemy)
        {
            // Already spent on another enemy in this physics step.
            if (!_view.gameObject.activeSelf) return;

            _bulletPool.Hit(enemy);
            if (_pierceLeft > 0)
            {
                _pierceLeft--;
                return;
            }
            OnDespawnBullet();
        }

    }
}

