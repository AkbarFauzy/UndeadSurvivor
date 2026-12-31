using Agate.MVC.Base;
using Roguelike.Module.Items;
using UnityEngine;
using UnityEngine.Events;

namespace Roguelike.Module.ItemDrop
{
    public class ItemDropView : ObjectView<IItemDropModel>
    {
        [SerializeField] private SpriteRenderer _icon;
        [SerializeField] private SpriteRenderer _frame;
        [SerializeField] private Sprite _plainFrame;
        [SerializeField] private Sprite _rareFrame;

        private UnityAction _onTick;
        private UnityAction<Transform> _onMagnetRange;
        private UnityAction _onTouchPlayer;

        public void SetCallbacks(UnityAction onTick, UnityAction<Transform> onMagnetRange, UnityAction onTouchPlayer)
        {
            _onTick = onTick;
            _onMagnetRange = onMagnetRange;
            _onTouchPlayer = onTouchPlayer;
        }

        protected override void InitRenderModel(IItemDropModel model)
        {
        }

        protected override void UpdateRenderModel(IItemDropModel model)
        {
            if (model.Item == null) return;

            _icon.sprite = model.Item.Base.Icon;
            // Gold over the blue frame turns brown, so rare items have a gold frame of their own.
            bool isRare = model.Item.Rarity == ItemRarity.Rare;
            _frame.sprite = isRare ? _rareFrame : _plainFrame;
            _frame.color = isRare ? Color.white : model.Item.Rarity.GetColor();
        }

        private void Update()
        {
            _onTick?.Invoke();
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player")) _onTouchPlayer?.Invoke();
            else if (other.CompareTag("Magnet")) _onMagnetRange?.Invoke(other.transform);
        }
    }
}
