using System;
using Items.Data;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Gameplay.Catalog
{
    public class ItemDisplay : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
    {
        public SO_Item item;
        public ItemData itemData => item.itemData;
        public int slotCost => itemData.slotCost;

        public TextMeshProUGUI nameText;
        public Image image;
        public TextMeshProUGUI joyText;
        public TextMeshProUGUI sorrowText;
        public TextMeshProUGUI wrathText;
        public TextMeshProUGUI chaosText;
        
        public TextMeshProUGUI slotText;
        
        public MaskManager maskManager => MaskManager.Instance;
        public int coin => maskManager.coin;

        public UnityEvent onHover, onClick;
        
        private void Start()
        {
            nameText.SetText(itemData.itemName);
            
            image.sprite = itemData.itemIcon;
            image.color = itemData.itemColor;
            
            joyText.SetText(StatTextFormat(itemData.joyStat));
            sorrowText.SetText(StatTextFormat(itemData.sorrowStat));
            wrathText.SetText(StatTextFormat(itemData.wrathStat));
            chaosText.SetText(StatTextFormat(itemData.chaosStat));
            
            slotText.SetText(itemData.slotCost.ToString());
        }

        public string StatTextFormat(int stat) => string.Concat(stat >= 0 ? "+" : "-", stat);

        public void OnPointerEnter(PointerEventData eventData)
        {
            onHover?.Invoke();
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            onClick?.Invoke();
            
            if (eventData.button == PointerEventData.InputButton.Left)
            {
                if (maskManager.slot + itemData.slotCost <= maskManager.maxSlot)
                {
                    switch (itemData.itemType)
                    {
                        case ItemType.BaseMask:
                            AddBaseMask();
                            break;
                        case ItemType.Pattern:
                            AddPattern();
                            break; 
                        case ItemType.Decoration:
                            AddDecoration();
                            break;
                    }
                }
                
                CatalogManager.Instance.CloseCatalog();
            }
        }

        public void AddBaseMask()
        {
            maskManager.AddBaseMask(item);
        }

        public void AddPattern()
        {
            if (!maskManager.hasBaseMask)
                return;
            maskManager.AddPattern(item);
        }

        public void AddDecoration()
        {
            if (!maskManager.hasBaseMask)
                return;
            maskManager.AddDecoration(item);
        }
    }
}