using Agate.MVC.Base;
using Roguelike.Module.Weapon;

namespace Roguelike.Module.HUD {
    public interface IPowerUpCardModel : IBaseModel
    {
        // Null while the card is hidden.
        public PowerUpOption Option { get; }
    }

}
