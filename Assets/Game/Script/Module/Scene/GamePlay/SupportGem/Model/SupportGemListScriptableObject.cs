using System.Collections.Generic;
using UnityEngine;

namespace Roguelike.Module.SupportGem
{
    [CreateAssetMenu(fileName = "SupportGemList", menuName = "ScriptableObjects/SupportGemList")]
    public class SupportGemListScriptableObject : ScriptableObject
    {
        public List<SupportGemScriptableObject> Gems = new List<SupportGemScriptableObject>();
        [Range(0f, 100f)] public float GemCardChance;
        public HitEffectSettings HitEffects = new HitEffectSettings();
    }
}
