using System;
using System.Collections.Generic;
using Roguelike.Module.Stats;
using UnityEngine;

namespace Roguelike.Module.MapProgress
{
    // A twist the player can add to a map: it makes the run harder and the items better.
    [Serializable]
    public class MapModifier
    {
        public string Name;
        [TextArea] public string Description;
        [Tooltip("More items and a better chance of magic and rare ones, in percent.")]
        public float ItemBonus;

        [Header("Multipliers for enemies")]
        public float EnemyHealth = 1f;
        [Tooltip("Only for bosses, on top of Enemy Health.")]
        public float BossHealth = 1f;
        public float EnemyDamage = 1f;
        public float EnemySpeed = 1f;
        [Tooltip("How many ordinary enemies there are, and how fast they come.")]
        public float EnemyCount = 1f;

        [Header("Changes to the player")]
        public List<StatModifier> Player = new List<StatModifier>();
    }
}
