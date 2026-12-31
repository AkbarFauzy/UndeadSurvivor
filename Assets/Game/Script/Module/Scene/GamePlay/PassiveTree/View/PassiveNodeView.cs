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

        public void Init(PassiveNode node, float size, UnityAction onClick)
        {
            name = node.Id;
            var rect = (RectTransform)transform;
            rect.anchoredPosition = node.Position;
            rect.sizeDelta = new Vector2(size, size);
            // Keystones stand on a corner, so they stand out without new art.
            if (node.Type == PassiveNodeType.Keystone)
            {
                rect.localRotation = Quaternion.Euler(0f, 0f, 45f);
            }
            _button.onClick.AddListener(onClick);
        }

        public void SetColors(Color frame, Color fill)
        {
            _frame.color = frame;
            _fill.color = fill;
        }
    }
}
