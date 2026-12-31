using System.Collections.Generic;
using Agate.MVC.Base;
using Roguelike.Message;
using UnityEngine;

namespace Roguelike.Module.Stats
{
    // The player's bonuses for this run. Every source of bonuses adds to it,
    // and every module that uses a bonus reads it from here.
    public class StatsController : DataController<StatsController, StatsModel, IStatsModel>
    {
        private const float BaseCritDamage = 150f;

        public void AddModifiers(IEnumerable<StatModifier> modifiers)
        {
            _model.AddModifiers(modifiers);
            Publish<StatsChangedMessage>(new StatsChangedMessage());
        }

        public float Get(StatType stat, float baseValue, IReadOnlyList<StatModifier> extra = null)
        {
            return _model.Get(stat, baseValue, extra);
        }

        // Damage of one hit, including a possible critical hit.
        public float RollDamage(float baseDamage, IReadOnlyList<StatModifier> extra = null)
        {
            float damage = Get(StatType.Damage, baseDamage, extra);
            if (Random.value * 100f < Get(StatType.CritChance, 0f, extra))
            {
                damage *= Get(StatType.CritDamage, BaseCritDamage, extra) / 100f;
            }
            return damage;
        }
    }
}
