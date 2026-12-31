using System.Collections.Generic;
using Agate.MVC.Base;
using UnityEngine;

namespace Roguelike.Module.MapProgress
{
    public class MapProgressModel : BaseModel, IMapProgressModel
    {
        public IReadOnlyList<MapScriptableObject> Maps { get; private set; } = new List<MapScriptableObject>();
        public int UnlockedCount { get; private set; } = 1;
        public int SelectedIndex { get; private set; }
        public MapScriptableObject Selected => Maps[SelectedIndex];
        public bool HasNext => SelectedIndex + 1 < Maps.Count;

        public void SetMaps(IReadOnlyList<MapScriptableObject> maps)
        {
            Maps = maps;
            SetDataAsDirty();
        }

        public void SetUnlockedCount(int count)
        {
            UnlockedCount = Mathf.Clamp(count, 1, Mathf.Max(1, Maps.Count));
            SetDataAsDirty();
        }

        public bool Select(int index)
        {
            if (index < 0 || index >= UnlockedCount) return false;

            SelectedIndex = index;
            SetDataAsDirty();
            return true;
        }

        public void CompleteSelected()
        {
            // The map that was won stays unlocked, and so does the one after it.
            SetUnlockedCount(Mathf.Max(UnlockedCount, SelectedIndex + 2));
        }
    }
}
