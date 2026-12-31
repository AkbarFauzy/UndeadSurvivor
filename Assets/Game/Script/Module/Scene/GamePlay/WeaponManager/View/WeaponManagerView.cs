using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using Agate.MVC.Base;
using Roguelike.Module.SupportGem;

namespace Roguelike.Module.Weapon 
{
    public class WeaponManagerView : ObjectView<IWeaponManagerModel>
    {
        public List<GameObject> WeaponsPrefabs;
        public SupportGemListScriptableObject SupportGems;
        protected override void InitRenderModel(IWeaponManagerModel model)
        {
          
        }

        protected override void UpdateRenderModel(IWeaponManagerModel model)
        {
            
        }
    }
}

