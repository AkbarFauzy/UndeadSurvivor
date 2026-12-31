using System.Collections.Generic;
using Agate.MVC.Base;
using Roguelike.Module.Items;

namespace Roguelike.Module.Equipment
{
    public interface IEquipmentModel : IBaseModel
    {
        public bool IsOpen { get; }
        public IReadOnlyList<Item> Items { get; }
        public int StashSize { get; }
        // Null when nothing is chosen.
        public Item Selected { get; }
        // The item worn in the slot of the chosen item, if any.
        public Item Worn { get; }
        // The next tap on Destroy destroys the chosen item.
        public bool IsDestroyArmed { get; }
        public Item GetWorn(ItemSlot slot);
    }
}
