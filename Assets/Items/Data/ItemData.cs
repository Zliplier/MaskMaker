using System;
using UnityEngine;

namespace Items.Data
{
    [Serializable]
    public class ItemData
    {
        public string itemName;
        public Sprite itemIcon;
        public Color itemColor;
        public ItemType itemType;
        [Space]
        public int joyStat;
        public int sorrowStat;
        public int wrathStat;
        public int chaosStat;
        [Space]
        public int slotCost;
        [Space]
        [TextArea(10, 20)]
        public string description;
    }

    public enum StatType
    {
        Joy,
        Sorrow,
        Wrath,
        Chaos,
    }

    public enum ItemType
    {
        BaseMask, 
        Pattern, 
        Decoration
    }
}