using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Roguelike.Module.EnemySpawner {
    [CreateAssetMenu(fileName = "Enemy", menuName = "ScriptableObjects/Enemy")]
    public class EnemySpawnerScriptableObject : ScriptableObject
    {
        public GameObject EnemyPrefab;
        public float Damage;
        public int Exp;
        public float Health;
        [Tooltip("Most enemies of this type alive at once.")]
        public int PoolSize;
        public float SpawnAt;
        public bool IsRespawn;
        [Tooltip("Enemies alive when this type first appears. Only used when IsRespawn is on.")]
        public int StartCount;
        [Tooltip("Seconds to go from StartCount to PoolSize enemies alive.")]
        public float RampDuration;
        [Tooltip("Seconds between two spawns of this type.")]
        public float SpawnInterval;

        public int GetTargetAlive(float timeSinceFirstSpawn)
        {
            float progress = RampDuration > 0f ? timeSinceFirstSpawn / RampDuration : 1f;
            return Mathf.FloorToInt(Mathf.Lerp(StartCount, PoolSize, progress));
        }
    }
}

