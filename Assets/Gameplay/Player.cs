using System;
using System.Linq;
using Items;
using Items.Data;
using UnityEngine;
using Zlipacket.CoreZlipacket.Player.Input;
using Zlipacket.CoreZlipacket.Tools;

namespace Gameplay
{
    public class Player : Singleton<Player>
    {
        public SO_InputReader inputReader;
        
        public MaskManager maskManager => MaskManager.Instance;

        public ItemScript selectedItem = null;
        public bool isItemSelected => selectedItem != null;
        public LayerMask selectableLayerMask;
        
        private void Start()
        {
            inputReader.playerInputMap.SetMapEnable(false);
            inputReader.uiInputMap.SetMapEnable(true);
            
            inputReader.uiInputMap.clickEvent += OnClick;
        }

        public void OnClick(bool isMouseDown)
        {
            if (isMouseDown)
                OnClickDown();
            else
                OnClickUp();
        }
        
        public void OnClickDown()
        {
            Vector3 mousePos = new Vector3(inputReader.uiInputMap.mousePosition.x, inputReader.uiInputMap.mousePosition.y, 10f);
            RaycastHit2D hit = Physics2D.Raycast(Camera.main.ScreenToWorldPoint(mousePos), Vector2.zero, 100f, selectableLayerMask);
            
            if (hit.collider != null)
            {
                if (!hit.collider.gameObject.TryGetComponent(out ItemScript itemScript))
                    return;
                
                //Debug.Log(hit.collider.gameObject.name);
                if (isItemSelected && selectedItem != itemScript)
                    selectedItem.UnSelect();
                
                selectedItem = itemScript;
                selectedItem.Select();
            }
            else
            {
                //Clear Selected Item
                if (isItemSelected)
                    selectedItem.UnSelect();
                selectedItem = null;
            }
        }

        public void OnClickUp()
        {
            /*if (isItemSelected)
            {
                selectedItem.UnSelect();
                selectedItem = null;
            }*/
        }
    }
}