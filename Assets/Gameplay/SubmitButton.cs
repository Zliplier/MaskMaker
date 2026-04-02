using Customer;
using Customer.Data;
using DG.Tweening;
using Gameplay.Quest;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Gameplay
{
    public class SubmitButton : MonoBehaviour
    {
        public QuestManager questManager => QuestManager.Instance;
        public Image characterImage;

        private Tween displayAnimation = null;
        public bool isTweening => displayAnimation != null;

        
        public SO_Customer protag;
        
        public UnityEvent onComplete;
        
        public void Submit()
        {
            if (isTweening)
                return;
            
            if (questManager.TryCompleteQuest())
            {
                questManager.CompleteQuest();
                OnComplete();
            }
            else
            {
                PlayAnnoyAnimation();
            }
        }

        public void OnComplete()
        {
            onComplete?.Invoke();
            PlayCompleteAnimation();
            MaskManager.Instance.CompleteQuest();
            CustomerManager.Instance.OnComplete();
        }

        public Tween PlayCompleteAnimation()
        {
            characterImage.sprite = protag.customerData.goodSprite;
            displayAnimation = transform.DOJump(transform.position, 0.5f, 1, 0.5f);
            displayAnimation.onComplete += () =>
            {
                characterImage.sprite = protag.customerData.idleSprite;
                displayAnimation = null;
            };
            return displayAnimation;
        }
        
        public Tween PlayAnnoyAnimation()
        {
            characterImage.sprite = protag.customerData.badSprite;
            displayAnimation = transform.DOJump(transform.position, 0.5f, 1, 0.5f);
            displayAnimation.onComplete += () =>
            {
                characterImage.sprite = protag.customerData.idleSprite;
                displayAnimation = null;
            };
            return displayAnimation;
        }
    }
}