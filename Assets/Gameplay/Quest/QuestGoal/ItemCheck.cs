using System;
using Items.Data;
using UnityEngine;

namespace Gameplay.Quest.QuestGoal
{
    [CreateAssetMenu(fileName = "QuestGoal", menuName = "Quest/Predicate/Item Check")]
    public class ItemCheck : QuestPredicate
    {
        public SO_Item requiredItem;
        
        public override bool Predicate()
        {
            
            return false;
        }
    }
}