using System.Collections.Generic;
using Agate.MVC.Base;

namespace Roguelike.Module.MapProgress
{
    public interface IMapProgressModel : IBaseModel
    {
        public IReadOnlyList<MapScriptableObject> Maps { get; }
        public int UnlockedCount { get; }
        public int SelectedIndex { get; }
        public MapScriptableObject Selected { get; }
        public bool HasNext { get; }
        public IReadOnlyList<MapModifier> Modifiers { get; }
        public MapEffects Effects { get; }
        public bool IsModifierChosen(int index);
    }
}
