using System.Linq;
using NUnit.Framework;
using UnityEngine;
using Roguelike.Module.MapProgress;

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
    }
}
