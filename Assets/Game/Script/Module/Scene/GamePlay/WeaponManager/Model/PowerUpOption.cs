using Roguelike.Module.SupportGem;
using Roguelike.Utility;
using UnityEngine;

namespace Roguelike.Module.Weapon
{
    // One level-up choice: a new weapon, the next level of a weapon, or a support gem for a weapon.
    public class PowerUpOption
    {
        public WeaponController Weapon { get; }
        // Null when the choice is the weapon itself.
        public SupportGemScriptableObject Gem { get; }

        public Sprite Icon => Gem != null ? Gem.Icon : Weapon.Model.Icon;
        public string Title => Gem != null ? Gem.Name : Weapon.Model.WeaponName.GetTitle();
        public string Description => Gem != null ? Gem.GetDescription() : Weapon.Model.NextLevelDescription;

        public string Label
        {
            get
            {
                if (Gem != null) return $"Gem for {Weapon.Model.WeaponName.GetTitle()}";
                return Weapon.Model.WeaponLevel == 0 ? "New" : $"Level {Weapon.Model.WeaponLevel + 1}";
            }
        }

        public PowerUpOption(WeaponController weapon, SupportGemScriptableObject gem = null)
        {
            Weapon = weapon;
            Gem = gem;
        }
    }
}
