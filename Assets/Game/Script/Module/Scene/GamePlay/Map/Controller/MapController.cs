using Agate.MVC.Base;
using Roguelike.Module.MapProgress;

namespace Roguelike.Module.Map
{
    public class MapController : ObjectController<MapController, MapView>
    {
        private MapProgressController _mapProgress;

        public override void SetView(MapView view)
        {
            base.SetView(view);
            view.SetGroundColor(_mapProgress.Model.Selected.GroundColor);
        }
    }
}
