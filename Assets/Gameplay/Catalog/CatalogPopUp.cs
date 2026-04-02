using System;
using DG.Tweening;
using UnityEngine;

namespace Gameplay.Catalog
{
    public class CatalogPopUp : MonoBehaviour
    {
        public void Open()
        {
            gameObject.SetActive(true);
        }

        public void Close()
        {
            gameObject.SetActive(false);
        }
    }
}