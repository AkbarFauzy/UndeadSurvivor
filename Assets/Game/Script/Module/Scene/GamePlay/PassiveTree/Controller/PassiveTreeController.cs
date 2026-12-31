using Agate.MVC.Base;
using Roguelike.Message;
using Roguelike.Module.Stats;
using UnityEngine;

namespace Roguelike.Module.PassiveTree
{
    public class PassiveTreeController : ObjectController<PassiveTreeController, PassiveTreeModel, IPassiveTreeModel, PassiveTreeView>
    {
        private StatsController _stats;

        public override void SetView(PassiveTreeView view)
        {
            // The view draws the nodes as soon as it gets the model.
            _model.SetNodes(view.Tree.Nodes);
            view.SetCallbacks(OnToggle, OnClose, OnSelectNode, OnTakeSelected);
            base.SetView(view);
        }

        public void OnPlayerLevelUp(PlayerLevelUpMessage message)
        {
            _model.AddPoint();
        }

        public void TakeNode(PassiveNode node)
        {
            if (_model.Take(node))
            {
                _stats.AddModifiers(node.Modifiers);
            }
        }

        private void OnToggle()
        {
            if (_model.IsOpen)
            {
                OnClose();
                return;
            }

            // Time is already stopped by the upgrade cards or Game Over.
            if (Time.timeScale == 0f) return;

            Time.timeScale = 0f;
            _model.SetIsOpen(true);
        }

        private void OnClose()
        {
            if (!_model.IsOpen) return;

            _model.SetIsOpen(false);
            Time.timeScale = 1f;
        }

        // The first tap shows what a node does, a second tap on it takes it.
        private void OnSelectNode(PassiveNode node)
        {
            if (_model.Selected == node)
            {
                TakeNode(node);
                return;
            }
            _model.SetSelected(node);
        }

        private void OnTakeSelected()
        {
            TakeNode(_model.Selected);
        }
    }
}
