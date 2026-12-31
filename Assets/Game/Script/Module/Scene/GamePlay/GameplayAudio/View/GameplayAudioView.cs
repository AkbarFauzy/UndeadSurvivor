using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Agate.MVC.Base;

namespace Roguelike.Module.GameplayAudio {
    public class GameplayAudioView : ObjectView<IGameplayAudioModel>
    {
        [SerializeField]
        private AudioSource _bgmSfx;
        [SerializeField]
        private AudioSource _levelUpSfx;
        [SerializeField]
        private AudioSource _gameOverSfx;
        [SerializeField]
        private AudioSource _winSfx;

        public void PlayBGMSfx()
        {
            _bgmSfx.Play();
        }

        public void PlayLevelUpSfx() {
            _levelUpSfx.Play();
        }

        public void PlayGameOverSfx() {
            _gameOverSfx.Play();
        }

        public void PlayWinSfx() {
            _winSfx.Play();
        }

        protected override void InitRenderModel(IGameplayAudioModel model)
        {
          
        }

        protected override void UpdateRenderModel(IGameplayAudioModel model)
        {
            _bgmSfx.mute = model.IsBgmMuted;
            _levelUpSfx.mute = model.IsMuted;
            _gameOverSfx.mute = model.IsMuted;
            _winSfx.mute = model.IsMuted;
        }
    }
}


