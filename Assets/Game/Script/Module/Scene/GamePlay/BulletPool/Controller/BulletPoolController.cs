using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Agate.MVC.Base;
using Roguelike.Module.Enemy;
using Roguelike.Module.Stats;
using Roguelike.Module.Weapon;

namespace Roguelike.Module.Bullet 
{
    public class BulletPoolController : ObjectController<BulletPoolController, BulletPoolModel, IBulletPoolModel, BulletPoolView>
    {
        private WeaponController _weaponController;

        public void Init(BulletPoolModel model, BulletPoolView view, WeaponController weaponController)
        {
            _model = model;
            _weaponController = weaponController;
            _model.SetBulletDamage(_weaponController.Model.CurrentStat.Damage); 
            SetView(view);
        }

        public override void SetView(BulletPoolView view)
        {
            base.SetView(view);
            InitPoolBullet();
            _view.SetCallbacks(OnSpawnBullet);
        }

        public void OnWeaponLevelUp()
        {
            _model.SetBulletDamage(_weaponController.Model.Damage);
        }

        public void ApplyStats()
        {
            _model.SetFireInterval(1f / _weaponController.GetStat(StatType.AttackSpeed, 1f));
            _model.SetExtraBullets(Mathf.RoundToInt(_weaponController.GetStat(StatType.Projectiles, 0f)));
            _model.SetPierce(Mathf.RoundToInt(_weaponController.GetStat(StatType.Pierce, 0f)));
        }

        public void Hit(EnemyView enemy)
        {
            _weaponController.Hit(enemy, _model.BulletDamage);
        }

        public void InitPoolBullet()
        {
            _model.SetBulletPrefab(_view.BulletPrefab);
            for (int i = 0; i < _model.PoolSize; i++)
            {
                AddBullet();
            }
        }

        private void AddBullet()
        {
            GameObject bulletPrefab = _model.BulletPrefab;
            GameObject bullet = Object.Instantiate(bulletPrefab, _view.transform);
            BulletView bulletView = bullet.GetComponent<BulletView>();
            BulletController bulletController = new BulletController();
            InjectDependencies(bulletController);
            bulletController.Init(bulletView, this);
            DespawnBullet(bullet);
        }

        private void OnSpawnBullet()
        {
            int bullets = 1;
            switch (_weaponController.Model.WeaponLevel) {
                case 2:
                    bullets = 3;
                    break;
                case 3:
                    bullets = 5;
                    break;
            }
            _view.StartCoroutine(ConsecutiveShoot(bullets + _model.ExtraBullets));
        }

        private IEnumerator ConsecutiveShoot(int bulletPerShoot) {
            for (int i = 0; i < bulletPerShoot; i++)
            {
                SpawnBullet();
                yield return new WaitForSeconds(0.2f * _model.FireInterval);
            }
        }

        private void SpawnBullet() {
            // Bonuses can put more bullets in the air than the pool started with.
            if (_model.GetCurrentPoolSize() == 0) AddBullet();
            GameObject bullet = _model.DequeueBullet();
            if (bullet != null)
            {
                bullet.transform.localPosition = _model.SpawnPoint.position;
                bullet.SetActive(true);
            }
        }

        public void DespawnBullet(GameObject bullet)
        { 
            bullet.SetActive(false);
            _model.EnqueueBullet(bullet);
        }

    }
}


