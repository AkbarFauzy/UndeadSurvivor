using UnityEngine;
using Agate.MVC.Base;

namespace Roguelike.Module.Arena
{
    public class ArenaModel : BaseModel, IArenaModel
    {
        public ArenaScriptableObject Arena { get; private set; }
        public ArenaLayout Layout { get; private set; }

        public void SetArena(ArenaScriptableObject arena)
        {
            Arena = arena;
            SetDataAsDirty();
        }

        public void Generate(int seed)
        {
            Layout = new ArenaLayout(Arena.Size, Arena.Props, Arena.SetPieces, seed);
            Layout.FillGround(Arena.PatchCoverage, ground => GetSprites(Arena, ground).Length);
            SetDataAsDirty();
        }

        public static Sprite[] GetSprites(ArenaScriptableObject arena, ArenaGround ground)
        {
            switch (ground)
            {
                case ArenaGround.Patch: return arena.Patch;
                case ArenaGround.Paving: return arena.Paving;
                case ArenaGround.Wall: return arena.Wall;
                case ArenaGround.WallTop: return arena.WallTop;
                default: return arena.Floor;
            }
        }
    }
}
