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
            _model.SetProgress(_mapProgress.Model);
            view.SetCallbacks(OnChooseMap, OnClose, OnToggleModifier, OnStart, OnCloseSetup);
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
            if (_mapProgress.Select(index)) _model.SetIsSetupOpen(true);
        }

        private void OnToggleModifier(int index)
        {
            if (_isLeaving) return;

            _mapProgress.ToggleModifier(index);
            _model.OnModifiersChanged();
        }

        private void OnCloseSetup()
        {
            if (!_isLeaving) _model.SetIsSetupOpen(false);
        }

        private void OnStart()
        {
            // The scene takes a moment to change; a second tap must not load it twice.
            if (_isLeaving) return;

            _isLeaving = true;
            SceneLoader.Instance.LoadScene(GameScene.GamePlay);
        }
    }
}
