using System.Collections.Generic;
using System.Linq;
using Roguelike.Module.Stats;
using Roguelike.Utility;
using UnityEngine;

namespace Roguelike.Module.SupportGem
{
    // Changes the one weapon it is put in.
    [CreateAssetMenu(fileName = "SupportGem", menuName = "ScriptableObjects/SupportGem")]
    public class SupportGemScriptableObject : ScriptableObject
    {
        public string Name;
        public Sprite Icon;
        // The weapons this gem works with.
        public List<WeaponName> Weapons = new List<WeaponName>();
        public List<StatModifier> Modifiers = new List<StatModifier>();

        public string GetDescription()
        {
            return string.Join("\n", Modifiers.Select(modifier => modifier.GetDescription()));
        }
    }
}
