using System.Collections.Generic;
using UnityEngine;

namespace Customer.Data
{
    [CreateAssetMenu(menuName = "Customer/Customer Database")]
    public class SO_Customer_Database : ScriptableObject
    {
        public List<SO_Customer> customerDatabase;
        
        public SO_Customer GetRandomCustomer() => customerDatabase[Random.Range(0, customerDatabase.Count)];
    }
}