using Agate.MVC.Base;
using Roguelike.Module.Items;
using UnityEngine;

namespace Roguelike.Module.ItemDrop
{
    public class ItemDropModel : BaseModel, IItemDropModel
    {
        public Item Item { get; private set; }
        // The player's magnet, once the drop is in its range.
        public Transform Target { get; private set; }
        // The same as experience orbs: faster than the player.
        public float Speed { get; private set; } = 8f;

        public void SetItem(Item item)
        {
            Item = item;
            Target = null;
            SetDataAsDirty();
        }

        public void SetTarget(Transform target)
        {
            Target = target;
            SetDataAsDirty();
        }
    }
}
