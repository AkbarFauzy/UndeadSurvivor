using UnityEngine;
using Agate.MVC.Base;
using Roguelike.Module.Enemy;
using Roguelike.Module.Bullet;
using Roguelike.Module.Stats;
using Roguelike.Module.SupportGem;
using Roguelike.Utility;

namespace Roguelike.Module.Weapon 
{
    public class WeaponController : ObjectController<WeaponController, WeaponModel, IWeaponModel, WeaponView>
    {
        private GundBitsController _gundBitsController;
        private BulletPoolController _bulletPoolController;
        private WeaponSpawnerPoolController _spawnerPoolController;
        private StatsController _stats;
        private HitEffectSettings _hitEffects;
        private Animator _anim;
        // Scaled for area bonuses. The weapon's own scale is used by its animations.
        private Transform _areaRoot;
        private Vector3 _areaBaseScale;

        public void Init(WeaponModel model, WeaponView view, HitEffectSettings hitEffects) {
            _hitEffects = hitEffects;
            SetView(view);
            _model = model;
            _model.SetStats(_view.Stats);
            _model.SetWeaponName(_view.WeaponName);
            _model.SetWeaponType(_view.WeaponType);
            _model.InitStats();
            if (_view.TryGetComponent(out Animator animator))
            {
                _anim = animator;
            }

            switch (_model.WeaponType) {
                case WeaponType.FollowPlayer:
                    _areaRoot = new GameObject(_view.name + "Area").transform;
                    _areaRoot.SetParent(_model.Player, false);
                    _view.transform.parent = _areaRoot;
                    _view.transform.position = new Vector3(0, 0, 0);
                    break;
                case WeaponType.Spawner:
                    WeaponSpawnerPoolView pool = _view.GetComponent<WeaponSpawnerPoolView>();
                    WeaponSpawnerPoolModel poolModel = new WeaponSpawnerPoolModel();
                    _spawnerPoolController = new WeaponSpawnerPoolController();
                    InjectDependencies(_spawnerPoolController);
                    _spawnerPoolController.Init(poolModel, pool, this);
                    _view.transform.position = new Vector3(0, 0, 0);
                    _view.gameObject.SetActive(false);
                    break;
                default:
                    break;
            }

            if (_areaRoot == null) _areaRoot = _view.transform;
            _areaBaseScale = _areaRoot.localScale;

            switch (_model.WeaponName) {
                case WeaponName.DefaultWeapon:
                    BulletPoolView bulletPoolView = _view.GetComponent<BulletPoolView>();
                    BulletPoolModel bulletPoolModel = new BulletPoolModel();
                    _bulletPoolController = new BulletPoolController();
                    InjectDependencies(_bulletPoolController);
                    _bulletPoolController.Init(bulletPoolModel, bulletPoolView, this);
                    break;
                case WeaponName.GundBits:
                    GundBitsView bits = _view.GetComponent<GundBitsView>();
                    GundBitsModel gundBitsModel = new GundBitsModel();
                    _gundBitsController = new GundBitsController();
                    InjectDependencies(_gundBitsController);
                    _gundBitsController.Init(gundBitsModel, bits, this);
                    _view.gameObject.SetActive(false);
                    break;
                default:
                    _view.gameObject.SetActive(false);
                    break;
            }
        }

        public override void SetView(WeaponView view)
        {
            base.SetView(view);
            view.SetCallbacks(OnCollideWithEnemy);
        }

        public void OnCollideWithEnemy(EnemyView enemy) {
            Hit(enemy, _model.Damage);
        }

        // One hit of this weapon, with the player's bonuses and the weapon's own gems.
        public void Hit(EnemyView enemy, float baseDamage)
        {
            // Another hit in the same physics step has already killed it.
            if (!enemy.gameObject.activeSelf) return;

            float damage = _stats.RollDamage(baseDamage, _model.GemModifiers);
            Vector2 position = enemy.transform.position;

            // Before the damage: an enemy that dies goes back to the pool without effects.
            float burn = GetStat(StatType.Burn, 0f);
            if (burn > 0f) enemy.OnBurn?.Invoke(damage * burn / 100f / _hitEffects.BurnDuration, _hitEffects.BurnDuration);
            float chill = GetStat(StatType.Chill, 0f);
            if (chill > 0f) enemy.OnChill?.Invoke(chill, _hitEffects.ChillDuration);

            enemy.OnTakeDamage?.Invoke(damage);

            float splash = GetStat(StatType.Splash, 0f);
            if (splash > 0f) HitNearby(enemy, position, damage * splash / 100f);
        }

