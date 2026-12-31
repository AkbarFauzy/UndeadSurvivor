using Agate.MVC.Base;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.InputSystem.UI;

namespace Roguelike.Module.TouchStick
{
    // Covers the screen behind every button and window, so it only gets touches that nothing else takes.
    public class TouchStickView : ObjectView<ITouchStickModel>, IPointerDownHandler
    {
        [SerializeField] private RectTransform _area;
        [SerializeField] private RectTransform _ring;
        [SerializeField] private RectTransform _knob;
        [SerializeField] private float _radius = 80f;
        [SerializeField] private float _deadZone = 14f;

        // Browsers send a mouse event of their own right after a touch.
        public const float MouseDelay = 0.5f;

        private UnityAction<Vector2> _onPress;
        private UnityAction<Vector2> _onDrag;
        private UnityAction _onRelease;
        private UnityAction _onMouseMove;
        private Touchscreen _screen;
        private int _finger;
        private float _releasedAt;

        public float Radius => _radius;
        public float DeadZone => _deadZone;

        public void SetCallbacks(UnityAction<Vector2> onPress, UnityAction<Vector2> onDrag, UnityAction onRelease, UnityAction onMouseMove)
        {
            _onPress = onPress;
            _onDrag = onDrag;
            _onRelease = onRelease;
            _onMouseMove = onMouseMove;
            // The tap that started the map counts as a touch.
            _releasedAt = Time.unscaledTime;
        }

        protected override void InitRenderModel(ITouchStickModel model)
        {
            UpdateRenderModel(model);
        }

        protected override void UpdateRenderModel(ITouchStickModel model)
        {
            _ring.gameObject.SetActive(model.IsHeld);
            _knob.gameObject.SetActive(model.IsHeld);
            _ring.anchoredPosition = model.Center;
            _knob.anchoredPosition = model.Knob;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (_model.IsHeld || Time.timeScale == 0f) return;
            if (!(eventData is ExtendedPointerEventData pointer) || !(pointer.device is Touchscreen screen)) return;

            _screen = screen;
            _finger = pointer.touchId;
            _onPress?.Invoke(ToArea(eventData.position));
        }

        // Reads the finger itself: when a mouse moves, Unity's input module forgets every touch without a "pointer up".
        private void FollowFinger()
        {
            if (TryGetFinger(out Vector2 position))
            {
                _onDrag?.Invoke(ToArea(position));
                return;
            }

            _releasedAt = Time.unscaledTime;
            _onRelease?.Invoke();
        }

        private bool TryGetFinger(out Vector2 position)
        {
            position = Vector2.zero;
            // The touchscreen can be unplugged.
            if (!_screen.added) return false;

            foreach (TouchControl touch in _screen.touches)
            {
                if (touch.touchId.ReadValue() != _finger || !touch.isInProgress) continue;

                position = touch.position.ReadValue();
                return true;
            }
            return false;
        }

        private Vector2 ToArea(Vector2 screenPosition)
        {
            RectTransformUtility.ScreenPointToLocalPointInRectangle(_area, screenPosition, null, out Vector2 position);
            return position;
        }

        private void Update()
        {
            if (_model == null || !_model.IsTouchPlayed) return;
            if (_model.IsHeld)
            {
                FollowFinger();
                return;
            }

            if (Mouse.current == null || Time.unscaledTime - _releasedAt < MouseDelay) return;
            if (Mouse.current.delta.ReadValue() != Vector2.zero) _onMouseMove?.Invoke();
        }
    }
}
