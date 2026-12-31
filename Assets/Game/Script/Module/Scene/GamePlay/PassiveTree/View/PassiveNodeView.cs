using Agate.MVC.Base;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Roguelike.Module.PassiveTree
{
    public class PassiveNodeView : BaseView
    {
        [SerializeField] private Button _button;
        [SerializeField] private Image _frame;
        [SerializeField] private Image _fill;
        // Sprites by state, in the order of PassiveNodeState.
        [SerializeField] private Sprite[] _smallSprites;
        [SerializeField] private Sprite[] _notableSprites;
        [SerializeField] private Sprite[] _keystoneSprites;
        [SerializeField] private Sprite[] _startSprites;

        private Sprite[] _sprites;

        public void Init(PassiveNode node, float size, UnityAction onClick)
        {
            name = node.Id;
            var rect = (RectTransform)transform;
            rect.anchoredPosition = node.Position;
            rect.sizeDelta = new Vector2(size, size);
            _sprites = GetSprites(node.Type);
            _button.onClick.AddListener(onClick);
        }

        public void SetState(PassiveNodeState state, bool isSelected)
        {
            _frame.sprite = _sprites[(int)state];
            _fill.enabled = isSelected;
        }

        private Sprite[] GetSprites(PassiveNodeType type)
        {
            switch (type)
            {
                case PassiveNodeType.Start: return _startSprites;
                case PassiveNodeType.Notable: return _notableSprites;
                case PassiveNodeType.Keystone: return _keystoneSprites;
                default: return _smallSprites;
            }
        }
    }
}
