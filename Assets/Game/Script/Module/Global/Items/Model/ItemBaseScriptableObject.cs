using System.Collections.Generic;
using Roguelike.Module.Stats;
using UnityEngine;

namespace Roguelike.Module.Items
{
    // The asset's file name is the id in saved stashes, so do not rename the asset.
    [CreateAssetMenu(fileName = "Item", menuName = "ScriptableObjects/Item")]
    public class ItemBaseScriptableObject : ScriptableObject
    {
        public string Name;
        public Sprite Icon;
        public ItemSlot Slot;
        [Tooltip("The first map it drops on, counted from 0.")]
        public int FromMap;
        [Tooltip("Bonuses that every item of this kind has.")]
        public List<StatModifier> Modifiers = new List<StatModifier>();
    }
}
