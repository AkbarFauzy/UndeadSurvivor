using Agate.MVC.Base;
using Roguelike.Message;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Roguelike.Module.TouchStick
{
    public class TouchStickController : ObjectController<TouchStickController, TouchStickModel, ITouchStickModel, TouchStickView>
    {
        public override void SetView(TouchStickView view)
        {
            base.SetView(view);
            view.SetCallbacks(OnPress, OnDrag, OnRelease, OnMouseMove);
            _model.SetTouchPlayed(IsTouchLast());
        }

        // A browser on a phone can report a mouse too, so go by what tapped the menu.
        private static bool IsTouchLast()
        {
            if (Touchscreen.current == null) return false;
            if (Mouse.current == null) return true;

            // Browsers send a mouse event of their own right after the tap.
            double touched = Touchscreen.current.lastUpdateTime;
            return touched > 0d && touched > Mouse.current.lastUpdateTime - TouchStickView.MouseDelay;
        }

        private void OnPress(Vector2 position)
        {
            _model.Press(position);
        }

        private void OnDrag(Vector2 position)
        {
            Vector2 last = _model.Direction;
            _model.Drag(position, _view.Radius, _view.DeadZone);
            if (_model.Direction != last) PublishDirection();
        }

        private void OnRelease()
        {
            if (!_model.IsHeld) return;

            _model.Release();
            PublishDirection();
        }

        private void OnMouseMove()
        {
            _model.SetTouchPlayed(false);
        }

        private void PublishDirection()
        {
            Publish<MovePlayerMessage>(new MovePlayerMessage(_model.Direction));
        }

        public void OnGameOver(GameOverMessage message)
        {
            OnRelease();
        }

        public void OnGameWon(GameWonMessage message)
        {
            OnRelease();
        }
    }
}
