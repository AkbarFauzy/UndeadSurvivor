using Agate.MVC.Base;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;

namespace Roguelike.Module.TouchStick
{
    // Covers the screen behind every button and window, so it only gets touches that nothing else takes.
    public class TouchStickView : ObjectView<ITouchStickModel>, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        [SerializeField] private RectTransform _area;
        [SerializeField] private RectTransform _ring;
        [SerializeField] private RectTransform _knob;
        [SerializeField] private float _radius = 80f;
        [SerializeField] private float _deadZone = 14f;

        // Browsers send a mouse event of their own right after a touch.
        private const float MouseDelay = 0.5f;

        private UnityAction<Vector2> _onPress;
        private UnityAction<Vector2> _onDrag;
        private UnityAction _onRelease;
        private UnityAction _onMouseMove;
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
            if (_model.IsHeld || Time.timeScale == 0f || !IsTouch(eventData)) return;

            _finger = eventData.pointerId;
            _onPress?.Invoke(ToArea(eventData.position));
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (IsStickFinger(eventData)) _onDrag?.Invoke(ToArea(eventData.position));
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (!IsStickFinger(eventData)) return;

            _releasedAt = Time.unscaledTime;
            _onRelease?.Invoke();
        }

        private bool IsStickFinger(PointerEventData eventData)
        {
            return _model.IsHeld && eventData.pointerId == _finger;
        }

        private static bool IsTouch(PointerEventData eventData)
        {
            return eventData is ExtendedPointerEventData pointer && pointer.pointerType == UIPointerType.Touch;
        }

        private Vector2 ToArea(Vector2 screenPosition)
        {
            RectTransformUtility.ScreenPointToLocalPointInRectangle(_area, screenPosition, null, out Vector2 position);
            return position;
        }

        private void Update()
        {
            if (_model == null || !_model.IsTouchPlayed || _model.IsHeld) return;
            if (Mouse.current == null || Time.unscaledTime - _releasedAt < MouseDelay) return;
            if (Mouse.current.delta.ReadValue() != Vector2.zero) _onMouseMove?.Invoke();
        }
    }
}
