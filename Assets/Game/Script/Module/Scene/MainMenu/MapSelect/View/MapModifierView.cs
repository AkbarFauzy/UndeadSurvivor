using Agate.MVC.Base;
using Roguelike.Module.MapProgress;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Roguelike.Module.MapSelect
{
    public class MapModifierView : BaseView
    {
        [SerializeField] private Button _button;
        [SerializeField] private TextMeshProUGUI _nameText;
        [SerializeField] private TextMeshProUGUI _descriptionText;
        [SerializeField] private TextMeshProUGUI _bonusText;
        [Tooltip("Shown while the modifier is on.")]
        [SerializeField] private GameObject _chosen;

        public void Init(MapModifier modifier, UnityAction onClick)
        {
            _nameText.text = modifier.Name;
            _descriptionText.text = modifier.Description;
            _bonusText.text = $"+{modifier.ItemBonus:0}%";
            _button.onClick.AddListener(onClick);
        }

        public void SetChosen(bool isChosen)
        {
            _chosen.SetActive(isChosen);
        }
    }
}
