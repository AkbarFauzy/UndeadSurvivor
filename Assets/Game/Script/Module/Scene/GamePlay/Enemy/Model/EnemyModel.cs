using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Agate.MVC.Base;
using Roguelike.Module.MapProgress;
using Roguelike.Module.EnemySpawner;

namespace Roguelike.Module.Enemy 
{
    public class EnemyModel : BaseModel, IEnemyModel
    {
        public Vector3 Position { get; private set; }
        public float BaseHealth { get; private set; }
        public float Health { get; private set; }
        public int Exp { get; private set; }
        public float Speed { get; private set; } = 3f;
        public float Damage  { get; private set; }
        public bool IsRespawn { get; private set; }
        public Transform PlayerPosition { get; private set; } = GameObject.FindGameObjectWithTag("Player").transform;

        private float _burnPerSecond;
        private float _burnTimeLeft;
        private float _chill;
        private float _chillTimeLeft;
        public bool IsBurning => _burnTimeLeft > 0f;
        public bool IsChilled => _chillTimeLeft > 0f;
        public float MoveSpeed => IsChilled ? Speed * (1f - _chill / 100f) : Speed;

        // Only the strongest burn counts, and only the strongest chill.
        public void Burn(float damagePerSecond, float duration)
        {
            if (IsBurning && damagePerSecond < _burnPerSecond) return;

            _burnPerSecond = damagePerSecond;
            _burnTimeLeft = duration;
            SetDataAsDirty();
        }

        public void Chill(float percent, float duration)
        {
            if (IsChilled && percent < _chill) return;

            _chill = Mathf.Min(percent, 100f);
            _chillTimeLeft = duration;
            SetDataAsDirty();
        }

        public void PassEffectTime(float time)
        {
            if (IsBurning)
            {
                Health -= _burnPerSecond * Mathf.Min(time, _burnTimeLeft);
                _burnTimeLeft -= time;
                SetDataAsDirty();
            }
            if (IsChilled)
            {
                _chillTimeLeft -= time;
                SetDataAsDirty();
            }
        }

        public void Init(EnemySpawnerScriptableObject stat, MapScriptableObject map, MapEffects effects) {
            // Bosses are the enemies that do not come back.
            float bossHealth = stat.IsRespawn ? 1f : effects.BossHealth;
            SetHealth(stat.Health * map.EnemyHealth * effects.EnemyHealth * bossHealth);
            SetDamage(stat.Damage * map.EnemyDamage * effects.EnemyDamage);
            SetSpeed(Speed * map.EnemySpeed * effects.EnemySpeed);
            SetIsRespawn(stat.IsRespawn);
            SetExp(stat.Exp);
        }

        public void TakeDamage(float damage)
        {
            Health -= damage;
            SetDataAsDirty();
        }

        public void SetDamage(float damage)
        {
            Damage = damage;
            SetDataAsDirty();
        }


        public void AddDamage(float value)
        {
            Damage += value;
            SetDataAsDirty();
        }

        public void AddSpeed(int value)
        {
            Speed += value;
            SetDataAsDirty();
        }

        public void SetSpeed(float speed)
        {
            Speed = speed;
            SetDataAsDirty();
        }

        public void SetHealth(float health)
        {
            Health = health;
            BaseHealth = health;
            SetDataAsDirty();
        }

        public void ResetHealth() {
            Health = BaseHealth;
            _burnTimeLeft = 0f;
            _chillTimeLeft = 0f;
            SetDataAsDirty();
        }

        public void SetExp(int value) {
            Exp = value;
            SetDataAsDirty();
        }

        public void SetIsRespawn(bool isRespawn)
        {
            IsRespawn = isRespawn;
            SetDataAsDirty();
        }

    }

}


