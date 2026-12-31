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
        // The second page, where modifiers are added to the chosen map.
        public bool IsSetupOpen { get; private set; }
        public IMapProgressModel Progress { get; private set; }

        public void SetProgress(IMapProgressModel progress)
        {
            Progress = progress;
            Maps = progress.Maps;
            UnlockedCount = progress.UnlockedCount;
            SetDataAsDirty();
        }

        public void SetIsSetupOpen(bool isOpen)
        {
            IsSetupOpen = isOpen;
            SetDataAsDirty();
        }

        public void OnModifiersChanged()
        {
            SetDataAsDirty();
        }

        public void SetIsOpen(bool isOpen)
        {
            IsOpen = isOpen;
            SetDataAsDirty();
        }
    }
}
