using System.Collections.Generic;
using System.Linq;
using Agate.MVC.Base;

namespace Roguelike.Module.PassiveTree
{
    public class PassiveTreeModel : BaseModel, IPassiveTreeModel
    {
        private readonly HashSet<PassiveNode> _taken = new HashSet<PassiveNode>();

        public IReadOnlyList<PassiveNode> Nodes { get; private set; } = new List<PassiveNode>();
        public int Points { get; private set; }
        public bool IsOpen { get; private set; }
        public PassiveNode Selected { get; private set; }

        public void SetNodes(IReadOnlyList<PassiveNode> nodes)
        {
            Nodes = nodes;
            _taken.Clear();
            _taken.UnionWith(nodes.Where(node => node.Type == PassiveNodeType.Start));
            SetDataAsDirty();
        }

        public void AddPoint()
        {
            Points++;
            SetDataAsDirty();
        }

        public void SetIsOpen(bool isOpen)
        {
            IsOpen = isOpen;
            SetDataAsDirty();
        }

        public void SetSelected(PassiveNode node)
        {
            Selected = node;
            SetDataAsDirty();
        }

        public bool IsTaken(PassiveNode node)
        {
            return _taken.Contains(node);
        }

        // Next to a node that is already taken.
        public bool IsReachable(PassiveNode node)
        {
            return !IsTaken(node) && _taken.Any(taken => taken.Links.Contains(node.Id) || node.Links.Contains(taken.Id));
        }

        public bool CanTake(PassiveNode node)
        {
            return node != null && Points > 0 && IsReachable(node);
        }

        public bool Take(PassiveNode node)
        {
            if (!CanTake(node)) return false;

            Points--;
            _taken.Add(node);
            SetDataAsDirty();
            return true;
        }
    }
}