        private void HitNearby(EnemyView hitEnemy, Vector2 position, float damage)
        {
            foreach (Collider2D nearby in Physics2D.OverlapCircleAll(position, _hitEffects.SplashRadius))
            {
                if (!nearby.CompareTag("Enemy")) continue;

                EnemyView enemy = nearby.GetComponent<EnemyView>();
                if (enemy != null && enemy != hitEnemy) enemy.OnTakeDamage?.Invoke(damage);
            }
        }

        public float GetStat(StatType stat, float baseValue)
        {
            return _stats.Get(stat, baseValue, _model.GemModifiers);
        }

        public void AddGem(SupportGemScriptableObject gem)
        {
            if (_model.AddGem(gem)) ApplyStats();
        }

        public void Activate() {
/*            if (_model.WeaponType.Equals(WeaponType.Spawner)) {
                WeaponView weaponView;
                for (int i = 0; i< _model.NumberOfSpawnPool ;i++ ) {
                    GameObject selectedWeapon = Object.Instantiate(_view.SpawnPrefab);
                    if (selectedWeapon.TryGetComponent(out WeaponView view))
                    {
                        weaponView = view;
                    }
                    else { 
                        weaponView = selectedWeapon.AddComponent<WeaponView>();
                    }
                    weaponView.Stats = _view.Stats;
                    WeaponModel weaponModel = new WeaponModel();
                    WeaponController weaponController = new WeaponController();

                    InjectDependencies(weaponController);
                    weaponController.Init(weaponModel, weaponView);
                    _model.AddSpawnPool(weaponController);
                }

                foreach (Transform child in _view.transform)
                    child.gameObject.SetActive(false);
            }*/

            _view.gameObject.SetActive(true);
            _model.LevelUpWeapon();
            if (_anim != null)
            {
                _anim.SetInteger("Lvl", _model.WeaponLevel);
            }
            ApplyStats();
        }

        public void ApplyStats()
        {
            float speed = GetStat(StatType.AttackSpeed, 1f);
            switch (_model.WeaponName)
            {
                case WeaponName.DefaultWeapon:
                    // Area bonuses do not change bullets.
                    _bulletPoolController.ApplyStats();
                    return;
                case WeaponName.LandMine:
                    _spawnerPoolController.SetSpawnSpeed(speed);
                    break;
                case WeaponName.GundBits:
                    // Each drone reads the attack speed itself.
                    break;
                default:
                    _anim.speed = speed;
                    break;
            }
            ApplyArea(GetStat(StatType.Area, 1f));
        }

        private void ApplyArea(float area)
        {
            if (_model.WeaponType == WeaponType.FollowPlayer)
            {
                _areaRoot.localScale = _areaBaseScale * area;
                return;
            }

            // Mines and drones are spread over the field: resize them where they are.
            Vector3[] positions = new Vector3[_areaRoot.childCount];
            for (int i = 0; i < positions.Length; i++) positions[i] = _areaRoot.GetChild(i).position;
            _areaRoot.localScale = _areaBaseScale * area;
            for (int i = 0; i < positions.Length; i++) _areaRoot.GetChild(i).position = positions[i];
        }

        public void SetTrigger()
        {
            _anim.SetTrigger("Trigger");
        }

        public void LevelUpWeapon() {
            _model.LevelUpWeapon();
            switch (_model.WeaponName)
            {
                case WeaponName.DefaultWeapon:
                    _bulletPoolController.OnWeaponLevelUp();
                    break;
                case WeaponName.GundBits:
                    _gundBitsController.ActivateBit(_model.CurrentStat.NumberOfInstance); 
                    break;
                case WeaponName.LandMine:
                    _spawnerPoolController.OnWeaponLevelUp();
                    break;
                default:
                    _anim.SetInteger("Lvl", _model.WeaponLevel);
                    break;
            }
        }   
    }
}

