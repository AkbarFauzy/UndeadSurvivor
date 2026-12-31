using Agate.MVC.Base;
using UnityEngine;

namespace Roguelike.Module.TouchStick
{
    public interface ITouchStickModel : IBaseModel
    {
        bool IsHeld { get; }
        Vector2 Center { get; }
        Vector2 Knob { get; }
        Vector2 Direction { get; }
        bool IsTouchPlayed { get; }
    }
}
