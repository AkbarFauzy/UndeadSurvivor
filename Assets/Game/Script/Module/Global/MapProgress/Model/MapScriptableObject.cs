using System;
using System.Collections.Generic;
using Roguelike.Module.Arena;
using Roguelike.Module.EnemySpawner;
using Roguelike.Module.Obstacle;
using UnityEngine;

namespace Roguelike.Module.MapProgress
{
    [Serializable]
    public class MapEnemy
    {
        public EnemySpawnerScriptableObject Enemy;
        [Tooltip("Seconds into the run when this enemy first appears.")]
        public float SpawnAt;
        [Tooltip("Defeating this enemy wins the map. Use it on one enemy that does not respawn.")]
        public bool IsFinalBoss;
    }

    [CreateAssetMenu(fileName = "Map", menuName = "ScriptableObjects/Map")]
    public class MapScriptableObject : ScriptableObject
    {
        public string Name;
        [TextArea] public string Description;
        [Tooltip("The colour of the map's card on the map screen.")]
        public Color GroundColor = Color.white;
        [Tooltip("Ground, walls and props. Leave empty to use the default arena.")]
        public ArenaScriptableObject Arena;
        [Tooltip("Multiplies the health of every enemy on this map.")]
        public float EnemyHealth = 1f;
        [Tooltip("Multiplies the damage of every enemy on this map.")]
        public float EnemyDamage = 1f;
        [Tooltip("Multiplies the speed of every enemy on this map.")]
        public float EnemySpeed = 1f;
        public List<MapEnemy> Enemies = new List<MapEnemy>();
        public List<ObstacleScriptableObject> Obstacles = new List<ObstacleScriptableObject>();
    }
}
