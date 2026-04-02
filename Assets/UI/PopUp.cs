using DG.Tweening;
using UnityEngine;

namespace UI
{
    public class PopUp : MonoBehaviour
    {
        public GameObject background;
        public GameObject panelRoot;
        
        public float duration = 0.3f;
        private Tween popUpAnimation = null;
        public bool isTweening => popUpAnimation != null;
        
        public void Open()
        {
            background.SetActive(true);
            panelRoot.SetActive(true);
            
            if (isTweening)
                popUpAnimation?.Kill();
            
            panelRoot.transform.localScale = new Vector3(0.8f, 0.8f, 0.8f);
            popUpAnimation = panelRoot.transform.DOScale(1f, duration);
            popUpAnimation.onComplete += () =>
            {
                popUpAnimation = null;
            };
        }

        public void Close()
        {
            if (isTweening)
                popUpAnimation?.Kill();
            
            popUpAnimation = panelRoot.transform.DOScale(0.8f, duration / 2);
            popUpAnimation.onComplete += () =>
            {
                panelRoot.SetActive(false);
                background.SetActive(false);
                popUpAnimation = null;
            };
        }
    }
}