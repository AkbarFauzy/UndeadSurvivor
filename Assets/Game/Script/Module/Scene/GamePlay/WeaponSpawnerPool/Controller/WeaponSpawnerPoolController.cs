using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Agate.MVC.Base;
using Roguelike.Module.Enemy;
using Roguelike.Utility;

namespace Roguelike.Module.Weapon { 
    public class WeaponSpawnerPoolController : ObjectController<WeaponSpawnerPoolController, WeaponSpawnerPoolModel, IWeaponSpawnerPoolModel, WeaponSpawnerPoolView>
    {
        private WeaponController _weaponController;
        public void Init(WeaponSpawnerPoolModel model, WeaponSpawnerPoolView view, WeaponController weaponController)
        {
            _model = model;
            _weaponController = weaponController;
            _model.SetObjectDamage(_weaponController.Model.CurrentStat.Damage);
            _model.SetPoolSize(_weaponController.Model.CurrentStat.NumberOfInstance);
            _model.SetObjectOnFieldCount(_weaponController.Model.CurrentStat.NumberOfInstance);
            SetView(view);
        }

        public override void SetView(WeaponSpawnerPoolView view)
        {
            base.SetView(view);
            AddPoolObjects(_model.PoolSize);
            _view.SetCallbacks(OnSpawnBullet);
        }

        public void OnWeaponLevelUp()
        {
            int addedObjects = _weaponController.Model.CurrentStat.NumberOfInstance - _model.PoolSize;
            _model.SetObjectDamage(_weaponController.Model.Damage);
            if (addedObjects > 0)
            {
                _model.SetPoolSize(_model.PoolSize + addedObjects);
                _model.SetObjectOnFieldCount(_model.ObjectOnFieldCount + addedObjects);
                AddPoolObjects(addedObjects);
            }
        }

        public void SetSpawnSpeed(float speed)
        {
            _model.SetSpawnSpeed(speed);
        }

        private void AddPoolObjects(int count)
        {
            for (int i = 0; i < count; i++)
            {
                GameObject objectPrefab = _view.ObjectPrefab;
                GameObject objectInstance = Object.Instantiate(objectPrefab, _view.transform);

                switch (_weaponController.Model.WeaponName)
                {
                    case WeaponName.LandMine:
                        LandmineView landmineView = objectInstance.GetComponent<LandmineView>();
                        LandmineController landmineController = new LandmineController();
                        InjectDependencies(landmineController);
                        landmineController.Init(landmineView, this);
                        break;
                    default:
                        break;
                }

                DespawnObject(objectInstance);
            }
        }

        public void Hit(EnemyView enemy)
        {
            _weaponController.Hit(enemy, _model.ObjectDamage);
        }

        private void OnSpawnBullet()
        {
            SpawnObject();
        }

        private void SpawnObject()
        {
            GameObject bullet = _model.DequeueBullet();
            if (bullet == null) return;

            bullet.transform.position = _model.SpawnPoint.position;
            bullet.SetActive(true);
        }

        public void DespawnObject(GameObject bullet)
        {
            bullet.SetActive(false);
            _model.EnqueueBullet(bullet);
        }
    }
}

