using System.Collections.Generic;
using UnityEngine;

namespace Roguelike.Module.Arena
{
    // The look and layout of one level. Enemies, bosses and rewards are not part of it.
    [CreateAssetMenu(fileName = "Arena", menuName = "ScriptableObjects/Arena")]
    public class ArenaScriptableObject : ScriptableObject
    {
        public string Title;
        [Tooltip("Walkable size in tiles. One tile is one unit.")]
        public Vector2Int Size = new Vector2Int(56, 56);

        [Header("Ground")]
        [Tooltip("List a sprite more than once to see it more often.")]
        public Sprite[] Floor;
        public Sprite[] Patch;
        [Range(0f, 1f)] public float PatchCoverage;
        public Sprite[] Paving;

        [Header("Walls")]
        public Sprite[] Wall;
        public Sprite[] WallTop;
        public Sprite ShadowNorth;
        public Sprite ShadowWest;
        public Sprite ShadowEast;

        [Header("Props")]
        public List<ArenaProp> Props;
        public List<ArenaSetPiece> SetPieces;

        [Header("Mood")]
        public Color GroundColor = Color.white;
        public Color WallColor = Color.white;
        public Color PropColor = Color.white;
        [Tooltip("Darkness at the edge of the screen. Alpha is its strength.")]
        public Color Vignette;
    }
}
