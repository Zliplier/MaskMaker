using UnityEngine;

namespace Items.Data
{
    [CreateAssetMenu(fileName = "Item", menuName = "Item/Scriptable")]
    public class SO_Item : ScriptableObject
    {
        public ItemData itemData;
        public GameObject itemPrefab;
    }
}