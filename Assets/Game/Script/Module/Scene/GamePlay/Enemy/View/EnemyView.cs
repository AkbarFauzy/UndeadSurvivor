using UnityEngine;
using UnityEngine.Events;
using Agate.MVC.Base;
using Roguelike.Module.Bullet;

namespace Roguelike.Module.Enemy 
{
    public class EnemyView : ObjectView<IEnemyModel>
    {
        public Rigidbody2D rbody;
        // Centre of the solid prop this enemy is pressed against.
        public Vector2? TouchedSolid { get; private set; }


        [SerializeField] private Color _burnColor = new Color(1f, 0.6f, 0.35f);
        [SerializeField] private Color _chillColor = new Color(0.5f, 0.8f, 1f);
        private SpriteRenderer _sprite;
        private Color _normalColor;

        public UnityAction<float> OnTakeDamage;
        // Damage per second and seconds.
        public UnityAction<float, float> OnBurn;
        // Percent slower and seconds.
        public UnityAction<float, float> OnChill;
        private UnityAction<Transform> _onMovePosition;
        private UnityAction _onDamagingPlayer;
        private UnityAction _onTick;

        public void SetCallbacks(UnityAction<float> onTakeDamage, UnityAction<Transform> onMovePosition, UnityAction onDamagingPlayer, UnityAction onTick)
        {
            OnTakeDamage = onTakeDamage;
            _onMovePosition = onMovePosition;
            _onDamagingPlayer = onDamagingPlayer;
            _onTick = onTick;
        }

        public void SetEffectCallbacks(UnityAction<float, float> onBurn, UnityAction<float, float> onChill)
        {
            OnBurn = onBurn;
            OnChill = onChill;
        }

        protected override void InitRenderModel(IEnemyModel model)
        {
            _sprite = GetComponent<SpriteRenderer>();
            _normalColor = _sprite.color;
        }

        protected override void UpdateRenderModel(IEnemyModel model)
        {
            _sprite.color = model.IsChilled ? _chillColor : model.IsBurning ? _burnColor : _normalColor;
        }


        private void Update()
        {
            _onTick?.Invoke();
        }

        // One step per physics step, so that enemies are as fast on a slow phone as on a fast computer.
        private void FixedUpdate()
        {
            _onMovePosition?.Invoke(_model.PlayerPosition);
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (collision.gameObject.CompareTag("Player"))
            {
                _onDamagingPlayer?.Invoke();
            }
            if (IsSolid(collision)) TouchedSolid = collision.collider.bounds.center;
        }

        private void OnCollisionExit2D(Collision2D collision)
        {
            if (IsSolid(collision)) TouchedSolid = null;
        }

        private void OnDisable()
        {
            TouchedSolid = null;
        }

        private static bool IsSolid(Collision2D collision)
        {
            return collision.gameObject.layer == LayerMask.NameToLayer("Scenery");
        }

        private void OnCollisionStay2D(Collision2D collision)
        {
            // The player's invulnerability time decides how often this hurts.
            if (collision.gameObject.CompareTag("Player"))
            {
                _onDamagingPlayer?.Invoke();
            }
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.CompareTag("Player")) {
                _onDamagingPlayer?.Invoke();
            }
        }

    }
}

