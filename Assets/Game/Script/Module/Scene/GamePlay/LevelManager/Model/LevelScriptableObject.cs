using UnityEngine;

namespace Roguelike.Module.Exp
{
    [CreateAssetMenu(fileName = "Level", menuName = "ScriptableObjects/Level")]
    public class LevelScriptableObject : ScriptableObject
    {
        [Tooltip("XP needed for level 2. Later levels need 3x, 6x, 10x... this.")]
        public int BaseXP;
    }
}
