using System;
using System.Collections.Generic;
using DG.Tweening;
using Items.Data;
using UnityEngine;
using UnityEngine.UI;

namespace Items
{
    public class ItemScript : MonoBehaviour
    {
        public SO_Item itemScriptable;

        public List<Image> colorLayers;
        public Vector2 screenLocation => Camera.main.WorldToScreenPoint(transform.position);
        
        public GameObject selectionUI;
        
        private Tween itemAnimation = null;
        public bool isTweening => itemAnimation != null;

        private void Start()
        {
            PlaySpawnAnimation();
        }

        public void Select()
        {
            //Debug.Log("Select");
            if (selectionUI == null)
                return;
            selectionUI.gameObject.SetActive(true);
        }

        public void UnSelect()
        {
            //Debug.Log("UnSelect");
            if (selectionUI == null)
                return;
            selectionUI.gameObject.SetActive(false);
        }
        
        public Tween PlaySpawnAnimation()
        {
            if (isTweening)
                itemAnimation?.Kill();

            transform.localScale = new Vector3(0.8f, 0.8f, 0.8f);
            itemAnimation = transform.DOScale(1f, 0.15f);
            itemAnimation.onComplete += () =>
            {
                itemAnimation = null;
            };
            
            return itemAnimation;
        }
    }
}