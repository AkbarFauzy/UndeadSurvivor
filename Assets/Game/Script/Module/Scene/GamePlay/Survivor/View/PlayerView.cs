using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using Agate.MVC.Base;
using UnityEngine.UI;
using Roguelike.Module.CharacterSprite;

namespace Roguelike.Module.Player {
    public class PlayerView : ObjectView<IPlayerModel>
    {
        public PlayerScriptableObject Stats;
        private UnityAction<GameObject> _onTriggerWithItem;
        private UnityAction _onTick;
        [SerializeField] private Image HealthBar;

        public void SetCallbacks(UnityAction<GameObject> onTriggerWithItem, UnityAction onTick)
        {
            _onTriggerWithItem = onTriggerWithItem;
            _onTick = onTick;
        }

        private void Update()
        {
            _onTick?.Invoke();
        }

        public void Flash(float duration, float interval)
        {
            StartCoroutine(FlashRoutine(duration, interval));
        }

        public void ShowDeath()
        {
            StopAllCoroutines();
            GetComponent<SpriteRenderer>().color = Color.white;
            if (TryGetComponent(out DeathEffect death)) death.Play();
            // The death picture replaces the knight, its shadow and its weapons.
            foreach (SpriteRenderer sprite in GetComponentsInChildren<SpriteRenderer>()) sprite.enabled = false;
        }

        private IEnumerator FlashRoutine(float duration, float interval)
        {
            SpriteRenderer sprite = GetComponent<SpriteRenderer>();
            float endTime = Time.time + duration;
            bool isFaded = false;
            while (Time.time < endTime)
            {
                isFaded = !isFaded;
                sprite.color = isFaded ? new Color(1f, 0.4f, 0.4f, 0.4f) : Color.white;
                yield return new WaitForSeconds(interval);
            }
            sprite.color = Color.white;
        }

        protected override void InitRenderModel(IPlayerModel model)
        {
            HealthBar.fillAmount = _model.CurrentHealth / _model.MaxHealth;
        }

        protected override void UpdateRenderModel(IPlayerModel model)
        {
            HealthBar.fillAmount = _model.CurrentHealth / _model.MaxHealth;
        }

    }

}

