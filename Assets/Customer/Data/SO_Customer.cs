using UnityEngine;

namespace Customer.Data
{
    [CreateAssetMenu(fileName = "CustomerData", menuName = "Customer/CustomerData")]
    public class SO_Customer : ScriptableObject
    {
        public CustomerData customerData;
        public GameObject prefab;
    }
}