namespace Roguelike.Utility
{
    public static class WeaponNameExtensions
    {
        public static string GetTitle(this WeaponName name)
        {
            switch (name)
            {
                case WeaponName.DefaultWeapon: return "Main weapon";
                case WeaponName.ForceField: return "Force field";
                case WeaponName.LandMine: return "Land mines";
                case WeaponName.GundBits: return "Drones";
                default: return name.ToString();
            }
        }
    }
}
