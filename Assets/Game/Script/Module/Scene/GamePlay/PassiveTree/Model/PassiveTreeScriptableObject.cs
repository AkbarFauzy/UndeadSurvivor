using System.Collections.Generic;
using UnityEngine;

namespace Roguelike.Module.PassiveTree
{
    [CreateAssetMenu(fileName = "PassiveTree", menuName = "ScriptableObjects/PassiveTree")]
    public class PassiveTreeScriptableObject : ScriptableObject
    {
        public List<PassiveNode> Nodes = new List<PassiveNode>();
    }
}
