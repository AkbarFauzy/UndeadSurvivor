using Agate.MVC.Base;
using Roguelike.Module.Items;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Roguelike.Module.Equipment
{
    public class ItemCellView : BaseView
    {
        [SerializeField] private Button _button;
        [SerializeField] private Image _rarity;
        [SerializeField] private Image _icon;
        [SerializeField] private GameObject _selected;
        [SerializeField] private GameObject _worn;

        private Item _item;

        public void Init(UnityAction<Item> onClick)
        {
            _button.onClick.AddListener(() => onClick?.Invoke(_item));
        }

        // item: null for an empty cell.
        public void Show(Item item, bool isSelected, bool isWornMarked)
        {
            _item = item;
            _button.interactable = item != null;
            _rarity.gameObject.SetActive(item != null);
            _icon.gameObject.SetActive(item != null);
            _selected.SetActive(isSelected);
            _worn.SetActive(isWornMarked);
            if (item == null) return;

            _rarity.color = item.Rarity.GetColor();
            _icon.sprite = item.Base.Icon;
        }
    }
}
