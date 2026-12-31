using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using TMPro;
using Agate.MVC.Base;
using Roguelike.Utility;

namespace Roguelike.Module.HUD 
{
    public class PowerUpCardView : ObjectView<IPowerUpCardModel>
    {
        [SerializeField] private Image Icon;
        [SerializeField] private TextMeshProUGUI NameText;
        [SerializeField] private TextMeshProUGUI DescriptionText;
        [SerializeField] private TextMeshProUGUI LevelText;

        [SerializeField]
        private Button _button;

        public void SetCallbacks(UnityAction onClick) {
            _button.onClick.AddListener(onClick);     
        }

        protected override void InitRenderModel(IPowerUpCardModel model)
        {
            UpdateRenderModel(model);
        }

        protected override void UpdateRenderModel(IPowerUpCardModel model)
        {
            Icon.sprite = model.Icon;
            NameText.text = model.Name.GetTitle();
            LevelText.text = model.NextLevel <= 1 ? "New" : $"Level {model.NextLevel}";
            DescriptionText.text = model.Description;
        }

    }
}


