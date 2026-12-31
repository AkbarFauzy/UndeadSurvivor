using Agate.MVC.Base;
using Roguelike.Module.Items;
using UnityEngine;

namespace Roguelike.Module.ItemDrop
{
    // One item on the ground.
    public class ItemDropController : ObjectController<ItemDropController, ItemDropModel, IItemDropModel, ItemDropView>
    {
        private ItemDropPoolController _pool;

        public void Init(ItemDropModel model, ItemDropView view, ItemDropPoolController pool)
        {
            _model = model;
            _pool = pool;
            SetView(view);
        }

        public override void SetView(ItemDropView view)
        {
            base.SetView(view);
            view.SetCallbacks(OnTick, OnMagnetRange, OnTouchPlayer);
        }

        public void Drop(Item item, Vector2 position)
        {
            _model.SetItem(item);
            _view.transform.position = position;
            _view.gameObject.SetActive(true);
        }

        private void OnTick()
        {
            if (_model.Target == null) return;

            _view.transform.position = Vector2.MoveTowards(_view.transform.position, _model.Target.position, _model.Speed * Time.deltaTime);
        }

        private void OnMagnetRange(Transform magnet)
        {
            // With a full stash it stays where it is.
            if (_pool.CanCollect) _model.SetTarget(magnet);
        }

        private void OnTouchPlayer()
        {
            if (_model.Item == null) return;
            if (!_pool.Collect(_model.Item))
            {
                // The stash filled up while it was flying: leave it here instead of pulling it along.
                _model.SetTarget(null);
                return;
            }

            _view.gameObject.SetActive(false);
            _model.SetItem(null);
            _pool.Free(this);
        }
    }
}
