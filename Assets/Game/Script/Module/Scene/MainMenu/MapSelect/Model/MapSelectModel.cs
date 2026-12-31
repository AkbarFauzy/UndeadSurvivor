using System.Collections.Generic;
using Agate.MVC.Base;
using Roguelike.Module.MapProgress;

namespace Roguelike.Module.MapSelect
{
    public class MapSelectModel : BaseModel, IMapSelectModel
    {
        public IReadOnlyList<MapScriptableObject> Maps { get; private set; } = new List<MapScriptableObject>();
        public int UnlockedCount { get; private set; }
        public bool IsOpen { get; private set; }

        public void SetMaps(IReadOnlyList<MapScriptableObject> maps, int unlockedCount)
        {
            Maps = maps;
            UnlockedCount = unlockedCount;
            SetDataAsDirty();
        }

        public void SetIsOpen(bool isOpen)
        {
            IsOpen = isOpen;
            SetDataAsDirty();
        }
    }
}
