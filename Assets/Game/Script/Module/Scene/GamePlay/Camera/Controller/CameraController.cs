using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Agate.MVC.Base;

namespace Roguelike.Module.GameplayCamera 
{
    public class CameraController : ObjectController<CameraController, CameraModel, ICameraModel, CameraView>
    {
        private float _aspect;

        public override void SetView(CameraView view)
        {
            base.SetView(view);
            _model.SetWorldBounds(_view.Bounds.bounds);
            _model.SetTargetPosition(_view.Target.position);
            UpdateCameraBounds();
            _view.SetCallbacks(OnCameraMove);

        }

        // How far the camera's middle may go without showing what is outside the arena.
        private void UpdateCameraBounds()
        {
            _aspect = _model.Camera.aspect;
            float height = _model.Camera.orthographicSize;
            Vector3 size = _model.WorldBounds.size - 2f * new Vector3(height * _aspect, height);
            // A window wider than the arena keeps the camera in the middle.
            _model.SetCameraBounds(new Bounds(_model.WorldBounds.center, new Vector3(Mathf.Max(0f, size.x), Mathf.Max(0f, size.y))));
        }

        private void OnCameraMove() {
            // The window was resized or the phone was turned.
            if (_model.Camera.aspect != _aspect) UpdateCameraBounds();
            _model.UpdateTargetPosition(_view.Target.position);
        }

    }
}


