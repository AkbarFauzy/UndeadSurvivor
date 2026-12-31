using System.Collections.Generic;
using Agate.MVC.Base;
using UnityEngine;

namespace Roguelike.Module.Stats
{
    public class StatsModel : BaseModel, IStatsModel
    {
        private readonly List<StatModifier> _modifiers = new List<StatModifier>();

        public void AddModifiers(IEnumerable<StatModifier> modifiers)
        {
            _modifiers.AddRange(modifiers);
            SetDataAsDirty();
        }

        // extra: bonuses that count for this one question only, such as a weapon's own gems.
        public float Get(StatType stat, float baseValue, IReadOnlyList<StatModifier> extra = null)
        {
            float flat = 0f;
            float increased = 0f;
            float more = 1f;

            int extraCount = extra != null ? extra.Count : 0;
            for (int i = 0; i < _modifiers.Count + extraCount; i++)
            {
                StatModifier modifier = i < _modifiers.Count ? _modifiers[i] : extra[i - _modifiers.Count];
                if (modifier.Stat != stat) continue;

                switch (modifier.Type)
                {
                    case ModifierType.Flat:
                        flat += modifier.Value;
                        break;
                    case ModifierType.Increased:
                        increased += modifier.Value;
                        break;
                    case ModifierType.More:
                        more *= 1f + modifier.Value / 100f;
                        break;
                }
            }

            return Mathf.Max(0f, (baseValue + flat) * Mathf.Max(0f, 1f + increased / 100f) * more);
        }
    }
}
