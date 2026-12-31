using System.Collections.Generic;
using Agate.MVC.Base;

namespace Roguelike.Module.Stats
{
    public interface IStatsModel : IBaseModel
    {
        public float Get(StatType stat, float baseValue, IReadOnlyList<StatModifier> extra = null);
    }
}
