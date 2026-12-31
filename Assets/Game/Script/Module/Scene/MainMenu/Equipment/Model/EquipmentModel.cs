using System.Collections.Generic;
using System.Linq;
using Agate.MVC.Base;
using Roguelike.Module.Items;

namespace Roguelike.Module.Equipment
{
    public class EquipmentModel : BaseModel, IEquipmentModel
    {
        public bool IsOpen { get; private set; }
        public IReadOnlyList<Item> Items { get; private set; } = new List<Item>();
        public int StashSize { get; private set; }
        public Item Selected { get; private set; }
        public Item Worn => Selected != null ? GetWorn(Selected.Base.Slot) : null;
        public bool IsDestroyArmed { get; private set; }

        public Item GetWorn(ItemSlot slot)
        {
            return Items.FirstOrDefault(item => item.IsEquipped && item.Base.Slot == slot);
        }

        public void SetIsOpen(bool isOpen)
        {
            IsOpen = isOpen;
            SetDataAsDirty();
        }

        public void SetItems(IReadOnlyList<Item> items, int stashSize)
        {
            Items = items;
            StashSize = stashSize;
            SetDataAsDirty();
        }

        public void SetSelected(Item item)
        {
            Selected = item;
            IsDestroyArmed = false;
            SetDataAsDirty();
        }

        public void ArmDestroy()
        {
            IsDestroyArmed = true;
            SetDataAsDirty();
        }
    }
}
