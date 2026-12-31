using Agate.MVC.Base;
using Roguelike.Module.Items;

namespace Roguelike.Module.ItemDrop
{
    public interface IItemDropModel : IBaseModel
    {
        // Null while the drop waits to be used again.
        public Item Item { get; }
    }
}
