using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using Roguelike.Module.PassiveTree;
using Roguelike.Module.Player;
using Roguelike.Module.Stats;

namespace Roguelike.Tests
{
    public class PassiveTreeTests
    {
        [Test]
        public void Stats_WithoutBonusesKeepTheBaseValue()
        {
            var stats = new StatsController();

            foreach (StatType stat in System.Enum.GetValues(typeof(StatType)))
            {
                Assert.AreEqual(3f, stats.Get(stat, 3f));
            }
            Assert.AreEqual(3f, stats.RollDamage(3f));
        }

        [Test]
        public void Stats_AddIncreasedAndMultiplyMore()
        {
            var stats = new StatsModel();
            stats.AddModifiers(new[]
            {
                new StatModifier(StatType.Damage, ModifierType.Flat, 2f),
                new StatModifier(StatType.Damage, ModifierType.Increased, 30f),
                new StatModifier(StatType.Damage, ModifierType.Increased, 20f),
                new StatModifier(StatType.Damage, ModifierType.More, 100f),
                new StatModifier(StatType.Damage, ModifierType.More, -50f),
                new StatModifier(StatType.MoveSpeed, ModifierType.Increased, 500f),
            });

            Assert.AreEqual(15f, stats.Get(StatType.Damage, 8f), 0.001f);
        }

        [Test]
        public void Stats_NeverGoBelowZero()
        {
            var stats = new StatsModel();
            stats.AddModifiers(new[] { new StatModifier(StatType.DamageTaken, ModifierType.Increased, -150f) });

            Assert.AreEqual(0f, stats.Get(StatType.DamageTaken, 5f));
        }

        [Test]
        public void Damage_CertainCriticalHitUsesCritDamage()
        {
            var stats = new StatsController();
            stats.AddModifiers(new[]
            {
                new StatModifier(StatType.CritChance, ModifierType.Flat, 101f),
                new StatModifier(StatType.CritDamage, ModifierType.Flat, 50f),
            });

            Assert.AreEqual(6f, stats.RollDamage(3f), 0.001f);
        }

        [TestCase(ModifierType.Flat, 5f, "+5% critical hit chance")]
        [TestCase(ModifierType.Increased, -10f, "10% reduced critical hit chance")]
        [TestCase(ModifierType.More, 40f, "40% more critical hit chance")]
        public void Modifier_DescribesItself(ModifierType type, float value, string expected)
        {
            Assert.AreEqual(expected, new StatModifier(StatType.CritChance, type, value).GetDescription());
        }

        [Test]
        public void Tree_OnlyTakesConnectedNodesAndSpendsPoints()
        {
            var start = new PassiveNode { Id = "start", Type = PassiveNodeType.Start };
            var near = new PassiveNode { Id = "near", Type = PassiveNodeType.Small, Links = new List<string> { "start" } };
            var far = new PassiveNode { Id = "far", Type = PassiveNodeType.Small, Links = new List<string> { "near" } };
            var tree = new PassiveTreeModel();
            tree.SetNodes(new[] { start, near, far });

            Assert.IsFalse(tree.Take(near), "No points yet");
            tree.AddPoint();
            Assert.IsFalse(tree.Take(far), "Not connected yet");
            Assert.IsTrue(tree.Take(near));
            Assert.AreEqual(0, tree.Points);

            tree.AddPoint();
            Assert.IsFalse(tree.Take(near), "Already taken");
            Assert.IsTrue(tree.Take(far));
            Assert.AreEqual(0, tree.Points);
        }

        [Test]
        public void TreeAsset_EveryNodeCanBeReachedAndDoesSomething()
        {
            var nodes = Resources.Load<PassiveTreeScriptableObject>("Prefab/PassiveTree/PassiveTree").Nodes;
            var ids = nodes.Select(node => node.Id).ToList();

            CollectionAssert.AllItemsAreUnique(ids);
            CollectionAssert.IsSubsetOf(nodes.SelectMany(node => node.Links).Distinct(), ids);
            Assert.AreEqual(1, nodes.Count(node => node.Type == PassiveNodeType.Start));

            var tree = new PassiveTreeModel();
            tree.SetNodes(nodes);
            for (int i = 1; i < nodes.Count; i++)
            {
                tree.AddPoint();
                PassiveNode next = nodes.FirstOrDefault(tree.CanTake);
                Assert.IsNotNull(next, "Unreachable: " + string.Join(", ", nodes.Where(node => !tree.IsTaken(node)).Select(node => node.Id)));
                Assert.IsNotEmpty(next.Modifiers, next.Id);
                tree.Take(next);
            }
        }

        [Test]
        public void MaxHealth_GainsHealAndLossesOnlyCutTheTop()
        {
            var player = new PlayerModel();
            player.SetHealth(10f);
            player.TakeDamage(5f);

            player.ChangeMaxHealth(12f);
            Assert.AreEqual(7f, player.CurrentHealth);

            player.ChangeMaxHealth(6f);
            Assert.AreEqual(6f, player.CurrentHealth);
            Assert.AreEqual(10f, player.BaseMaxHealth);
        }

        [Test]
        public void ExperienceBonus_FractionsAddUp()
        {
            var player = new PlayerModel();

            for (int i = 0; i < 10; i++) player.AddExperience(1.1f);

            Assert.AreEqual(11, player.Experience);
        }
    }
}
