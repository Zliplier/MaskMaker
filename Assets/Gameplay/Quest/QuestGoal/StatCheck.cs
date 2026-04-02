using System;
using Items.Data;
using UnityEngine;

namespace Gameplay.Quest.QuestGoal
{
    [CreateAssetMenu(fileName = "QuestGoal", menuName = "Quest/Predicate/Stat Check")]
    public class StatCheck : QuestPredicate
    {
        public StatType statType;
        public Comparator comparator;
        public int statRequire;
        
        public override bool Predicate()
        {
            int stat = MaskManager.Instance.GetStat(statType);

            switch (comparator)
            {
                case Comparator.LessThan:
                    if (stat <= statRequire)
                        return true;
                    break;
                case Comparator.GreaterThan:
                    if (stat >= statRequire)
                        return true;
                    break;
            }
            
            return false;
        }
    }

    public enum Comparator
    {
        LessThan = -1, 
        GreaterThan = 1,
    }
}