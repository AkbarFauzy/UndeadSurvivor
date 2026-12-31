using Roguelike.Module.Weapon;

namespace Roguelike.Message {
    public struct PowerUpSelectedMessage
    {
        public PowerUpOption PowerUp { get; }

        public PowerUpSelectedMessage(PowerUpOption powerUp)
        {
            PowerUp = powerUp;
        }
    }

}
