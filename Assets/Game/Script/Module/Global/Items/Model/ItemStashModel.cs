using System;
using System.Collections.Generic;
using Agate.MVC.Base;
using UnityEngine;

namespace Roguelike.Module.Items
{
    public class ItemStashModel : BaseModel, IItemStashModel
    {
        [Serializable]
        private class SaveData
        {
            public List<Item> Items = new List<Item>();
        }

        private List<Item> _items = new List<Item>();

        public ItemListScriptableObject List { get; private set; }
        public IReadOnlyList<Item> Items => _items;
        public bool IsFull => _items.Count >= List.StashSize;
        // There is an item for a slot where nothing is worn.
        public bool CanFillEmptySlot => _items.Exists(item => GetEquipped(item.Base.Slot) == null);

        public void SetList(ItemListScriptableObject list)
        {
            List = list;
            SetDataAsDirty();
        }

        public Item GetEquipped(ItemSlot slot)
        {
            return _items.Find(item => item.IsEquipped && item.Base.Slot == slot);
        }

        public bool Add(Item item)
        {
            if (IsFull) return false;

            _items.Add(item);
            SetDataAsDirty();
            return true;
        }

        public void Equip(Item item)
        {
            if (!_items.Contains(item)) return;

            GetEquipped(item.Base.Slot)?.SetIsEquipped(false);
            item.SetIsEquipped(true);
            SetDataAsDirty();
        }

        public void Unequip(Item item)
        {
            item.SetIsEquipped(false);
            SetDataAsDirty();
        }

        public void Remove(Item item)
        {
            _items.Remove(item);
            SetDataAsDirty();
        }

        public string ToJson()
        {
            return JsonUtility.ToJson(new SaveData { Items = _items });
        }

        public void LoadJson(string json)
        {
            SaveData data = string.IsNullOrEmpty(json) ? new SaveData() : JsonUtility.FromJson<SaveData>(json);
            foreach (var item in data.Items)
            {
                item.SetBase(List.Bases.Find(itemBase => itemBase.name == item.BaseId));
            }
            // An item whose asset is gone from the game can no longer be shown or used.
            _items = data.Items.FindAll(item => item.Base != null);
            SetDataAsDirty();
        }
    }
}
