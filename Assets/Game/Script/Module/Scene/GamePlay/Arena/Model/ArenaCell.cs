using UnityEngine;

namespace Roguelike.Module.Arena
{
    public enum ArenaGround
    {
        Floor,
        Patch,
        Paving,
        Wall,
        WallTop
    }

    public struct ArenaCell
    {
        public Vector2Int Position;
        public ArenaGround Ground;
        public int Variant;
    }

    public struct ArenaPlacedProp
    {
        public Vector2Int Position;
        public ArenaProp Prop;
        public int Variant;
    }
}
