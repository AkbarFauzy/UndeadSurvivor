using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Agate.MVC.Base;
using Roguelike.Module.Stats;
using UnityEngine;

namespace Roguelike.Module.Items
{
    // The items the player has found and wears. Lives across scenes; every change is saved.
    public class ItemStashController : DataController<ItemStashController, ItemStashModel, IItemStashModel>
    {
        private const string ItemsKey = "Items";

        public override IEnumerator Initialize()
        {
            yield return base.Initialize();
            _model.SetList(Resources.Load<ItemListScriptableObject>("Prefab/Items/ItemList"));
            try
            {
                _model.LoadJson(PlayerPrefs.GetString(ItemsKey));
            }
            catch (ArgumentException exception)
            {
                // A damaged save must not stop the game from starting.
                Debug.LogWarning($"The saved items could not be read: {exception.Message}");
            }
        }

        // False when the stash is full.
        public bool Add(Item item)
        {
            if (!_model.Add(item)) return false;

            Save();
            return true;
        }

        public void Equip(Item item)
        {
            _model.Equip(item);
            Save();
        }

        public void Unequip(Item item)
        {
            _model.Unequip(item);
            Save();
        }

        public void Remove(Item item)
        {
            _model.Remove(item);
            Save();
        }

        public List<StatModifier> GetEquippedModifiers()
        {
            return _model.Items.Where(item => item.IsEquipped).SelectMany(item => item.GetModifiers()).ToList();
        }

        private void Save()
        {
            PlayerPrefs.SetString(ItemsKey, _model.ToJson());
            PlayerPrefs.Save();
        }
    }
}
