using Agate.MVC.Base;
using Roguelike.Module.Weapon;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Roguelike.Module.HUD
{
    public class WeaponSlotView : BaseView
    {
        private static readonly string[] LevelNumerals = { "", "I", "II", "III", "IV", "V", "VI", "VII", "VIII", "IX", "X" };

        [SerializeField] private Image _icon;
        [SerializeField] private TextMeshProUGUI _levelText;

        public void Show(IWeaponModel weapon)
        {
            gameObject.SetActive(true);
            _icon.sprite = weapon.Icon;
            _levelText.text = LevelNumerals[Mathf.Clamp(weapon.WeaponLevel, 0, LevelNumerals.Length - 1)];
        }

        public void Hide()
        {
            gameObject.SetActive(false);
        }
    }
}
