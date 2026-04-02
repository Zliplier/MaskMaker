using System;
using System.Collections.Generic;
using Game;
using UnityEngine;
using UnityEngine.UI;
using Zlipacket.CoreZlipacket.Tools;

namespace Gameplay.Quest
{
    public class QuestManager : Singleton<QuestManager>
    {
        public SO_Quest_Database questDatabase;
        public SO_Quest currentQuest;
        public QuestDisplay Displays;
        public QuestDisplay displayPrefab;
        public Transform displayRoot;
            
        private void Start()
        {
            MaskManager.Instance.onStatChanged.AddListener(UpdateQuest);
        }

        public void InitializeQuest(SO_Quest quests)
        {
            if (currentQuest != null)
            {
                Debug.LogWarning("Another Quest is already initialized.");
                return;
            }
            
            currentQuest = quests;
            
            AddDisplay(quests);
            /*foreach (SO_Quest quest in quests.optionalQuests)
                AddDisplay(quest);*/
        }

        public void AddDisplay(SO_Quest quest)
        {
            QuestDisplay newDisplay = Instantiate(displayPrefab, displayRoot);
            Displays = newDisplay;
            newDisplay.Initialize(quest);
        }

        public void UpdateQuest(int[] _)
        {
            if (currentQuest == null)
                return;
            Displays.UpdateDisplay();
        }
        
        /*public bool CheckMainComplete()
        {
            if (currentQuest.mainQuest.CheckComplete())
                return true;
            return false;
        }*/

        public bool TryCompleteQuest()
        {
            if (currentQuest == null)
                return false;

            if (currentQuest.CheckComplete())
            {
                //CompleteQuest();
                return true;
            }
            
            return false;
        }

        public void CompleteQuest()
        {
            int coins = currentQuest.rewards;
            
            MaskManager.Instance.coin += coins;
            currentQuest = null;
            
            ClearDisplays();
        }

        public void ClearDisplays()
        {
            Displays.RemoveDisplay();
        }
    }
}