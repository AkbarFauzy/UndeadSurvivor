using System.Collections.Generic;
using Agate.MVC.Base;
using UnityEngine;

namespace Roguelike.Module.ItemDrop
{
    public class ItemDropPoolModel : BaseModel, IItemDropPoolModel
    {
        private readonly Stack<ItemDropController> _free = new Stack<ItemDropController>();

        public string Notice { get; private set; } = "";
        public Color NoticeColor { get; private set; } = Color.white;
        public int NoticeCount { get; private set; }

        public void SetNotice(string notice, Color color)
        {
            Notice = notice;
            NoticeColor = color;
            NoticeCount++;
            SetDataAsDirty();
        }

        public ItemDropController TakeFree()
        {
            return _free.Count > 0 ? _free.Pop() : null;
        }

        public void AddFree(ItemDropController drop)
        {
            _free.Push(drop);
        }
    }
}
