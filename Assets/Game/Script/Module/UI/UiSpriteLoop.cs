using UnityEngine;
using UnityEngine.UI;

namespace Roguelike.Module.UI
{
    // Plays a sprite animation on a UI image, for characters on menu screens.
    public class UiSpriteLoop : MonoBehaviour
    {
        [SerializeField] private Image _image;
        [SerializeField] private Sprite[] _frames;
        [SerializeField] private float _framesPerSecond = 6f;

        private void Update()
        {
            int frame = Mathf.FloorToInt(Time.unscaledTime * _framesPerSecond) % _frames.Length;
            _image.sprite = _frames[frame];
        }
    }
}
