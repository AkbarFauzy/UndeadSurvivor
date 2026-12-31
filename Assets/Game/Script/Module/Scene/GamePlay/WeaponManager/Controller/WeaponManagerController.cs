using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Agate.MVC.Base;
using Roguelike.Message;
using Roguelike.Module.SupportGem;
using Roguelike.Utility;

namespace Roguelike.Module.Weapon {
    public class WeaponManagerController : ObjectController<WeaponManagerController, WeaponManagerModel, IWeaponManagerModel, WeaponManagerView>
    {
        public override void SetView(WeaponManagerView view)
        {
            base.SetView(view);
            _model.SetSupportGems(view.SupportGems);
            InitAvailableWeapon();
        }

        public void InitAvailableWeapon()
        {
            foreach (var _weapon in _view.WeaponsPrefabs) {
                GameObject weapon = Object.Instantiate(_weapon, _view.transform);
                WeaponView weaponView = weapon.GetComponent<WeaponView>();
                WeaponModel weaponModel = new WeaponModel();
                WeaponController weaponController = new WeaponController();

                InjectDependencies(weaponController);
                weaponController.Init(weaponModel, weaponView, _view.SupportGems.HitEffects);
                _model.AddAvailableWeapon(weaponController);
                if (weaponController.Model.WeaponName == WeaponName.DefaultWeapon)
                {
                    _model.AddWeapon(weaponController);
                    weaponController.Activate();
                }

            }
        }

        public PowerUpOption[] GeneratePowerUpSelection() {
            List<PowerUpOption> weapons = new List<PowerUpOption>();
            foreach (var weapon in _model.AvailableWeapon) weapons.Add(new PowerUpOption(weapon));
            List<PowerUpOption> gems = GenerateGemOptions();

            // Fewer than 3 choices may be left; never return empty slots.
            PowerUpOption[] chosen = new PowerUpOption[Mathf.Min(3, weapons.Count + gems.Count)];
            for (int i = 0; i < chosen.Length; i++) {
                bool isGem = gems.Count > 0 && (weapons.Count == 0 || Random.value * 100f < _model.SupportGems.GemCardChance);
                chosen[i] = TakeRandom(isGem ? gems : weapons);
            }

            return chosen;
        }

        // One random gem for each weapon in use that has a free slot.
        private List<PowerUpOption> GenerateGemOptions() {
            List<PowerUpOption> options = new List<PowerUpOption>();
            if (_model.SupportGems == null) return options;

            foreach (var weapon in _model.ActiveWeapons.Values) {
                List<SupportGemScriptableObject> gems = _model.SupportGems.Gems.FindAll(weapon.Model.CanTakeGem);
                if (gems.Count > 0) options.Add(new PowerUpOption(weapon, TakeRandom(gems)));
            }
            return options;
        }

        private static T TakeRandom<T>(List<T> list) {
            int index = Random.Range(0, list.Count);
            T item = list[index];
            list.RemoveAt(index);
            return item;
        }

        public void OnShowPowerUpOptions(ShowPowerUpOptionsMessage message) {
            Publish<PowerUpSelectionMessage>(new PowerUpSelectionMessage(GeneratePowerUpSelection()));
        }

        public void OnStatsChanged(StatsChangedMessage message)
        {
            foreach (var weapon in _model.ActiveWeapons.Values)
            {
                weapon.ApplyStats();
            }
        }

        // The drones fly free of the knight, so they are not hidden with it.
        public void OnGameOver(GameOverMessage message)
        {
            foreach (Renderer weapon in _view.GetComponentsInChildren<Renderer>()) weapon.enabled = false;
        }

        public void UpdateWeapons(PowerUpSelectedMessage message) {
            if (message.PowerUp.Gem != null)
            {
                message.PowerUp.Weapon.AddGem(message.PowerUp.Gem);
                return;
            }

            var weaponName = message.PowerUp.Weapon.Model.WeaponName;
            if (_model.ActiveWeapons.ContainsKey(weaponName))
            {
                var weapon = _model.ActiveWeapons[weaponName];
                weapon.LevelUpWeapon();
                if (weapon.Model.IsMaxLevel)
                {
                    _model.RemoveAvailableWeapon(weapon);
                }
            }
            else {
                _model.AddWeapon(message.PowerUp.Weapon);
                message.PowerUp.Weapon.Activate();
            }
        }
    }
}


