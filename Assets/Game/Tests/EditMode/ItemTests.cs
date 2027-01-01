using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using Roguelike.Module.Items;
using Roguelike.Module.Stats;

namespace Roguelike.Tests
{
    public class ItemTests
    {
        private ItemListScriptableObject _list;

        [SetUp]
        public void SetUp()
        {
            _list = Resources.Load<ItemListScriptableObject>("Prefab/Items/ItemList");
        }

        private ItemStashModel NewStash()
        {
            var stash = new ItemStashModel();
            stash.SetList(_list);
            return stash;
        }

        private Item NewItem(string baseId, params StatModifier[] affixes)
        {
            var itemBase = _list.Bases.Single(candidate => candidate.name == baseId);
            return new Item(itemBase, itemBase.Name, ItemRarity.Magic, affixes.ToList());
        }

        [Test]
        public void ItemList_IsComplete()
        {
            foreach (var itemBase in _list.Bases)
            {
                Assert.IsNotNull(itemBase.Icon, itemBase.name);
                Assert.IsNotEmpty(itemBase.Name, itemBase.name);
                Assert.IsNotEmpty(itemBase.Modifiers, itemBase.name);
            }
            CollectionAssert.AllItemsAreUnique(_list.Bases.Select(itemBase => itemBase.name));

            foreach (ItemSlot slot in System.Enum.GetValues(typeof(ItemSlot)))
            {
                Assert.IsTrue(_list.Bases.Any(itemBase => itemBase.Slot == slot && itemBase.FromMap == 0), slot.ToString());
                // A rare item needs up to four different bonuses.
                Assert.GreaterOrEqual(_list.Affixes.Count(affix => affix.Slots.Contains(slot)), 4, slot.ToString());
            }
            foreach (var affix in _list.Affixes)
            {
                Assert.Greater(affix.Step, 0f, affix.Name);
                Assert.LessOrEqual(affix.Min, affix.Max, affix.Name);
            }
        }

        [TestCase(ItemRarity.Normal, 0, 0)]
        [TestCase(ItemRarity.Magic, 1, 2)]
        [TestCase(ItemRarity.Rare, 3, 4)]
        public void Generator_GivesEachRarityItsNumberOfBonuses(ItemRarity rarity, int min, int max)
        {
            for (int i = 0; i < 100; i++)
            {
                Item item = ItemGenerator.Create(_list, rarity, 4);

                Assert.That(item.Affixes.Count, Is.InRange(min, max));
                Assert.AreEqual(item.Affixes.Count, item.Affixes.Select(modifier => modifier.Stat).Distinct().Count());
                Assert.IsTrue(item.Affixes.All(modifier => modifier.Value != 0f));
            }
        }

        [Test]
        public void Generator_KeepsLaterItemsOffTheFirstMap()
        {
            for (int i = 0; i < 100; i++)
            {
                Assert.AreEqual(0, ItemGenerator.Create(_list, ItemRarity.Normal, 0).Base.FromMap);
            }
        }

        [Test]
        public void Stash_WearsOneItemPerSlot()
        {
            var stash = NewStash();
            Item first = NewItem("CopperRing");
            Item second = NewItem("RubyRing");
            Item boots = NewItem("WornBoots");
            foreach (var item in new[] { first, second, boots }) stash.Add(item);

            Assert.IsTrue(stash.CanFillEmptySlot);
            stash.Equip(boots);
            Assert.IsTrue(stash.CanFillEmptySlot);
            stash.Equip(first);
            // The second ring has no empty slot to go to.
            Assert.IsFalse(stash.CanFillEmptySlot);
            stash.Equip(second);

            Assert.IsFalse(first.IsEquipped);
            Assert.AreSame(second, stash.GetEquipped(ItemSlot.Ring));
            Assert.AreSame(boots, stash.GetEquipped(ItemSlot.Boots));

            stash.Unequip(second);
            Assert.IsNull(stash.GetEquipped(ItemSlot.Ring));
        }

        [Test]
        public void Stash_TakesNothingWhenFull()
        {
            var stash = NewStash();
            for (int i = 0; i < _list.StashSize; i++) Assert.IsTrue(stash.Add(NewItem("IronCap")));

            Assert.IsTrue(stash.IsFull);
            Assert.IsFalse(stash.Add(NewItem("IronCap")));
            Assert.AreEqual(_list.StashSize, stash.Items.Count);
        }

        [Test]
        public void Stash_SavesAndLoadsEverything()
        {
            var stash = NewStash();
            stash.Add(NewItem("RubyRing", new StatModifier(StatType.HealthRegen, ModifierType.Flat, 0.12f)));
            stash.Add(NewItem("IronCap"));
            stash.Equip(stash.Items[0]);

            var loaded = NewStash();
            loaded.LoadJson(stash.ToJson());

            Assert.AreEqual(2, loaded.Items.Count);
            Item ring = loaded.GetEquipped(ItemSlot.Ring);
            Assert.AreEqual("Ruby ring", ring.Name);
            Assert.AreEqual(ItemRarity.Magic, ring.Rarity);
            CollectionAssert.AreEqual(stash.Items[0].GetModifiers().ToList(), ring.GetModifiers().ToList());
            Assert.IsFalse(loaded.Items[1].IsEquipped);
        }

        [Test]
        public void Stash_LoadsAnEmptySaveAndDropsUnknownItems()
        {
            var stash = NewStash();
            stash.LoadJson("");
            Assert.IsEmpty(stash.Items);

            stash.Add(NewItem("IronCap"));
            string json = stash.ToJson().Replace("IronCap", "RemovedItem");
            stash.LoadJson(json);
            Assert.IsEmpty(stash.Items);
        }
    }
}
