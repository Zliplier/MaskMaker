using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using Zlipacket.CoreZlipacket.Tools;

namespace Gameplay.Catalog
{
    public class CatalogManager : Singleton<CatalogManager>
    {
        public SerializableDictionary<CatalogType, CatalogPopUp> catalogPopUpList;
        public GameObject catalogRoot;
        
        public GameObject startPosition;
        public GameObject endPosition;
        public float duration;

        private Tween catalogAnimation = null;
        public bool isTweening => catalogAnimation != null;

        public void OpenCatalog(CatalogType catalogType)
        {
            CloseAllCatalog();
            catalogPopUpList[catalogType].Open();
            PlayCatalogAnimation(true);
        }

        public void OpenBaseMaskCatalog() => OpenCatalog(CatalogType.BaseMask);
        public void OpenPatternCatalog() => OpenCatalog(CatalogType.Pattern);
        public void OpenFlowerCatalog() => OpenCatalog(CatalogType.Flower);
        public void OpenJewelryCatalog() => OpenCatalog(CatalogType.Jewelry);
        public void OpenPendantCatalog() => OpenCatalog(CatalogType.Pendant);

        public void CloseCatalog()
        {
            PlayCatalogAnimation(false);
        }
        
        public void CloseAllCatalog()
        {
            foreach (var catalogPopUp in catalogPopUpList.Values)
            {
                if (catalogPopUp == null)
                    continue;
                catalogPopUp.Close();
            }
        }

        public Tween PlayCatalogAnimation(bool isOpen)
        {
            if (isTweening)
                catalogAnimation?.Kill();
            
            if (isOpen)
            {
                catalogAnimation = catalogRoot.transform.DOMove(endPosition.transform.position, duration);
                //catalogAnimation.SetEase(Ease.InQuad);
            }
            else
            {
                catalogAnimation = catalogRoot.transform.DOMove(startPosition.transform.position, duration);
                //catalogAnimation.SetEase(Ease.OutQuad);
            }

            catalogAnimation.onComplete += () =>
            {
                catalogAnimation = null;
            };
            
            return catalogAnimation;
        }
    }
    
    public enum CatalogType
    {
        BaseMask, 
        Pattern, 
        Flower, 
        Jewelry, 
        Pendant
    }
}