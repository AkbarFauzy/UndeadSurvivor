using System.Collections.Generic;
using UnityEngine;

namespace Roguelike.Module.Items
{
    [CreateAssetMenu(fileName = "ItemList", menuName = "ScriptableObjects/ItemList")]
    public class ItemListScriptableObject : ScriptableObject
    {
        [Tooltip("Percent of ordinary enemies that drop an item. Bosses always give one.")]
        [Range(0f, 100f)] public float DropChance;
        [Range(0f, 100f)] public float MagicChance;
        [Range(0f, 100f)] public float RareChance;
        [Tooltip("Bosses give at least a magic item.")]
        [Range(0f, 100f)] public float BossRareChance;
        [Tooltip("Each map after the first makes random bonuses this much bigger.")]
        public float BonusPercentPerMap;
        [Tooltip("How much of a map's item bonus also counts for rarity, in percent. The whole bonus counts for the number of items.")]
        [Range(0f, 100f)] public float MapBonusForRarity = 50f;
        public int StashSize;
        public List<ItemBaseScriptableObject> Bases = new List<ItemBaseScriptableObject>();
        public List<ItemAffix> Affixes = new List<ItemAffix>();
    }
}
