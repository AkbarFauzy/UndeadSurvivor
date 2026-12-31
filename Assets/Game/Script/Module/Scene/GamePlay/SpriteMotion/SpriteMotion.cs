using UnityEngine;

namespace Roguelike.Module.CharacterSprite
{
    // Turns a side-view sprite towards its movement, tells the Animator whether it is moving,
    // and shows a flash while the Animator plays its "Hit" state.
    [RequireComponent(typeof(SpriteRenderer))]
    public class SpriteMotion : MonoBehaviour
    {
        private const float MinSpeed = 0.2f;
        // Physics moves some objects only on fixed steps, so a few still frames are not a stop.
        private const float StopDelay = 0.1f;

        private static readonly int MovingParameter = Animator.StringToHash("Moving");
        private static readonly int HitState = Animator.StringToHash("Hit");

        [SerializeField] private bool _artFacesLeft;
        [SerializeField] private Material _hitMaterial;

        private SpriteRenderer _sprite;
        private Animator _animator;
        private Material _normalMaterial;
        private Vector3 _lastPosition;
        private float _lastMoveTime;
        private bool _hasMovingParameter;

        private void Awake()
        {
            _sprite = GetComponent<SpriteRenderer>();
            _animator = GetComponent<Animator>();
            _normalMaterial = _sprite.sharedMaterial;
            if (_animator == null) return;

            foreach (AnimatorControllerParameter parameter in _animator.parameters)
            {
                if (parameter.nameHash == MovingParameter) _hasMovingParameter = true;
            }
        }

        private void OnEnable()
        {
            _lastPosition = transform.position;
            _lastMoveTime = float.NegativeInfinity;
            _sprite.sharedMaterial = _normalMaterial;
        }

        private void LateUpdate()
        {
            if (Time.deltaTime <= 0f) return;

            Vector3 move = transform.position - _lastPosition;
            _lastPosition = transform.position;

            float minDistance = MinSpeed * Time.deltaTime;
            if (Mathf.Abs(move.x) > minDistance) _sprite.flipX = (move.x < 0f) != _artFacesLeft;
            if (move.magnitude > minDistance) _lastMoveTime = Time.time;

            if (_animator == null) return;
            if (_hasMovingParameter) _animator.SetBool(MovingParameter, Time.time - _lastMoveTime < StopDelay);

            if (_hitMaterial == null) return;
            bool isHit = _animator.GetCurrentAnimatorStateInfo(0).shortNameHash == HitState;
            _sprite.sharedMaterial = isHit ? _hitMaterial : _normalMaterial;
        }
    }
}
