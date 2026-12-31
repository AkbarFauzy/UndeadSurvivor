using System.Collections.Generic;
using Agate.MVC.Base;

namespace Roguelike.Module.Items
{
    public interface IItemStashModel : IBaseModel
    {
        public ItemListScriptableObject List { get; }
        public IReadOnlyList<Item> Items { get; }
        public bool IsFull { get; }
        public bool CanFillEmptySlot { get; }
        public Item GetEquipped(ItemSlot slot);
    }
}
