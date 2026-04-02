using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace UI
{
    public class ButtonScaleAnimation : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        private Tween buttonAnimation = null;
        public bool isTweening => buttonAnimation != null;

        [Header("Configs")]
        public float scaleSize = 1.2f;
        public float duration = 0.3f;

        private void OnDisable()
        {
            if (isTweening)
                buttonAnimation?.Kill();
            transform.localScale = Vector3.one;
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (isTweening)
                buttonAnimation?.Kill();
            
            buttonAnimation = transform.DOScale(scaleSize, duration);
            buttonAnimation.onComplete += () =>
            {
                buttonAnimation = null;
            };
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            if (isTweening)
                buttonAnimation?.Kill();
            
            buttonAnimation = transform.DOScale(1f, duration);
            buttonAnimation.onComplete += () =>
            {
                buttonAnimation = null;
            };
        }
    }
}