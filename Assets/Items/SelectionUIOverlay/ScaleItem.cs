using Gameplay;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Items.SelectionUIOverlay
{
    public class ScaleItem : MonoBehaviour, IDragHandler, IBeginDragHandler, IEndDragHandler
    {
        public Vector3 scaleAnchorPosition;
        
        
        public void OnDrag(PointerEventData eventData)
        {
            
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            scaleAnchorPosition = Player.Instance.inputReader.uiInputMap.mousePosition;
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            
        }
    }
}