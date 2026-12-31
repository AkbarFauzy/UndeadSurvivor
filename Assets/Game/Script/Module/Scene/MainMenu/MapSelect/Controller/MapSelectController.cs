using Agate.MVC.Base;
using Roguelike.Boot;
using Roguelike.Message;
using Roguelike.Module.MapProgress;
using Roguelike.Utility;

namespace Roguelike.Module.MapSelect
{
    public class MapSelectController : ObjectController<MapSelectController, MapSelectModel, IMapSelectModel, MapSelectView>
    {
        private MapProgressController _mapProgress;
        private bool _isLeaving;

        public override void SetView(MapSelectView view)
        {
            // The view makes one card per map as soon as it gets the model.
            _model.SetMaps(_mapProgress.Model.Maps, _mapProgress.Model.UnlockedCount);
            view.SetCallbacks(OnChooseMap, OnClose);
            base.SetView(view);
        }

        public void OnShow(ShowMapSelectMessage message)
        {
            _model.SetIsOpen(true);
        }

        private void OnClose()
        {
            _model.SetIsOpen(false);
        }

        private void OnChooseMap(int index)
        {
            // The scene takes a moment to change; a second tap must not load it twice.
            if (_isLeaving || !_mapProgress.Select(index)) return;

            _isLeaving = true;
            SceneLoader.Instance.LoadScene(GameScene.GamePlay);
        }
    }
}
