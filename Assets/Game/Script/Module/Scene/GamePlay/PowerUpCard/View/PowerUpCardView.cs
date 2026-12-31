using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using TMPro;
using Agate.MVC.Base;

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
            if (model.Option == null) return;

            Icon.sprite = model.Option.Icon;
            NameText.text = model.Option.Title;
            LevelText.text = model.Option.Label;
            DescriptionText.text = model.Option.Description;
        }

    }
}


