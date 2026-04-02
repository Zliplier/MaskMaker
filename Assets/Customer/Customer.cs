using System;
using Customer.Data;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Customer
{
    public class Customer : MonoBehaviour
    {
        public SO_Customer customer;
        public CustomerData customerData => customer.customerData;
        public Image characterImage;

        public CustomerManager customerManager => CustomerManager.Instance;

        private void Start()
        {
            PlayEntranceAnimation();
        }

        private Tween customerAnimation = null;
        public bool isTweening => customerAnimation != null;

        public Tween PlayBounceAnimation()
        {
            if (isTweening)
                customerAnimation?.Kill();
            
            customerAnimation = transform.DOJump(transform.position, 0.5f, 1, 0.5f);
            customerAnimation.onComplete += () =>
            {
                customerAnimation = null;
            };
            
            return customerAnimation;
        }

        public Tween PlayEntranceAnimation()
        {
            if (isTweening)
                customerAnimation?.Kill();
            
            customerAnimation = DOTween.Sequence()
                //Move to the right to enter scene.
                .Append(transform.DOMove(transform.position + Vector3.right * 6f, 2f))
                //Make a little jump!
                .Append(transform.DOJump(transform.position+ Vector3.right * 6f, 0.5f, 1, 0.5f))
                //Start the quest line
                .AppendCallback(() =>
                {
                    StartCoroutine(customerManager.Ordering());
                });

            return customerAnimation;
        }

        public Tween PlayExitAnimation()
        {
            if (isTweening)
                customerAnimation?.Kill();
            
            characterImage.sprite = customerData.goodSprite;
            customerAnimation = DOTween.Sequence()
                .Append(transform.DOJump(transform.position, 0.5f, 1, 0.5f))
                .AppendInterval(0.5f)
                .AppendCallback(() =>
                {
                    characterImage.sprite = customerData.idleSprite;
                })
                //Move to the left to exit scene.
                .Append(transform.DOMove(transform.position - Vector3.right * 6f, 2f))
                .AppendCallback(() =>
                {
                    Destroy(gameObject, 0.3f);
                });

            return customerAnimation;
        }
    }
}