using System.Collections.Generic;
using UnityEngine;

namespace Roguelike.Module.MapProgress
{
    [CreateAssetMenu(fileName = "MapList", menuName = "ScriptableObjects/MapList")]
    public class MapListScriptableObject : ScriptableObject
    {
        [Tooltip("In unlock order. Winning a map unlocks the next one.")]
        public List<MapScriptableObject> Maps = new List<MapScriptableObject>();
        [Tooltip("The player can add any of these to any map.")]
        public List<MapModifier> Modifiers = new List<MapModifier>();
    }
}
