using Agate.MVC.Base;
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

        private UnityAction<int> _onChooseMap;

        public void SetCallbacks(UnityAction<int> onChooseMap, UnityAction onClose)
        {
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
        }

        protected override void UpdateRenderModel(IMapSelectModel model)
        {
            _panel.SetActive(model.IsOpen);
        }
    }
}
