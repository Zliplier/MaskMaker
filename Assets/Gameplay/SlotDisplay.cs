using System;
using TMPro;
using UnityEngine;

namespace Gameplay
{
    public class SlotDisplay : MonoBehaviour
    {
        private MaskManager maskManager => MaskManager.Instance;
        
        public TextMeshProUGUI slotText;
        
        private void Start()
        {
            maskManager.onSlotChanged.AddListener(UpdateSlot);
            UpdateSlot(maskManager.slot, maskManager.maxSlot);
        }

        private void UpdateSlot(int slot, int maxSlot)
        {
            slotText.SetText($"{slot} / {maxSlot}");
        }
    }
}