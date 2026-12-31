using UnityEngine;

namespace Roguelike.Module.CharacterSprite
{
    // Plays an attack while the player is close. For show only: touching the boss is what hurts.
    [RequireComponent(typeof(SpriteRenderer))]
    public class BossAttackAnimation : MonoBehaviour
    {
        [Tooltip("Replaces the boss's own picture during the attack. Empty: the boss keeps its usual animation.")]
        [SerializeField] private Sprite[] _bodyFrames = new Sprite[0];
        [Tooltip("Drawn on top of the boss during the attack.")]
        [SerializeField] private Sprite[] _effectFrames = new Sprite[0];
        [Tooltip("Where the effect goes, for a boss that is not flipped.")]
        [SerializeField] private Vector2 _effectOffset;
        [SerializeField] private float _frameRate = 10f;
        [SerializeField] private float _range = 3.5f;
        [SerializeField] private float _cooldown = 2.5f;

        public Sprite[] BodyFrames => _bodyFrames;
        public Sprite[] EffectFrames => _effectFrames;

        private SpriteRenderer _sprite;
        private SpriteRenderer _effect;
        private Transform _player;
        private bool _isAttacking;
        private float _attackTime;
        private float _nextAttackTime;

        private void Awake()
        {
            _sprite = GetComponent<SpriteRenderer>();
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null) _player = player.transform;

            GameObject effect = new GameObject("Attack effect");
            effect.transform.SetParent(transform, false);
            _effect = effect.AddComponent<SpriteRenderer>();
            _effect.sortingLayerID = _sprite.sortingLayerID;
            _effect.sortingOrder = _sprite.sortingOrder + 1;
            _effect.enabled = false;
        }

        private void OnDisable()
        {
            _isAttacking = false;
            _effect.enabled = false;
        }

        // After the Animator, which sets the boss's usual picture every frame.
        private void LateUpdate()
        {
            if (Time.deltaTime <= 0f) return;

            if (!_isAttacking)
            {
                if (_player == null || Time.time < _nextAttackTime) return;
                if (Vector2.Distance(_player.position, transform.position) > _range) return;

                _isAttacking = true;
                _attackTime = 0f;
            }

            int frame = (int)(_attackTime * _frameRate);
            _attackTime += Time.deltaTime;
            if (frame >= Mathf.Max(_bodyFrames.Length, _effectFrames.Length))
            {
                _isAttacking = false;
                _effect.enabled = false;
                _nextAttackTime = Time.time + _cooldown;
                return;
            }

            if (frame < _bodyFrames.Length) _sprite.sprite = _bodyFrames[frame];
            _effect.enabled = frame < _effectFrames.Length;
            if (!_effect.enabled) return;

            _effect.sprite = _effectFrames[frame];
            _effect.flipX = _sprite.flipX;
            _effect.transform.localPosition = new Vector3(_sprite.flipX ? -_effectOffset.x : _effectOffset.x, _effectOffset.y);
        }
    }
}
