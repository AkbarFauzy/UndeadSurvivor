using NUnit.Framework;
using UnityEngine;
using Roguelike.Module.EnemySpawner;
using Roguelike.Module.TouchStick;

namespace Roguelike.Tests
{
    public class TouchStickTests
    {
        private const float Radius = 80f;
        private const float DeadZone = 14f;

        [Test]
        public void StickAppearsUnderTheFingerAndDoesNotMoveYet()
        {
            var stick = new TouchStickModel();
            stick.Press(new Vector2(100f, 50f));

            Assert.IsTrue(stick.IsHeld);
            Assert.IsTrue(stick.IsTouchPlayed);
            Assert.AreEqual(new Vector2(100f, 50f), stick.Center);
            Assert.AreEqual(Vector2.zero, stick.Direction);
        }

        [Test]
        public void SmallDragsAreIgnoredAndLongerOnesGiveFullSpeed()
        {
            var stick = new TouchStickModel();
            stick.Press(Vector2.zero);
            stick.Drag(new Vector2(10f, 0f), Radius, DeadZone);
            Assert.AreEqual(Vector2.zero, stick.Direction);

            stick.Drag(new Vector2(0f, 20f), Radius, DeadZone);
            Assert.AreEqual(Vector2.up, stick.Direction);
        }

        [Test]
        public void StickFollowsAFingerThatGoesPastItsEdge()
        {
            var stick = new TouchStickModel();
            stick.Press(Vector2.zero);
            stick.Drag(new Vector2(200f, 0f), Radius, DeadZone);
            Assert.AreEqual(new Vector2(120f, 0f), stick.Center);

            // So turning around takes a short drag.
            stick.Drag(new Vector2(100f, 0f), Radius, DeadZone);
            Assert.AreEqual(Vector2.left, stick.Direction);
        }

        [Test]
        public void ReleaseStopsThePlayer()
        {
            var stick = new TouchStickModel();
            stick.Press(Vector2.zero);
            stick.Drag(new Vector2(50f, 0f), Radius, DeadZone);
            stick.Release();

            Assert.IsFalse(stick.IsHeld);
            Assert.AreEqual(Vector2.zero, stick.Direction);
            stick.Drag(new Vector2(50f, 0f), Radius, DeadZone);
            Assert.AreEqual(Vector2.zero, stick.Direction);
        }

        [Test]
        public void NearestEnemyIsFound()
        {
            var enemies = new EnemySpawnerModel();
            Assert.IsFalse(enemies.TryGetNearestEnemy(Vector2.zero, out _));

            var near = new GameObject("Near");
            var far = new GameObject("Far");
            near.transform.position = new Vector3(-2f, 0f);
            far.transform.position = new Vector3(5f, 0f);
            enemies.AddEnemy(far);
            enemies.AddEnemy(near);

            Assert.IsTrue(enemies.TryGetNearestEnemy(Vector2.zero, out Vector2 position));
            Assert.AreEqual(new Vector2(-2f, 0f), position);

            Object.DestroyImmediate(near);
            Object.DestroyImmediate(far);
        }
    }
}
