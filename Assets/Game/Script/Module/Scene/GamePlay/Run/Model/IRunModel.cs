using Agate.MVC.Base;

namespace Roguelike.Module.Run
{
    public interface IRunModel : IBaseModel
    {
        public RunState State { get; }
        public string MapName { get; }
        public bool HasNextMap { get; }
        public int Kills { get; }
        public int ItemsFound { get; }
        public float ItemBonus { get; }
        public int Level { get; }
        public float Time { get; }
    }
}
