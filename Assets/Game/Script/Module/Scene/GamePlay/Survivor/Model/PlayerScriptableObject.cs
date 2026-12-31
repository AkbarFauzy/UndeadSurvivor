using UnityEngine;

namespace Roguelike.Module.Player
{
    [CreateAssetMenu(fileName = "Player", menuName = "ScriptableObjects/Player")]
    public class PlayerScriptableObject : ScriptableObject
    {
        public float MaxHealth;
        [Tooltip("Seconds without damage after a hit.")]
        public float InvulnerabilityDuration;
        [Tooltip("Seconds between two blinks while invulnerable.")]
        public float FlashInterval;
    }
}
