using UnityEngine;

namespace Roguelike.Module.CharacterSprite
{
    // The picture that DeathEffect leaves behind. It switches itself off when done and is reused.
    public class Corpse : MonoBehaviour
    {
        private const float FlashTime = 0.08f;
        // A long frame must not skip the animation.
        private const float MaxStep = 0.05f;

        private DeathEffect _effect;
        private SpriteRenderer _body;
        private SpriteRenderer[] _bursts;
        private Material _normalMaterial;
        private Vector3 _position;
        private Color _color;
        private float _time;

        public void Play(DeathEffect effect, SpriteRenderer source)
        {
            if (_body == null) CreateRenderers(effect);

            _effect = effect;
            _time = 0f;
            _position = source.transform.position;
            _color = source.color;
            // The source may be showing its own hit flash, so don't copy its material.
            transform.localScale = source.transform.localScale;

            Copy(source, _body, 0);
            _body.sprite = source.sprite;
            _body.flipX = source.flipX;
            for (int i = 0; i < _bursts.Length; i++)
            {
                Copy(source, _bursts[i], 1);
                Vector2 area = effect.BurstArea * 0.5f;
                _bursts[i].transform.localPosition = new Vector3(Random.Range(-area.x, area.x), Random.Range(-area.y, area.y));
            }

            gameObject.SetActive(true);
            Show();
        }

        private void CreateRenderers(DeathEffect effect)
        {
            _body = gameObject.AddComponent<SpriteRenderer>();
            _normalMaterial = _body.sharedMaterial;
            _bursts = new SpriteRenderer[effect.BurstCount];
            for (int i = 0; i < _bursts.Length; i++)
            {
                GameObject burst = new GameObject("Burst");
                burst.transform.SetParent(transform, false);
                _bursts[i] = burst.AddComponent<SpriteRenderer>();
            }
        }

        private static void Copy(SpriteRenderer from, SpriteRenderer to, int orderOffset)
        {
            to.sortingLayerID = from.sortingLayerID;
            to.sortingOrder = from.sortingOrder + orderOffset;
        }

        private void Update()
        {
            _time += Mathf.Min(_effect.PlaysWhileTimeIsStopped ? Time.unscaledDeltaTime : Time.deltaTime, MaxStep);
            Show();
        }

        private void Show()
        {
            bool isDone = ShowBody();
            for (int i = 0; i < _bursts.Length; i++) isDone &= ShowBurst(_bursts[i], _time - i * _effect.BurstInterval);
            if (isDone) gameObject.SetActive(false);
        }

        private bool ShowBody()
        {
            Sprite[] frames = _effect.BodyFrames;
            float fadeStart = frames.Length / _effect.BodyFrameRate + _effect.HoldTime;
            float fadeEnd = fadeStart + _effect.FadeTime;
            if (frames.Length > 0) _body.sprite = frames[Mathf.Min((int)(_time * _effect.BodyFrameRate), frames.Length - 1)];

            // Flash at the start and again with every burst.
            float sinceBurst = _bursts.Length > 0 ? _time % _effect.BurstInterval : _time;
            bool isFlashing = _effect.FlashMaterial != null && sinceBurst < FlashTime && _time < fadeStart;
            _body.sharedMaterial = isFlashing ? _effect.FlashMaterial : _normalMaterial;

            Color color = _color;
            if (_time >= fadeEnd) color.a = 0f;
            else if (_time > fadeStart) color.a *= (fadeEnd - _time) / _effect.FadeTime;
            _body.color = color;

            transform.position = _position + (Vector3)(Random.insideUnitCircle * _effect.Shake);
            return _time >= fadeEnd;
        }

        private bool ShowBurst(SpriteRenderer burst, float time)
        {
            int frame = Mathf.FloorToInt(time * _effect.BurstFrameRate);
            burst.enabled = frame >= 0 && frame < _effect.BurstFrames.Length;
            if (burst.enabled) burst.sprite = _effect.BurstFrames[frame];
            return frame >= _effect.BurstFrames.Length;
        }
    }
}
