using System;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Gameplay.Quest
{
    public class QuestDisplay : MonoBehaviour
    {
        SO_Quest quest;
        public TextMeshProUGUI descriptionText;
        public TextMeshProUGUI rewardText;
        public Image checkBox;
        public Sprite cross;
        public Sprite check;
        
        private Tween displayAnimation = null;
        public bool isTweening => displayAnimation != null;
        
        public void Initialize(SO_Quest quest)
        {
            this.quest = quest;
            descriptionText.SetText(quest.description);
            rewardText.SetText(quest.rewards.ToString());
            UpdateDisplay();
            PlaySlideInAnimation();
        }

        public void UpdateDisplay()
        {
            if (quest.CheckComplete())
            {
                checkBox.sprite = check;
            }
            else
            {
                checkBox.sprite = cross;
            }
        }

        public void RemoveDisplay()
        {
            PlaySlideOutAnimation().onComplete += () =>
            {
                Destroy(gameObject, 0.2f);
            };
        }

        public Tween PlaySlideInAnimation()
        {
            if (isTweening)
                displayAnimation?.Kill();
            
            displayAnimation = transform.DOMoveX(transform.position.x + 5f, 0.5f).SetEase(Ease.OutQuad);
            return displayAnimation;
        }

        public Tween PlaySlideOutAnimation()
        {
            if (isTweening)
                displayAnimation?.Kill();
            
            displayAnimation = transform.DOMoveX(transform.position.x + 2f, 0.3f).SetEase(Ease.OutQuad);
            return displayAnimation;
        }
    }
}