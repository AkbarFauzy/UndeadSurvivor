using System;
using System.Globalization;
using UnityEngine;

namespace Roguelike.Module.Stats
{
    [Serializable]
    public struct StatModifier
    {
        public StatType Stat;
        public ModifierType Type;
        public float Value;

        public StatModifier(StatType stat, ModifierType type, float value)
        {
            Stat = stat;
            Type = type;
            Value = value;
        }

        public string GetDescription()
        {
            string amount = Mathf.Abs(Value).ToString("0.##", CultureInfo.InvariantCulture);
            string sign = Value < 0f ? "-" : "+";
            switch (Type)
            {
                case ModifierType.Increased:
                    return $"{amount}% {(Value < 0f ? "reduced" : "increased")} {GetStatName()}";
                case ModifierType.More:
                    return $"{amount}% {(Value < 0f ? "less" : "more")} {GetStatName()}";
                default:
                    string unit = IsPercentage() ? "%" : "";
                    return $"{sign}{amount}{unit} {GetStatName()}";
            }
        }

        private bool IsPercentage()
        {
            switch (Stat)
            {
                case StatType.CritChance:
                case StatType.CritDamage:
                case StatType.Burn:
                case StatType.Chill:
                case StatType.Splash:
                    return true;
                default:
                    return false;
            }
        }

        private string GetStatName()
        {
            switch (Stat)
            {
                case StatType.CritChance: return "critical hit chance";
                case StatType.CritDamage: return "critical hit damage";
                case StatType.AttackSpeed: return "attack speed";
                case StatType.Area: return "area size";
                case StatType.Projectiles: return "gun bullets per shot";
                case StatType.MoveSpeed: return "movement speed";
                case StatType.MaxHealth: return "maximum health";
                case StatType.HealthRegen: return "health per second";
                case StatType.HealthOnKill: return "health per kill";
                case StatType.DamageTaken: return "damage taken";
                case StatType.PickupRange: return "pickup range";
                case StatType.Experience: return "experience gained";
                case StatType.Pierce: return "enemies pierced per bullet";
                case StatType.Burn: return "of hit damage as burning";
                case StatType.Chill: return "slow on hit";
                case StatType.Splash: return "of hit damage to enemies nearby";
                default: return "damage";
            }
        }
    }
}
