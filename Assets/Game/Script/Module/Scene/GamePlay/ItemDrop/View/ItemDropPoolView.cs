using System.Collections;
using Agate.MVC.Base;
using TMPro;
using UnityEngine;

namespace Roguelike.Module.ItemDrop
{
    public class ItemDropPoolView : ObjectView<IItemDropPoolModel>
    {
        public ItemDropView DropPrefab;
        [SerializeField] private GameObject _notice;
        [SerializeField] private TextMeshProUGUI _noticeText;
        [SerializeField] private float _noticeSeconds = 2.5f;

        private int _shownNotice;

        protected override void InitRenderModel(IItemDropPoolModel model)
        {
        }

        protected override void UpdateRenderModel(IItemDropPoolModel model)
        {
            if (_shownNotice == model.NoticeCount) return;

            _shownNotice = model.NoticeCount;
            _noticeText.text = model.Notice;
            _noticeText.color = model.NoticeColor;
            StopAllCoroutines();
            StartCoroutine(ShowNotice());
        }

        private IEnumerator ShowNotice()
        {
            _notice.SetActive(true);
            yield return new WaitForSecondsRealtime(_noticeSeconds);
            _notice.SetActive(false);
        }
    }
}
