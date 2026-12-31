using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using TMPro;
using Agate.MVC.Base;
using Roguelike.Module.Weapon;

namespace Roguelike.Module.HUD {
    public class HUDView : ObjectView<IHUDModel>
    {
        // The bars grow by their right anchor, so they need no fill sprite.
        [SerializeField]
        private RectTransform _expFill;
        [SerializeField]
        private RectTransform _healthFill;
        [SerializeField]
        private TextMeshProUGUI _healthText;
        [SerializeField]
        private WeaponSlotView[] _weaponSlots;
        [SerializeField]
        private TextMeshProUGUI _lvl;
        [SerializeField]
        private TextMeshProUGUI _time;

        public GameObject powerUpPanel;

        public GameObject powerUpCardPrefab;
    
        private UnityAction _timer;

        public void SetCallbacks(UnityAction timer)
        {
            _timer = timer;
        }

        protected override void InitRenderModel(IHUDModel model)
        {
            SetExperience(0f);
            UpdateRenderModel(model);
        }

        protected override void UpdateRenderModel(IHUDModel model)
        {
            int minutes = Mathf.FloorToInt(model.Time / 60f);
            int seconds = Mathf.FloorToInt(model.Time % 60f);

            _time.text = string.Format("{0:00}:{1:00}", minutes, seconds);
            _lvl.text = $"Level {model.Level}";

            SetFill(_healthFill, model.MaxHealth > 0f ? model.Health / model.MaxHealth : 0f);
            _healthText.text = $"{Mathf.CeilToInt(model.Health)} / {Mathf.CeilToInt(model.MaxHealth)}";
            ShowWeapons(model);
        }

        public void SetExperience(float ratio)
        {
            SetFill(_expFill, ratio);
        }

        private void ShowWeapons(IHUDModel model)
        {
            int shown = 0;
            foreach (var weapon in model.Weapons)
            {
                if (shown == _weaponSlots.Length) break;
                _weaponSlots[shown].Show(weapon.Model);
                shown++;
            }
            for (; shown < _weaponSlots.Length; shown++) _weaponSlots[shown].Hide();
        }

        private static void SetFill(RectTransform fill, float ratio)
        {
            fill.anchorMax = new Vector2(Mathf.Clamp01(ratio), 1f);
        }

        private void Update()
        {
            _timer?.Invoke();  
        }

    }
}

