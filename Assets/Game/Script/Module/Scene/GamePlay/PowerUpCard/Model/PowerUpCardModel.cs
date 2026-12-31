using Agate.MVC.Base;
using Roguelike.Module.Weapon;

namespace Roguelike.Module.HUD 
{
    public class PowerUpCardModel : BaseModel, IPowerUpCardModel
    {
        public PowerUpOption Option { get; private set; }

        public void SetOption(PowerUpOption option) {
            Option = option;
            SetDataAsDirty();
        }
    }

}
