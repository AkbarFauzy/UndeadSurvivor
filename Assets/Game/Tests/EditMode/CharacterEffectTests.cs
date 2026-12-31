using NUnit.Framework;
using UnityEngine;
using Roguelike.Module.CharacterSprite;

namespace Roguelike.Tests
{
    public class CharacterEffectTests
    {
        [TestCase("Prefab/Player/PlayerView")]
        [TestCase("Prefab/Enemy/Enemy1/Enemy")]
        [TestCase("Prefab/Enemy/Enemy2/Enemy2")]
        [TestCase("Prefab/Enemy/Enemy3/Enemy3")]
        [TestCase("Prefab/Enemy/Boss1/Boss")]
        [TestCase("Prefab/Enemy/Boss2/Boss2")]
        public void Character_HasADeathWithAllItsPictures(string path)
        {
            DeathEffect death = Resources.Load<GameObject>(path).GetComponent<DeathEffect>();

            Assert.IsNotNull(death);
            Assert.Greater(death.BodyFrames.Length + death.BurstFrames.Length, 0);
            CollectionAssert.AllItemsAreNotNull(death.BodyFrames);
            CollectionAssert.AllItemsAreNotNull(death.BurstFrames);
        }

        [TestCase("Prefab/Enemy/Boss1/Boss")]
        [TestCase("Prefab/Enemy/Boss2/Boss2")]
        public void Boss_HasAnAttackWithAllItsPictures(string path)
        {
            BossAttackAnimation attack = Resources.Load<GameObject>(path).GetComponent<BossAttackAnimation>();

            Assert.IsNotNull(attack);
            Assert.Greater(attack.BodyFrames.Length + attack.EffectFrames.Length, 0);
            CollectionAssert.AllItemsAreNotNull(attack.BodyFrames);
            CollectionAssert.AllItemsAreNotNull(attack.EffectFrames);
        }
    }
}
