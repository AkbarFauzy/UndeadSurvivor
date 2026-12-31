using Agate.MVC.Base;
using Roguelike.Module.EnemySpawner;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Roguelike.Module.TouchStick
{
    // Aims at the mouse, or at the nearest enemy when there is no mouse to aim with.
    public class AimController : BaseController<AimController>
    {
        private TouchStickController _touchStick;
        private EnemySpawnerController _enemySpawner;
        private Vector2 _lastDirection = Vector2.right;

        public Vector2 GetDirection(Vector2 from)
        {
            Vector2 target;
            if (Mouse.current != null && !_touchStick.Model.IsTouchPlayed)
            {
                target = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
            }
            else if (!_enemySpawner.TryGetNearestEnemy(from, out target))
            {
                return _lastDirection;
            }

            Vector2 direction = (target - from).normalized;
            if (direction != Vector2.zero) _lastDirection = direction;
            return _lastDirection;
        }
    }
}
