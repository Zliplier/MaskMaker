using Gameplay.Quest.QuestGoal;
using UnityEngine;

namespace Gameplay.Quest
{
    [CreateAssetMenu(fileName = "Quest", menuName = "Quest/Quest")]
    public class SO_Quest : ScriptableObject
    {
        public QuestType questType;
        [TextArea(3, 10)]
        public string characterDialogue;
        [TextArea(3, 10)]
        public string description;
        
        public QuestPredicate[] predicates;

        public int rewards;

        public bool CheckComplete()
        {
            foreach (var predicate in predicates)
            {
                if (!predicate.Predicate())
                    return false;
            }
            return true;
        }
    }
    
    public enum QuestType
    {
        Main, 
        Optional
    }
}