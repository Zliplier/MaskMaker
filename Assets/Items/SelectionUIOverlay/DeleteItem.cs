using Gameplay;
using Items.Data;
using UnityEngine;

namespace Items.SelectionUIOverlay
{
    public class DeleteItem : MonoBehaviour
    {
        public ItemScript itemScript;
        public ItemData ItemData => itemScript.itemScriptable.itemData;

        public void RemoveItem()
        {
            itemScript.UnSelect();
            
            switch (ItemData.itemType)
            {
                case ItemType.BaseMask:
                    MaskManager.Instance.RemoveBaseMask();
                    break;
                case ItemType.Pattern:
                    MaskManager.Instance.RemovePattern(itemScript);
                    break;
                case ItemType.Decoration:
                    MaskManager.Instance.RemoveDecoration(itemScript);
                    break;
            }
        }
    }
}