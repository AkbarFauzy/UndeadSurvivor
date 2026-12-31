using System.Collections.Generic;
using Agate.MVC.Base;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Roguelike.Module.MapSelect
{
    public class MapSelectView : ObjectView<IMapSelectModel>
    {
        [SerializeField] private GameObject _panel;
        [SerializeField] private RectTransform _cardParent;
        [SerializeField] private MapCardView _cardPrefab;
        [SerializeField] private Button _backButton;

        [Header("Modifiers of the chosen map")]
        [SerializeField] private GameObject _setupPanel;
        [SerializeField] private TextMeshProUGUI _mapNameText;
        [SerializeField] private RectTransform _modifierParent;
        [SerializeField] private MapModifierView _modifierPrefab;
        [SerializeField] private int _columns = 2;
        [SerializeField] private Vector2 _modifierDistance = new Vector2(600f, 140f);
        [SerializeField] private TextMeshProUGUI _bonusText;
        [SerializeField] private Button _startButton;
        [SerializeField] private Button _setupBackButton;

        private readonly List<MapModifierView> _modifiers = new List<MapModifierView>();
        private UnityAction<int> _onChooseMap;
        private UnityAction<int> _onToggleModifier;

        public void SetCallbacks(UnityAction<int> onChooseMap, UnityAction onClose, UnityAction<int> onToggleModifier, UnityAction onStart, UnityAction onCloseSetup)
        {
            _onToggleModifier = onToggleModifier;
            _startButton.onClick.AddListener(onStart);
            _setupBackButton.onClick.AddListener(onCloseSetup);
            _onChooseMap = onChooseMap;
            _backButton.onClick.AddListener(onClose);
        }

        protected override void InitRenderModel(IMapSelectModel model)
        {
            for (int i = 0; i < model.Maps.Count; i++)
            {
                int index = i;
                MapCardView card = Instantiate(_cardPrefab, _cardParent);
                card.Init(model.Maps[i], i < model.UnlockedCount, () => _onChooseMap?.Invoke(index));
            }
            for (int i = 0; i < model.Progress.Modifiers.Count; i++)
            {
                int index = i;
                MapModifierView modifier = Instantiate(_modifierPrefab, _modifierParent);
                ((RectTransform)modifier.transform).anchoredPosition = Vector2.Scale(new Vector2(i % _columns, -(i / _columns)), _modifierDistance);
                modifier.Init(model.Progress.Modifiers[i], () => _onToggleModifier?.Invoke(index));
                _modifiers.Add(modifier);
            }
        }

        protected override void UpdateRenderModel(IMapSelectModel model)
        {
            _panel.SetActive(model.IsOpen);
            _setupPanel.SetActive(model.IsOpen && model.IsSetupOpen);
            if (!_setupPanel.activeSelf) return;

            _mapNameText.text = model.Progress.Selected.Name;
            for (int i = 0; i < _modifiers.Count; i++) _modifiers[i].SetChosen(model.Progress.IsModifierChosen(i));
            float bonus = model.Progress.Effects.ItemBonus;
            _bonusText.text = bonus > 0f ? $"{bonus:0}% more items, and better ones" : "Make the map harder to find more and better items.";
        }
    }
}
