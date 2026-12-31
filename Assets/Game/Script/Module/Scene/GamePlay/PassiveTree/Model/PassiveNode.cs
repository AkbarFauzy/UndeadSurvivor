using System;
using System.Collections.Generic;
using Roguelike.Module.Stats;
using UnityEngine;

namespace Roguelike.Module.PassiveTree
{
    public enum PassiveNodeType
    {
        Start,
        Small,
        Notable,
        Keystone,
    }

    [Serializable]
    public class PassiveNode
    {
        public string Id;
        public string Name;
        public PassiveNodeType Type;
        [Tooltip("Position on the tree screen, from its centre.")]
        public Vector2 Position;
        [Tooltip("Ids of connected nodes. Writing a link on one of the two nodes is enough.")]
        public List<string> Links = new List<string>();
        public List<StatModifier> Modifiers = new List<StatModifier>();
    }
}
