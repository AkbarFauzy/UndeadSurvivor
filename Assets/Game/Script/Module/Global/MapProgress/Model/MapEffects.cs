using System.Collections.Generic;

namespace Roguelike.Module.MapProgress
{
    // What the chosen modifiers do together.
    public class MapEffects
    {
        public float ItemBonus { get; }
        public float EnemyHealth { get; } = 1f;
        public float BossHealth { get; } = 1f;
        public float EnemyDamage { get; } = 1f;
        public float EnemySpeed { get; } = 1f;
        public float EnemyCount { get; } = 1f;
        public IReadOnlyList<Stats.StatModifier> Player { get; }

        // 1.45 for a bonus of 45%.
        public float ItemMultiplier => 1f + ItemBonus / 100f;

        public MapEffects(IEnumerable<MapModifier> modifiers)
        {
            var player = new List<Stats.StatModifier>();
            foreach (MapModifier modifier in modifiers)
            {
                ItemBonus += modifier.ItemBonus;
                EnemyHealth *= modifier.EnemyHealth;
                BossHealth *= modifier.BossHealth;
                EnemyDamage *= modifier.EnemyDamage;
                EnemySpeed *= modifier.EnemySpeed;
                EnemyCount *= modifier.EnemyCount;
                player.AddRange(modifier.Player);
            }
            Player = player;
        }
    }
}
