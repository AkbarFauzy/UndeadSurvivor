using Roguelike.Module.Items;

namespace Roguelike.Message
{
    public struct ItemFoundMessage
    {
        public Item Item { get; }

        public ItemFoundMessage(Item item)
        {
            Item = item;
        }
    }
}
