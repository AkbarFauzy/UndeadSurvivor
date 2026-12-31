using System.Collections.Generic;
using System.Linq;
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
        public IReadOnlyList<MapModifier> Modifiers { get; private set; } = new List<MapModifier>();
        // The chosen modifiers stay on for the next map and the next try.
        public MapEffects Effects { get; private set; } = new MapEffects(new MapModifier[0]);

        private readonly HashSet<int> _chosenModifiers = new HashSet<int>();

        public void SetMaps(IReadOnlyList<MapScriptableObject> maps)
        {
            Maps = maps;
            SetDataAsDirty();
        }

        public void SetModifiers(IReadOnlyList<MapModifier> modifiers)
        {
            Modifiers = modifiers;
            _chosenModifiers.Clear();
            UpdateEffects();
        }

        public void ToggleModifier(int index)
        {
            if (index < 0 || index >= Modifiers.Count) return;

            if (!_chosenModifiers.Remove(index)) _chosenModifiers.Add(index);
            UpdateEffects();
        }

        public bool IsModifierChosen(int index)
        {
            return _chosenModifiers.Contains(index);
        }

        private void UpdateEffects()
        {
            Effects = new MapEffects(Modifiers.Where((modifier, index) => _chosenModifiers.Contains(index)));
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
