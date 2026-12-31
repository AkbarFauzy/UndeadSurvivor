using System.Collections.Generic;
using Agate.MVC.Base;
using Roguelike.Module.MapProgress;

namespace Roguelike.Module.MapSelect
{
    public interface IMapSelectModel : IBaseModel
    {
        public IReadOnlyList<MapScriptableObject> Maps { get; }
        public int UnlockedCount { get; }
        public bool IsOpen { get; }
        public bool IsSetupOpen { get; }
        public IMapProgressModel Progress { get; }
    }
}
