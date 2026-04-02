using UnityEngine;

namespace Gameplay.Quest.QuestGoal
{
    public abstract class QuestPredicate : ScriptableObject
    {
        public QuestPredicate()
        {
            
        }
        
        public abstract bool Predicate();
    }
}