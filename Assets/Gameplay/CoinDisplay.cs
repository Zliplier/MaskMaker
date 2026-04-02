using TMPro;
using UnityEngine;

namespace Gameplay
{
    public class CoinDisplay : MonoBehaviour
    {
        private MaskManager maskManager => MaskManager.Instance;
        
        public TextMeshProUGUI coinText;
        
        private void Start()
        {
            maskManager.onCoinChanged.AddListener(UpdateCoin);
            UpdateCoin(maskManager.coin);
        }

        private void UpdateCoin(int coin)
        {
            coinText.SetText(coin.ToString());
        }
    }
}