using System;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using Game;
using Items;
using Items.Data;
using UI;
using UnityEngine;
using UnityEngine.Events;
using Zlipacket.CoreZlipacket.Tools;

namespace Gameplay
{
    public class MaskManager : Singleton<MaskManager>
    {
        public const string MASK_SECTION_NAME_ID = "Mask";
        public const string MASK_BASE_PANEL_NAME_ID = "Base";
        public const string MASK_PATTERN_PANEL_NAME_ID = "Pattern";
        public const string MASK_DECORATION_PANEL_NAME_ID = "Decoration";
        
        public UIManager uiManager;
        public UISection maskSection => uiManager.GetUISection(MASK_SECTION_NAME_ID);
        public Panel basePanel => maskSection.GetPanel(MASK_BASE_PANEL_NAME_ID);
        public Panel patternPanel => maskSection.GetPanel(MASK_PATTERN_PANEL_NAME_ID);
        public Panel decorationPanel => maskSection.GetPanel(MASK_DECORATION_PANEL_NAME_ID);

        public UnityEvent<int> onCoinChanged;
        public int coin
        {
            get { return MaskGameManager.Instance.coin; }
            set
            {
                MaskGameManager.Instance.coin = Math.Clamp(value, 0, 9999999);
                onCoinChanged?.Invoke(MaskGameManager.Instance.coin);
            }
        }

        private int Slot;
        public int maxSlot = 10;
        public UnityEvent<int, int> onSlotChanged;
        public int slot
        {
            get { return Slot; }
            set
            {
                Slot = Math.Clamp(value, 0, maxSlot);
                onSlotChanged?.Invoke(Slot, maxSlot);
            }
        }
        
        public UnityEvent<int[]> onStatChanged;
        public int joyData => GetStat(StatType.Joy);
        public int sorrowData => GetStat(StatType.Sorrow);
        public int wrathData => GetStat(StatType.Wrath);
        public int chaoticData => GetStat(StatType.Chaos);
        public int[] allStat => GetStats();
        
        public ItemScript baseMask => basePanel.panelRoot.transform.childCount > 0 ? basePanel.panelRoot.transform.GetChild(0).GetComponent<ItemScript>() : null;
        public bool hasBaseMask => baseMask != null;
        
        public int GetStat(StatType type)
        {
            int[] stats = GetStats();
            
            switch (type)
            {
                case StatType.Joy:
                    return stats[0];
                case StatType.Sorrow:
                    return stats[1];
                case StatType.Wrath:
                    return stats[2];
                case StatType.Chaos:
                    return stats[3];
            }
            
            Debug.LogError($"Stat type of {type} not implemented.");
            return 0;
        }

        public int[] GetStats()
        {
            int[] stats = new int[4];
            
            List<ItemScript> itemScripts = GetAllItemScripts();
            
            foreach (ItemScript item in itemScripts)
            {
                stats[0] += item.itemScriptable.itemData.joyStat;
                stats[1] += item.itemScriptable.itemData.sorrowStat;
                stats[2] += item.itemScriptable.itemData.wrathStat;
                stats[3] += item.itemScriptable.itemData.chaosStat;
            }

            return stats;
        }
        
        public List<ItemScript> GetAllItemScripts()
        {
            List<ItemScript> list = new List<ItemScript>();
            
            list.AddRange(GetAllItemScripts(MASK_BASE_PANEL_NAME_ID));
            list.AddRange(GetAllItemScripts(MASK_PATTERN_PANEL_NAME_ID));
            list.AddRange(GetAllItemScripts(MASK_DECORATION_PANEL_NAME_ID));
            
            return list;
        }

        public List<ItemScript> GetAllItemScripts(string panelID)
        {
            Panel panel = maskSection.GetPanel(panelID);

            return panel.panelRoot.transform.GetComponentsInChildren<ItemScript>().ToList();
        }

        public void AddBaseMask(SO_Item mask)
        {
            if (hasBaseMask)
            {
                DestroyBaseMask();
            }
            
            SpawnBaseMask(mask);
            slot += mask.itemData.slotCost;
            onStatChanged?.Invoke(allStat);
        }

        private void SpawnBaseMask(SO_Item mask)
        {
            GameObject newMask = Instantiate(mask.itemPrefab, basePanel.panelRoot.transform);
            newMask.name = mask.itemData.itemName;
        }

        private void DestroyBaseMask()
        {
            if (hasBaseMask)
                DestroyImmediate(baseMask.gameObject);
        }

        public void RemoveBaseMask()
        {
            if (!hasBaseMask)
                return;

            slot -= baseMask.itemScriptable.itemData.slotCost;
            DestroyBaseMask();
            onStatChanged?.Invoke(allStat);
        }
        
        public void AddPattern(SO_Item pattern)
        {
            if (!hasBaseMask)
                return;
            
            
            onStatChanged?.Invoke(allStat);
        }

        public void RemovePattern(ItemScript pattern)
        {
            slot -= pattern.itemScriptable.itemData.slotCost;
            DestroyImmediate(pattern.gameObject);
            onStatChanged?.Invoke(allStat);
            
        }
        
        public void AddDecoration(SO_Item decoration)
        {
            if (!hasBaseMask)
                return;
            
            SpawnDecoration(decoration);
            slot += decoration.itemData.slotCost;
            onStatChanged?.Invoke(allStat);
        }

        private void SpawnDecoration(SO_Item decoration)
        {
            GameObject newDecor = Instantiate(decoration.itemPrefab, decorationPanel.panelRoot.transform);
            newDecor.name = decoration.itemData.itemName;
        }
        
        public void RemoveDecoration(ItemScript decoration)
        {
            slot -= decoration.itemScriptable.itemData.slotCost;
            DestroyImmediate(decoration.gameObject);
            onStatChanged?.Invoke(allStat);
        }

        public void CompleteQuest()
        {
            GameObject newMaskLayer = new GameObject("Mask Layer");
            newMaskLayer.transform.SetParent(maskSection.sectionRoot.transform);
            
            baseMask.transform.SetParent(newMaskLayer.transform);
            foreach (GameObject item in ZlipUtilities.AllChilds(patternPanel.panelRoot))
            {
                if (!item.activeInHierarchy)
                    continue;
                item.transform.SetParent(newMaskLayer.transform);
            }
            foreach (GameObject item in ZlipUtilities.AllChilds(decorationPanel.panelRoot))
            {
                if (!item.activeInHierarchy)
                    continue;
                item.transform.SetParent(newMaskLayer.transform);
            }

            newMaskLayer.transform.DOMoveY(newMaskLayer.transform.position.y + 9f, 1f).SetEase(Ease.InOutQuad).onComplete += () =>
            {
                Destroy(newMaskLayer, 0.2f);
            };
            
            onStatChanged?.Invoke(allStat);
            slot = 0;
        }
    }
}