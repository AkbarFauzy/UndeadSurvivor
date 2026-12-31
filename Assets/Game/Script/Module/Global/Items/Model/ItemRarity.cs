using UnityEngine;

namespace Roguelike.Module.Items
{
    // Saved as numbers in the player's stash: add new entries at the end only.
    public enum ItemRarity
    {
        Normal,
        Magic,
        Rare,
    }

    public static class ItemRarityExtensions
    {
        public static Color GetColor(this ItemRarity rarity)
        {
            switch (rarity)
            {
                case ItemRarity.Magic: return new Color(0.45f, 0.65f, 1f);
                case ItemRarity.Rare: return new Color(1f, 0.82f, 0.3f);
                default: return new Color(0.8f, 0.77f, 0.72f);
            }
        }
    }
}
