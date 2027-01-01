using System.Linq;
using NUnit.Framework;
using UnityEngine;
using Roguelike.Module.Items;
using Roguelike.Module.MapProgress;
using Roguelike.Module.Stats;

namespace Roguelike.Tests
{
    public class MapTests
    {
        private static MapProgressModel NewProgress(int maps)
        {
            var progress = new MapProgressModel();
            progress.SetMaps(new MapScriptableObject[maps]);
            return progress;
        }

        [Test]
        public void Progress_StartsWithOnlyTheFirstMap()
        {
            var progress = NewProgress(3);

            Assert.IsTrue(progress.Select(0));
            Assert.IsFalse(progress.Select(1));
            Assert.AreEqual(0, progress.SelectedIndex);
        }

        [Test]
        public void Progress_WinningUnlocksTheNextMapOnly()
        {
            var progress = NewProgress(3);

            progress.CompleteSelected();

            Assert.AreEqual(2, progress.UnlockedCount);
            Assert.IsTrue(progress.Select(1));
            Assert.IsFalse(progress.Select(2));
        }

        [Test]
        public void Progress_ReplayingAnEarlyMapKeepsLaterUnlocks()
        {
            var progress = NewProgress(5);
            progress.SetUnlockedCount(4);

            progress.Select(0);
            progress.CompleteSelected();

            Assert.AreEqual(4, progress.UnlockedCount);
        }

        [Test]
        public void Progress_LastMapHasNoNext()
        {
            var progress = NewProgress(2);
            progress.SetUnlockedCount(2);
            progress.Select(1);

            progress.CompleteSelected();

            Assert.AreEqual(2, progress.UnlockedCount);
            Assert.IsFalse(progress.HasNext);
        }

        [Test]
        public void MapAssets_EachHaveOneBossThatEndsTheMap()
        {
            var maps = Resources.Load<MapListScriptableObject>("Prefab/Map/MapList").Maps;

            Assert.AreEqual(5, maps.Count);
            CollectionAssert.AllItemsAreNotNull(maps);
            foreach (var map in maps)
            {
                Assert.IsTrue(map.Enemies.All(enemy => enemy.Enemy != null), map.name);
                Assert.IsTrue(map.Obstacles.All(obstacle => obstacle != null), map.name);
                Assert.IsTrue(map.Enemies.Any(enemy => enemy.SpawnAt == 0f), map.name);

                var boss = map.Enemies.Single(enemy => enemy.IsFinalBoss);
                Assert.IsFalse(boss.Enemy.IsRespawn, map.name);
                Assert.AreEqual(1, boss.Enemy.PoolSize, map.name);
            }
        }

        [Test]
        public void Effects_AreNeutralWithoutModifiers()
        {
            var effects = NewProgress(1).Effects;

            Assert.AreEqual(1f, effects.ItemMultiplier);
            Assert.AreEqual(1f, effects.EnemyHealth * effects.BossHealth * effects.EnemyDamage * effects.EnemySpeed * effects.EnemyCount);
            Assert.IsEmpty(effects.Player);
        }

        [Test]
        public void Modifiers_AddTheirBonusesAndMultiplyTheirEffects()
        {
            var progress = NewProgress(2);
            progress.SetUnlockedCount(2);
            progress.SetModifiers(new[]
            {
                new MapModifier { ItemBonus = 20f, EnemyHealth = 1.5f },
                new MapModifier { ItemBonus = 25f, EnemyHealth = 2f },
                new MapModifier { ItemBonus = 40f, EnemyDamage = 3f },
            });

            progress.ToggleModifier(0);
            progress.ToggleModifier(1);
            Assert.AreEqual(1.45f, progress.Effects.ItemMultiplier, 0.001f);
            Assert.AreEqual(3f, progress.Effects.EnemyHealth, 0.001f);
            Assert.AreEqual(1f, progress.Effects.EnemyDamage);

            // Another map keeps them, a second tap removes one.
            progress.Select(1);
            progress.ToggleModifier(0);
            Assert.IsFalse(progress.IsModifierChosen(0));
            Assert.IsTrue(progress.IsModifierChosen(1));
            Assert.AreEqual(2f, progress.Effects.EnemyHealth, 0.001f);
        }

        [Test]
        public void ModifierAssets_EachMakeTheMapHarderAndTheItemsBetter()
        {
            var modifiers = Resources.Load<MapListScriptableObject>("Prefab/Map/MapList").Modifiers;

            Assert.AreEqual(8, modifiers.Count);
            CollectionAssert.AllItemsAreUnique(modifiers.Select(modifier => modifier.Name));
            foreach (var modifier in modifiers)
            {
                Assert.Greater(modifier.ItemBonus, 0f, modifier.Name);
                Assert.IsNotEmpty(modifier.Description, modifier.Name);
                var enemies = new[] { modifier.EnemyHealth, modifier.BossHealth, modifier.EnemyDamage, modifier.EnemySpeed, modifier.EnemyCount };
                Assert.IsTrue(enemies.All(value => value >= 1f), modifier.Name);
                Assert.IsTrue(modifier.Player.All(change => change.Type == ModifierType.More && change.Value < 0f), modifier.Name);
                Assert.IsTrue(enemies.Any(value => value > 1f) || modifier.Player.Count > 0, modifier.Name);
            }
        }

        [Test]
        public void ItemBonus_MakesRareItemsMoreLikely()
        {
            var list = Resources.Load<ItemListScriptableObject>("Prefab/Items/ItemList");
            // High enough that every boss item is rare.
            float mapBonus = (101f / list.BossRareChance - 1f) * 100f / list.MapBonusForRarity * 100f;

            for (int i = 0; i < 200; i++)
            {
                Assert.AreEqual(ItemRarity.Rare, ItemGenerator.RollRarity(list, true, mapBonus));
            }
        }
    }
}
