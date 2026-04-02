using System;
using System.Globalization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Gameplay
{
    public class StatDisplay : MonoBehaviour
    {
        /*public const int MAX_STAT_VALUE = 100;*/
        
        MaskManager maskManager => MaskManager.Instance;
        
        public Slider joySlider;
        public TextMeshProUGUI joyText;
        public Slider sorrowSlider;
        public TextMeshProUGUI sorrowText;
        public Slider wrathSlider;
        public TextMeshProUGUI wrathText;
        public Slider chaosSlider;
        public TextMeshProUGUI chaosText;


        private void Start()
        {
            maskManager.onStatChanged.AddListener(UpdateAllValues);
            UpdateAllValues(maskManager.GetStats());
        }

        public void UpdateAllValues(int[] values)
        {
            UpdateValue(values[0], joySlider, joyText);
            UpdateValue(values[1], sorrowSlider, sorrowText);
            UpdateValue(values[2], wrathSlider, wrathText);
            UpdateValue(values[3], chaosSlider, chaosText);
        }
        
        public void UpdateValue(int value, Slider slider, TextMeshProUGUI text)
        {
            slider.value = value;
            text.text = value.ToString(CultureInfo.InvariantCulture);
        }
    }
}