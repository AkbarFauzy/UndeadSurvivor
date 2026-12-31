using Agate.MVC.Base;

namespace Roguelike.Module.ItemDrop
{
    public interface IItemDropPoolModel : IBaseModel
    {
        public string Notice { get; }
        public UnityEngine.Color NoticeColor { get; }
        // Goes up with every notice, so that the same text can be shown twice.
        public int NoticeCount { get; }
    }
}
