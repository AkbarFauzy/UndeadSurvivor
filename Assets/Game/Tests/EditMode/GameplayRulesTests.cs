using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using Agate.MVC.Base;
using Roguelike.Message;
using Roguelike.Module.Bullet;
using Roguelike.Module.EnemySpawner;
using Roguelike.Module.Exp;
using Roguelike.Module.Player;
using Roguelike.Module.Stats;
using Roguelike.Module.Weapon;

namespace Roguelike.Tests
{
    public class GameplayRulesTests
    {
        private readonly List<GameObject> _objects = new List<GameObject>();

        [SetUp]
        public void SetUp()
        {
            // The weapon and pool models look the player up by tag when they are created.
            NewObject("Player").tag = "Player";
        }

        [TearDown]
        public void TearDown()
        {
            foreach (var obj in _objects) Object.DestroyImmediate(obj);
            _objects.Clear();
        }

        private GameObject NewObject(string name)
        {
            var obj = new GameObject(name);
            _objects.Add(obj);
            return obj;
        }

        [TestCase(0, 0)]
        [TestCase(1, 1)]
        [TestCase(2, 2)]
        [TestCase(3, 3)]
        [TestCase(6, 3)]
        public void UpgradeSelection_HasNoEmptyOrRepeatedCards(int weaponsLeft, int expectedCards)
        {
            var manager = new WeaponManagerController();
            for (int i = 0; i < weaponsLeft; i++)
            {
                manager.Model.AvailableWeapon.Add(new WeaponController());
            }

            var selection = manager.GeneratePowerUpSelection();

            Assert.AreEqual(expectedCards, selection.Length);
            CollectionAssert.AllItemsAreNotNull(selection);
            Assert.AreEqual(expectedCards, selection.Select(option => option.Weapon).Distinct().Count());
        }

        [Test]
        public void BulletPool_NeverHoldsTheSameBulletTwice()
        {
            var pool = new BulletPoolModel();
            var bullet = NewObject("Bullet");

            pool.EnqueueBullet(bullet);
            pool.EnqueueBullet(bullet);

            Assert.AreEqual(1, pool.GetCurrentPoolSize());
            Assert.AreSame(bullet, pool.DequeueBullet());
            Assert.IsNull(pool.DequeueBullet());
        }

        [Test]
        public void MinePool_CountsARepeatedDespawnOnce()
        {
            var pool = new WeaponSpawnerPoolModel();
            var mine = NewObject("Mine");
            pool.SetObjectOnFieldCount(1);

            pool.EnqueueBullet(mine);
            pool.EnqueueBullet(mine);

            Assert.AreEqual(1, pool.GetCurrentPoolSize());
            Assert.AreEqual(0, pool.ObjectOnFieldCount);
            Assert.AreSame(mine, pool.DequeueBullet());
            Assert.IsNull(pool.DequeueBullet());
            Assert.AreEqual(1, pool.ObjectOnFieldCount);
        }

        [Test]
        public void Experience_LevelsUpAtTheThresholdAndKeepsTheRest()
        {
            var levelManager = new LevelManagerController();
            var player = NewPlayer(levelManager);
            int first = levelManager.GetXPForLevel(1);
            int second = levelManager.GetXPForLevel(2);

            WithSubscriber<PlayerLevelUpMessage>(levels =>
            {
                player.OnPickupExp(new PickupExpOrbMessage(null, first - 1));
                Assert.AreEqual(1, player.Model.Level);

                player.OnPickupExp(new PickupExpOrbMessage(null, 1));
                Assert.AreEqual(2, player.Model.Level);
                Assert.AreEqual(0, player.Model.Experience);

                player.OnPickupExp(new PickupExpOrbMessage(null, second + 3));
                Assert.AreEqual(3, player.Model.Level);
                Assert.AreEqual(3, player.Model.Experience);

                CollectionAssert.AreEqual(new[] { 2, 3 }, levels.Select(m => m.Level).ToArray());
            });
        }

        [Test]
        public void Experience_OneBigPickupCanGiveSeveralLevels()
        {
            var levelManager = new LevelManagerController();
            var player = NewPlayer(levelManager);
            int twoLevels = levelManager.GetXPForLevel(1) + levelManager.GetXPForLevel(2);

            WithSubscriber<PlayerLevelUpMessage>(levels =>
            {
                player.OnPickupExp(new PickupExpOrbMessage(null, twoLevels));
                Assert.AreEqual(3, player.Model.Level);
                Assert.AreEqual(2, levels.Count);
            });
        }

        [Test]
        public void GameOver_IsSentOnceAndADeadPlayerGainsNothing()
        {
            var levelManager = new LevelManagerController();
            var player = NewPlayer(levelManager);

            WithSubscriber<GameOverMessage>(gameOvers =>
            {
                player.PlayerTakeDamage(new PlayerTakeDamageMessage(1000f));
                player.PlayerTakeDamage(new PlayerTakeDamageMessage(1000f));
                player.OnPickupExp(new PickupExpOrbMessage(null, levelManager.GetXPForLevel(1)));

                Assert.AreEqual(1, gameOvers.Count);
                Assert.AreEqual(1, player.Model.Level);
            });
        }

        [TestCase(0f, 4)]
        [TestCase(50f, 12)]
        [TestCase(100f, 20)]
        [TestCase(500f, 20)]
        public void EnemyTarget_RisesFromStartCountToPoolSize(float time, int expected)
        {
            var stat = ScriptableObject.CreateInstance<EnemySpawnerScriptableObject>();
            stat.StartCount = 4;
            stat.PoolSize = 20;
            stat.RampDuration = 100f;

            Assert.AreEqual(expected, stat.GetTargetAlive(time));

            Object.DestroyImmediate(stat);
        }

        private static PlayerController NewPlayer(LevelManagerController levelManager)
        {
            var player = new PlayerController();
            Context.Instance.RegisterDependencies(typeof(LevelManagerController), levelManager);
            Context.Instance.RegisterDependencies(typeof(StatsController), new StatsController());
            Context.Instance.InjectDependencies(player);
            Context.Instance.UnregisterDependencies(typeof(StatsController));
            Context.Instance.UnregisterDependencies(typeof(LevelManagerController));
            ((PlayerModel)player.Model).SetHealth(10f);
            return player;
        }

        private static void WithSubscriber<TMessage>(System.Action<List<TMessage>> body) where TMessage : struct
        {
            var received = new List<TMessage>();
            System.Action<TMessage> subscriber = received.Add;
            Context.Instance.Subscribe(subscriber);
            try
            {
                body(received);
            }
            finally
            {
                Context.Instance.Unsubscribe(subscriber);
            }
        }
    }
}
