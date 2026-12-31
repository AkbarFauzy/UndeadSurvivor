using Agate.MVC.Base;
using UnityEngine;

namespace Roguelike.Module.TouchStick
{
    // A stick that appears where the finger lands and follows a finger that goes past its edge.
    public class TouchStickModel : BaseModel, ITouchStickModel
    {
        public bool IsHeld { get; private set; }
        public Vector2 Center { get; private set; }
        public Vector2 Knob { get; private set; }
        public Vector2 Direction { get; private set; }
        // The last input came from a finger, so there is no mouse to aim with.
        public bool IsTouchPlayed { get; private set; }

        public void SetTouchPlayed(bool isTouchPlayed)
        {
            IsTouchPlayed = isTouchPlayed;
            SetDataAsDirty();
        }

        public void Press(Vector2 position)
        {
            IsHeld = true;
            IsTouchPlayed = true;
            Center = position;
            Knob = position;
            Direction = Vector2.zero;
            SetDataAsDirty();
        }

        public void Drag(Vector2 position, float radius, float deadZone)
        {
            if (!IsHeld) return;

            Vector2 offset = position - Center;
            if (offset.magnitude > radius) Center = position - offset.normalized * radius;
            Knob = position;
            // Full speed in every direction, like the keys.
            Direction = offset.magnitude > deadZone ? offset.normalized : Vector2.zero;
            SetDataAsDirty();
        }

        public void Release()
        {
            IsHeld = false;
            Direction = Vector2.zero;
            SetDataAsDirty();
        }
    }
}
