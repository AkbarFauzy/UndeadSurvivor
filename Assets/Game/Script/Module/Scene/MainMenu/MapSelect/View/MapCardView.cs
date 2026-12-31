using Agate.MVC.Base;
using Roguelike.Module.MapProgress;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Roguelike.Module.MapSelect
{
    public class MapCardView : BaseView
    {
        [SerializeField] private Button _button;
        [SerializeField] private Image _preview;
        [SerializeField] private TextMeshProUGUI _nameText;
        [SerializeField] private TextMeshProUGUI _descriptionText;

        public void Init(MapScriptableObject map, bool isUnlocked, UnityAction onClick)
        {
            _nameText.text = map.Name;
            _descriptionText.text = isUnlocked ? map.Description : "Win the map before this one to unlock it.";
            _preview.sprite = map.Preview;
            _preview.color = isUnlocked ? Color.white : new Color(0.25f, 0.25f, 0.3f);
            _button.interactable = isUnlocked;
            _button.onClick.AddListener(onClick);
        }
    }
}
