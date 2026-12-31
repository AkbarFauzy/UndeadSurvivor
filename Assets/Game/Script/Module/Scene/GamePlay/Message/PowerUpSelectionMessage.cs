using Roguelike.Module.Weapon;

namespace Roguelike.Message 
{
    public struct PowerUpSelectionMessage
    {
        public PowerUpOption[] PowerUpSelection { get; }

        public PowerUpSelectionMessage(PowerUpOption[] powerUpSelection)
        {
            PowerUpSelection = powerUpSelection;
        }

    }
}


