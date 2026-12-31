using System;
using System.Collections.Generic;
using Roguelike.Module.Stats;
using UnityEngine;

namespace Roguelike.Module.Items
{
    // One item the player found. This is what gets saved.
    [Serializable]
    public class Item
    {
        [SerializeField] private string _baseId;
        [SerializeField] private string _name;
        [SerializeField] private ItemRarity _rarity;
        [SerializeField] private List<StatModifier> _affixes;
        [SerializeField] private bool _isEquipped;

        public string BaseId => _baseId;
        public string Name => _name;
        public ItemRarity Rarity => _rarity;
        public IReadOnlyList<StatModifier> Affixes => _affixes;
        public bool IsEquipped => _isEquipped;

        // Found again by its id when the stash is loaded.
        public ItemBaseScriptableObject Base { get; private set; }

        public Item(ItemBaseScriptableObject itemBase, string name, ItemRarity rarity, List<StatModifier> affixes)
        {
            Base = itemBase;
            _baseId = itemBase.name;
            _name = name;
            _rarity = rarity;
            _affixes = affixes;
        }

        public void SetBase(ItemBaseScriptableObject itemBase)
        {
            Base = itemBase;
        }

        public void SetIsEquipped(bool isEquipped)
        {
            _isEquipped = isEquipped;
        }

        public IEnumerable<StatModifier> GetModifiers()
        {
            foreach (var modifier in Base.Modifiers) yield return modifier;
            foreach (var modifier in _affixes) yield return modifier;
        }
    }
}
