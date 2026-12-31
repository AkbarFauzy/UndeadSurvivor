using Agate.MVC.Base;

namespace Roguelike.Module.Arena
{
    public interface IArenaModel : IBaseModel
    {
        public ArenaScriptableObject Arena { get; }
        public ArenaLayout Layout { get; }
    }
}
