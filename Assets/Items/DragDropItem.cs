using System;
using System.Collections;
using Gameplay;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace Items
{
    public class DragDropItem : MonoBehaviour, IDragHandler, IBeginDragHandler, IEndDragHandler
    {
        public RectTransform draggedObject;
        //private Vector2 offset = Vector2.zero;
        public Vector3 mousePosition => Player.Instance.inputReader.uiInputMap.mousePosition;

        public void OnDrag(PointerEventData eventData)
        {
            /*draggedObject.transform.position = Vector3.Lerp(draggedObject.transform.position, Camera.main.ScreenToWorldPoint(mousePosition), 0.2f);
            Debug.Log("Mouse Pos: " + mousePosition);
            Debug.Log("Drag target Pos: " + draggedObject.transform.position);*/

            Vector3 mouseScreenPosition = mousePosition;
            mouseScreenPosition.z = 10f;
            draggedObject.transform.position = Vector3.Lerp(draggedObject.transform.position, Camera.main.ScreenToWorldPoint(mouseScreenPosition), 0.2f);
            //Debug.Log(Camera.main.ScreenToWorldPoint(mousePosition));
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            
        }
    }
}