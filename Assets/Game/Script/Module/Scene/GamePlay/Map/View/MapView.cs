using Agate.MVC.Base;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace Roguelike.Module.Map
{
    public class MapView : BaseView
    {
        public void SetGroundColor(Color color)
        {
            foreach (var tilemap in GetComponentsInChildren<Tilemap>())
            {
                tilemap.color = color;
            }
        }
    }
}
