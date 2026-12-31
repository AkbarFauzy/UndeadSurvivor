using System.Collections.Generic;
using Agate.MVC.Base;

namespace Roguelike.Module.PassiveTree
{
    public interface IPassiveTreeModel : IBaseModel
    {
        public IReadOnlyList<PassiveNode> Nodes { get; }
        public int Points { get; }
        public bool IsOpen { get; }
        public PassiveNode Selected { get; }
        public bool IsTaken(PassiveNode node);
        public bool IsReachable(PassiveNode node);
        public bool CanTake(PassiveNode node);
    }
}
