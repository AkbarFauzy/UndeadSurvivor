using UnityEngine;
using Agate.MVC.Base;
using Roguelike.Module.MapProgress;

namespace Roguelike.Module.Arena
{
    // Builds the ground, walls and props of the chosen map. Set its view before the camera's, which reads the bounds.
    public class ArenaController : ObjectController<ArenaController, ArenaModel, IArenaModel, ArenaView>
    {
        private MapProgressController _mapProgress;

        public override void SetView(ArenaView view)
        {
            ArenaScriptableObject arena = _mapProgress.Model.Selected.Arena;
            _model.SetArena(arena != null ? arena : view.DefaultArena);
            _model.Generate(Random.Range(0, int.MaxValue));
            base.SetView(view);
        }
    }
}
