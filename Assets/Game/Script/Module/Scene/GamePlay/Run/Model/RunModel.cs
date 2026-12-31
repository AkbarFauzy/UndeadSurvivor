using Agate.MVC.Base;

namespace Roguelike.Module.Run
{
    public class RunModel : BaseModel, IRunModel
    {
        public RunState State { get; private set; }
        public string MapName { get; private set; }
        public bool HasNextMap { get; private set; }
        public int Kills { get; private set; }
        public int ItemsFound { get; private set; }
        public float ItemBonus { get; private set; }
        public int Level { get; private set; }
        public float Time { get; private set; }

        public void SetMap(string name, bool hasNextMap, float itemBonus)
        {
            ItemBonus = itemBonus;
            MapName = name;
            HasNextMap = hasNextMap;
            SetDataAsDirty();
        }

        public void AddKill()
        {
            Kills++;
            SetDataAsDirty();
        }

        public void AddItem()
        {
            ItemsFound++;
            SetDataAsDirty();
        }

        public void SetResult(int level, float time)
        {
            Level = level;
            Time = time;
            SetDataAsDirty();
        }

        public void SetState(RunState state)
        {
            State = state;
            SetDataAsDirty();
        }
    }
}
