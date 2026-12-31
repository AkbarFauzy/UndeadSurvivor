using Agate.MVC.Base;
using Roguelike.Module.Weapon;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Roguelike.Module.HUD
{
    public class WeaponSlotView : BaseView
    {
        [SerializeField] private Image _icon;
        [SerializeField] private TextMeshProUGUI _levelText;

        public void Show(IWeaponModel weapon)
        {
            gameObject.SetActive(true);
            _icon.sprite = weapon.Icon;
            _levelText.text = weapon.WeaponLevel.ToString();
        }

        public void Hide()
        {
            gameObject.SetActive(false);
        }
    }
}
