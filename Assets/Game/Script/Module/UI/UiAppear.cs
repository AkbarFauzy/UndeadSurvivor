using UnityEngine;

namespace Roguelike.Module.UI
{
    // Fades and scales a panel or card in each time it is shown. Runs while the game is paused.
    public class UiAppear : MonoBehaviour
    {
        [SerializeField] private CanvasGroup _group;
        [SerializeField] private float _duration = 0.18f;
        [SerializeField] private float _delay;
        // Extra delay per position in the parent, so cards arrive one after another.
        [SerializeField] private float _siblingDelay;
        [SerializeField] private float _startScale = 0.92f;

        private float _startTime;

        private void OnEnable()
        {
            _startTime = Time.unscaledTime + _delay + _siblingDelay * transform.GetSiblingIndex();
            Apply(0f);
        }

        private void Update()
        {
            if (_group.alpha >= 1f) return;
            Apply(Mathf.Clamp01((Time.unscaledTime - _startTime) / _duration));
        }

        private void Apply(float progress)
        {
            float eased = 1f - (1f - progress) * (1f - progress);
            _group.alpha = eased;
            transform.localScale = Vector3.one * Mathf.Lerp(_startScale, 1f, eased);
        }
    }
}
