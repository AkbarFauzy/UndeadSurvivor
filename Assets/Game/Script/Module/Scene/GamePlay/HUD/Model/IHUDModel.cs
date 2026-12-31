using System.Collections.Generic;
using Agate.MVC.Base;
using Roguelike.Module.Weapon;

namespace Roguelike.Module.HUD 
{
    public interface IHUDModel : IBaseModel
    {
        public int Level { get; }
        public float Time { get; }
        public float Health { get; }
        public float MaxHealth { get; }
        public IReadOnlyCollection<WeaponController> Weapons { get; }
    }

}

