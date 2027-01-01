using Agate.MVC.Base;
using Roguelike.Message;
using Roguelike.Module.Items;
using Roguelike.Module.MapProgress;
using Roguelike.Module.Stats;
using UnityEngine;

namespace Roguelike.Module.ItemDrop
{
    // Items that enemies leave behind, and the bonuses of the items the player wears.
    public class ItemDropPoolController : ObjectController<ItemDropPoolController, ItemDropPoolModel, IItemDropPoolModel, ItemDropPoolView>
    {
        private static readonly Color WarningColor = new Color(1f, 0.5f, 0.45f);

        private ItemStashController _stash;
        private MapProgressController _mapProgress;
        private StatsController _stats;

        public bool CanCollect => !_stash.Model.IsFull;

        // Call it after the player and the weapons have their views: the worn items change them.
        public override void SetView(ItemDropPoolView view)
        {
            base.SetView(view);
            _stats.AddModifiers(_stash.GetEquippedModifiers());
        }

        public void OnEnemyDefeated(EnemyDefeatedMessage message)
        {
            bool isBoss = !message.IsRespawn;
            ItemListScriptableObject list = _stash.Model.List;
            MapEffects effects = _mapProgress.Model.Effects;
            if (!isBoss && Random.value * 100f >= list.DropChance * effects.ItemMultiplier) return;

            Item item = ItemGenerator.Create(list, ItemGenerator.RollRarity(list, isBoss, effects.ItemBonus), _mapProgress.Model.SelectedIndex);
            // The last boss ends the run, so there is no time to walk to its item.
            // With a full stash it falls to the ground, so an earlier boss's item can still be picked up.
            if (!isBoss || !Collect(item)) GetDrop().Drop(item, message.LastPosition);
        }

        public bool Collect(Item item)
        {
            if (!_stash.Add(item))
            {
                _model.SetNotice("Your stash is full", WarningColor);
                return false;
            }

            _model.SetNotice(item.Name, item.Rarity.GetColor());
            Publish<ItemFoundMessage>(new ItemFoundMessage(item));
            return true;
        }

        public void Free(ItemDropController drop)
        {
            _model.AddFree(drop);
        }

        private ItemDropController GetDrop()
        {
            ItemDropController drop = _model.TakeFree();
            if (drop != null) return drop;

            ItemDropView view = Object.Instantiate(_view.DropPrefab, _view.transform);
            view.gameObject.SetActive(false);
            drop = new ItemDropController();
            InjectDependencies(drop);
            drop.Init(new ItemDropModel(), view, this);
            return drop;
        }
    }
}
