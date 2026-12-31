using System;
using UnityEngine;

namespace Roguelike.Module.Arena
{
    // A small hand-made layout, drawn in text. The first row is the top one.
    // Space: leave the ground as it is. Dot: paving. Letter: that prop, on paving.
    [Serializable]
    public class ArenaSetPiece
    {
        public string Name;
        [Tooltip("Placed once, centred on the player's start.")]
        public bool AtStart;
        public int Count;
        public string[] Rows;
    }
}
