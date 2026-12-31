using System.Collections.Generic;
using Roguelike.Module.Stats;
using UnityEngine;

namespace Roguelike.Module.Items
{
    public static class ItemGenerator
    {
        public static ItemRarity RollRarity(ItemListScriptableObject list, bool isBoss, float mapBonus = 0f)
        {
            float multiplier = 1f + mapBonus / 100f * list.MapBonusForRarity / 100f;
            float roll = Random.value * 100f / multiplier;
            if (isBoss) return roll < list.BossRareChance ? ItemRarity.Rare : ItemRarity.Magic;
            if (roll < list.RareChance) return ItemRarity.Rare;
            return roll < list.RareChance + list.MagicChance ? ItemRarity.Magic : ItemRarity.Normal;
        }

        public static Item Create(ItemListScriptableObject list, ItemRarity rarity, int mapIndex)
        {
            List<ItemBaseScriptableObject> bases = list.Bases.FindAll(candidate => candidate.FromMap <= mapIndex);
            ItemBaseScriptableObject itemBase = bases[Random.Range(0, bases.Count)];
            List<ItemAffix> affixes = list.Affixes.FindAll(affix => affix.Slots.Contains(itemBase.Slot));
            float multiplier = 1f + mapIndex * list.BonusPercentPerMap / 100f;

            string name = itemBase.Name;
            List<StatModifier> modifiers = new List<StatModifier>();
            int count = Mathf.Min(GetAffixCount(rarity), affixes.Count);
            for (int i = 0; i < count; i++)
            {
                ItemAffix affix = affixes[Random.Range(0, affixes.Count)];
                affixes.Remove(affix);
                modifiers.Add(affix.Roll(multiplier));
                if (i == 0) name = $"{affix.Name} {itemBase.Name}";
            }
            return new Item(itemBase, name, rarity, modifiers);
        }

        private static int GetAffixCount(ItemRarity rarity)
        {
            switch (rarity)
            {
                case ItemRarity.Magic: return Random.Range(1, 3);
                case ItemRarity.Rare: return Random.Range(3, 5);
                default: return 0;
            }
        }
    }
}
