using System;
using UnityEngine;

namespace Roguelike.Module.Arena
{
    [Serializable]
    public class ArenaProp
    {
        [Tooltip("The letter that stands for this prop in the set pieces.")]
        public string Symbol;
        [Tooltip("Variants to pick from, or the frames of one animation when Frames Per Second is above 0.")]
        public Sprite[] Sprites;
        public float FramesPerSecond;
        [Tooltip("Blocks the player and normal enemies.")]
        public bool Solid;
        [Tooltip("How many to place on their own, outside the set pieces.")]
        public int Scattered;
        [Tooltip("Light on the ground around the prop. Alpha is its strength.")]
        public Color Glow;
        public float GlowRadius;
    }
}
