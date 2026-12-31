using System.Collections;
using Agate.MVC.Base;
using UnityEngine;

namespace Roguelike.Module.MapProgress
{
    // The chosen map and the unlocked maps. Lives across scenes; unlocks are saved.
    public class MapProgressController : DataController<MapProgressController, MapProgressModel, IMapProgressModel>
    {
        private const string UnlockedKey = "UnlockedMaps";

        public override IEnumerator Initialize()
        {
            yield return base.Initialize();
            MapListScriptableObject list = Resources.Load<MapListScriptableObject>("Prefab/Map/MapList");
            _model.SetMaps(list.Maps);
            _model.SetModifiers(list.Modifiers);
            _model.SetUnlockedCount(PlayerPrefs.GetInt(UnlockedKey, 1));
        }

        public bool Select(int index)
        {
            return _model.Select(index);
        }

        public void ToggleModifier(int index)
        {
            _model.ToggleModifier(index);
        }

        public void CompleteSelected()
        {
            _model.CompleteSelected();
            PlayerPrefs.SetInt(UnlockedKey, _model.UnlockedCount);
            PlayerPrefs.Save();
        }
    }
}
