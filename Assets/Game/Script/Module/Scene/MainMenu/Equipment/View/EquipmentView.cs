using System.Collections.Generic;
using System.Linq;
using Agate.MVC.Base;
using Roguelike.Module.Items;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Roguelike.Module.Equipment
{
    public class EquipmentView : ObjectView<IEquipmentModel>
    {
        [SerializeField] private GameObject _panel;
        [SerializeField] private Button _backButton;
        [Tooltip("One cell per item slot, in the order of the ItemSlot list.")]
        [SerializeField] private ItemCellView[] _slotCells;

        [Header("Stash")]
        [SerializeField] private RectTransform _cellParent;
        [SerializeField] private ItemCellView _cellPrefab;
        [SerializeField] private int _columns = 7;
        [SerializeField] private float _cellDistance = 104f;
        [SerializeField] private TextMeshProUGUI _countText;

        [Header("Chosen item")]
        [SerializeField] private GameObject _details;
        [SerializeField] private GameObject _hint;
        [SerializeField] private TextMeshProUGUI _nameText;
        [SerializeField] private TextMeshProUGUI _kindText;
        [SerializeField] private TextMeshProUGUI _bonusText;
        [SerializeField] private TextMeshProUGUI _wornText;
        [SerializeField] private Button _equipButton;
        [SerializeField] private TextMeshProUGUI _equipText;
        [SerializeField] private Button _destroyButton;
        [SerializeField] private TextMeshProUGUI _destroyText;

        private readonly List<ItemCellView> _cells = new List<ItemCellView>();
        private UnityAction<Item> _onSelect;

        public void SetCallbacks(UnityAction<Item> onSelect, UnityAction onToggleEquip, UnityAction onDestroy, UnityAction onClose)
        {
            _onSelect = onSelect;
            _equipButton.onClick.AddListener(onToggleEquip);
            _destroyButton.onClick.AddListener(onDestroy);
            _backButton.onClick.AddListener(onClose);
        }

        protected override void InitRenderModel(IEquipmentModel model)
        {
            foreach (var cell in _slotCells) cell.Init(_onSelect);
            for (int i = 0; i < model.StashSize; i++)
            {
                ItemCellView cell = Instantiate(_cellPrefab, _cellParent);
                ((RectTransform)cell.transform).anchoredPosition = new Vector2(i % _columns, -(i / _columns)) * _cellDistance;
                cell.Init(_onSelect);
                _cells.Add(cell);
            }
            UpdateRenderModel(model);
        }

        protected override void UpdateRenderModel(IEquipmentModel model)
        {
            _panel.SetActive(model.IsOpen);
            if (!model.IsOpen) return;

            for (int i = 0; i < _slotCells.Length; i++)
            {
                Item worn = model.GetWorn((ItemSlot)i);
                _slotCells[i].Show(worn, worn != null && worn == model.Selected, false);
            }
            for (int i = 0; i < _cells.Count; i++)
            {
                Item item = i < model.Items.Count ? model.Items[i] : null;
                _cells[i].Show(item, item != null && item == model.Selected, item != null && item.IsEquipped);
            }
            _countText.text = $"{model.Items.Count} / {model.StashSize}";
            ShowDetails(model);
        }

        private void ShowDetails(IEquipmentModel model)
        {
            Item item = model.Selected;
            _details.SetActive(item != null);
            _hint.SetActive(item == null);
            if (item == null) return;

            _nameText.text = item.Name;
            _nameText.color = item.Rarity.GetColor();
            _kindText.text = $"{item.Rarity} {item.Base.Slot.ToString().ToLowerInvariant()}";
            _bonusText.text = Describe(item);
            bool isOtherWorn = model.Worn != null && model.Worn != item;
            _wornText.text = isOtherWorn ? $"You wear: {model.Worn.Name}\n{Describe(model.Worn)}" : "";
            _equipText.text = item.IsEquipped ? "Take off" : "Wear";
            _destroyText.text = model.IsDestroyArmed ? "Really?" : "Destroy";
        }

        private static string Describe(Item item)
        {
            return string.Join("\n", item.GetModifiers().Select(modifier => modifier.GetDescription()));
        }
    }
}
