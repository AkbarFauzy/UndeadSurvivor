using System;
using System.Collections.Generic;
using Roguelike.Module.Stats;
using UnityEngine;

namespace Roguelike.Module.Items
{
    // A random bonus of magic and rare items.
    [Serializable]
    public class ItemAffix
    {
        [Tooltip("Goes in front of the item's name.")]
        public string Name;
        public StatType Stat;
        public ModifierType Type;
        [Tooltip("On the first map. Later maps give more.")]
        public float Min;
        public float Max;
        [Tooltip("Values are rounded to this, such as 1 or 0.01.")]
        public float Step = 1f;
        public List<ItemSlot> Slots = new List<ItemSlot>();

        public StatModifier Roll(float multiplier)
        {
            float value = UnityEngine.Random.Range(Min, Max) * multiplier;
            return new StatModifier(Stat, Type, Mathf.Round(value / Step) * Step);
        }
    }
}
