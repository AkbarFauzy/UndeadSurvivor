using System.Collections.Generic;
using UnityEngine;
using Agate.MVC.Base;
using Roguelike.Module.Stats;
using Roguelike.Module.SupportGem;
using Roguelike.Utility;

namespace Roguelike.Module.Weapon {
    public interface IWeaponModel : IBaseModel
    {
        public Sprite Icon { get; }
        public WeaponName WeaponName { get; }
        public WeaponType WeaponType { get; }
        public string WeaponDescription { get; }
        public string NextLevelDescription { get; }
        public int WeaponLevel { get; }
        public float Damage { get; }
        public float Multiplier { get; }
        public WeaponScriptableObject CurrentStat { get; }
        public bool IsMaxLevel { get; }
        public IReadOnlyList<SupportGemScriptableObject> Gems { get; }
        public IReadOnlyList<StatModifier> GemModifiers { get; }
        // Every weapon level opens one more slot.
        public int GemSlots { get; }
        bool CanTakeGem(SupportGemScriptableObject gem);
        void LevelUpWeapon();
    }
}


