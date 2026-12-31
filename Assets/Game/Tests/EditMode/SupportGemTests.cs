using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using Agate.MVC.Base;
using Roguelike.Module.Enemy;
using Roguelike.Module.Stats;
using Roguelike.Module.SupportGem;
using Roguelike.Module.Weapon;
using Roguelike.Utility;

namespace Roguelike.Tests
{
    public class SupportGemTests
    {
        private readonly List<Object> _objects = new List<Object>();
        private SupportGemListScriptableObject _list;

        [SetUp]
        public void SetUp()
        {
            // The weapon and enemy models look the player up by tag when they are created.
            var player = new GameObject("Player") { tag = "Player" };
            _objects.Add(player);
            _list = Resources.Load<SupportGemListScriptableObject>("Prefab/SupportGem/SupportGemList");
        }

        [TearDown]
        public void TearDown()
        {
            foreach (var obj in _objects) Object.DestroyImmediate(obj);
            _objects.Clear();
        }

        private WeaponModel NewWeapon(WeaponName name, int level, WeaponController controller = null)
        {
            var model = controller != null ? (WeaponModel)controller.Model : new WeaponModel();
            var stats = new List<WeaponScriptableObject>();
            for (int i = 0; i < 3; i++)
            {
                var stat = ScriptableObject.CreateInstance<WeaponScriptableObject>();
                _objects.Add(stat);
                stats.Add(stat);
            }
            model.SetStats(stats);
            model.SetWeaponName(name);
            for (int i = 0; i < level; i++) model.LevelUpWeapon();
            return model;
        }

        private SupportGemScriptableObject Gem(string name)
        {
            return _list.Gems.Single(gem => gem.Name == name);
        }

        [Test]
        public void GemList_IsComplete()
        {
            Assert.IsNotEmpty(_list.Gems);
            Assert.Greater(_list.HitEffects.BurnDuration, 0f);
            foreach (var gem in _list.Gems)
            {
                Assert.IsNotNull(gem.Icon, gem.name);
                Assert.IsNotEmpty(gem.Name, gem.name);
                Assert.IsNotEmpty(gem.Modifiers, gem.name);
                Assert.IsNotEmpty(gem.Weapons, gem.name);
                CollectionAssert.AllItemsAreUnique(gem.Weapons, gem.name);
            }
            foreach (WeaponName weapon in System.Enum.GetValues(typeof(WeaponName)))
            {
                Assert.GreaterOrEqual(_list.Gems.Count(gem => gem.Weapons.Contains(weapon)), 3, weapon.ToString());
            }
        }

        [Test]
        public void Weapon_TakesOneGemPerLevelAndNoneTwice()
        {
            var gun = NewWeapon(WeaponName.DefaultWeapon, 1);

            Assert.IsTrue(gun.AddGem(Gem("Volley")));
            Assert.IsFalse(gun.AddGem(Gem("Impale")));

            gun.LevelUpWeapon();
            Assert.IsFalse(gun.AddGem(Gem("Volley")));
            Assert.IsTrue(gun.AddGem(Gem("Impale")));
            Assert.AreEqual(2, gun.Gems.Count);
        }

        [Test]
        public void Weapon_RefusesGemsForOtherWeapons()
        {
            Assert.IsFalse(NewWeapon(WeaponName.Laser, 3).AddGem(Gem("Volley")));
        }

        [Test]
        public void Gem_ChangesOnlyItsOwnWeapon()
        {
            var stats = new StatsModel();
            stats.AddModifiers(new[] { new StatModifier(StatType.Projectiles, ModifierType.Flat, 1f) });
            var gun = NewWeapon(WeaponName.DefaultWeapon, 1);
            gun.AddGem(Gem("Volley"));

            Assert.AreEqual(3f, stats.Get(StatType.Projectiles, 0f, gun.GemModifiers));
            Assert.AreEqual(1f, stats.Get(StatType.Projectiles, 0f));
        }

        [Test]
        public void Selection_OffersOnlyGemsThatFitAWeaponInUse()
        {
            var manager = new WeaponManagerController();
            var model = (WeaponManagerModel)manager.Model;
            model.SetSupportGems(_list);
            foreach (var name in new[] { WeaponName.DefaultWeapon, WeaponName.Laser })
            {
                var weapon = new WeaponController();
                NewWeapon(name, 3, weapon);
                model.AddWeapon(weapon);
            }
            var unused = new WeaponController();
            NewWeapon(WeaponName.Shuriken, 0, unused);
            model.AddAvailableWeapon(unused);

            for (int i = 0; i < 50; i++)
            {
                var selection = manager.GeneratePowerUpSelection();

                Assert.AreEqual(3, selection.Length);
                Assert.AreEqual(3, selection.Select(option => option.Weapon).Distinct().Count());
                foreach (var option in selection)
                {
                    Assert.AreEqual(option.Weapon == unused, option.Gem == null);
                    if (option.Gem != null) Assert.IsTrue(option.Weapon.Model.CanTakeGem(option.Gem));
                }
            }
        }

        [Test]
        public void Hit_DoesNotTouchAnEnemyThatJustDied()
        {
            var weapon = new WeaponController();
            Context.Instance.RegisterDependencies(typeof(StatsController), new StatsController());
            Context.Instance.InjectDependencies(weapon);
            Context.Instance.UnregisterDependencies(typeof(StatsController));
            var enemyObject = new GameObject("Enemy");
            _objects.Add(enemyObject);
            var enemy = enemyObject.AddComponent<EnemyView>();
            int hits = 0;
            enemy.OnTakeDamage = damage =>
            {
                hits++;
                enemyObject.SetActive(false);
            };

            weapon.Hit(enemy, 1f);
            weapon.Hit(enemy, 1f);

            Assert.AreEqual(1, hits);
        }

        [Test]
        public void Burn_DealsItsDamageOnceAndKeepsTheStrongest()
        {
            var enemy = new EnemyModel();
            enemy.SetHealth(10f);

            enemy.Burn(2f, 2f);
            enemy.Burn(1f, 100f);
            enemy.PassEffectTime(1.5f);
            Assert.AreEqual(7f, enemy.Health, 0.001f);

            enemy.PassEffectTime(1.5f);
            enemy.PassEffectTime(1.5f);
            Assert.AreEqual(6f, enemy.Health, 0.001f);
            Assert.IsFalse(enemy.IsBurning);
        }

        [Test]
        public void Chill_SlowsUntilItEndsAndARespawnClearsIt()
        {
            var enemy = new EnemyModel();
            enemy.SetSpeed(4f);

            enemy.Chill(25f, 1f);
            Assert.AreEqual(3f, enemy.MoveSpeed, 0.001f);
            enemy.PassEffectTime(1.1f);
            Assert.AreEqual(4f, enemy.MoveSpeed, 0.001f);

            enemy.Chill(25f, 1f);
            enemy.Burn(1f, 1f);
            enemy.ResetHealth();
            Assert.AreEqual(4f, enemy.MoveSpeed, 0.001f);
            Assert.IsFalse(enemy.IsBurning);
        }
    }
}
