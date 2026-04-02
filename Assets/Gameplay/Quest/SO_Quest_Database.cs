using System.Collections.Generic;
using UnityEngine;

namespace Gameplay.Quest
{
    [CreateAssetMenu(fileName = "Quest", menuName = "Quest/Database")]
    public class SO_Quest_Database : ScriptableObject
    {
        public List<SO_Quest> database;

        public SO_Quest GetRamdomQuest() => database[Random.Range(0, database.Count)];
    }
}