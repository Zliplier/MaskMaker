using System.Collections;
using Customer.Data;
using DG.Tweening;
using Gameplay.Quest;
using TMPro;
using UnityEngine;
using Zlipacket.CoreZlipacket.Tools;

namespace Customer
{
    public class CustomerManager : Singleton<CustomerManager>
    {
        public bool spawnOnStart = true;
        
        public SO_Customer_Database customerDatabase;
        public QuestManager questManager => QuestManager.Instance;
        public GameObject dialogueBoxRoot;
        public TextMeshProUGUI dialogueBox;

        public Transform spawnPoint;
        
        private SO_Customer previousCustomer = null;
        public Customer currentCustomer;

        public void Start()
        {
            if (spawnOnStart)
                Invoke(nameof(SpawningCharacter), 1f);
        }
        
        public void SpawningCharacter()
        {
            if (questManager.currentQuest != null)
                return;
            
            SO_Customer newCustomer = customerDatabase.GetRandomCustomer();
            
            if (previousCustomer != null && customerDatabase.customerDatabase.Count > 1)
                while (previousCustomer == newCustomer)
                    newCustomer = customerDatabase.GetRandomCustomer();
            
            currentCustomer = Instantiate(newCustomer.prefab, spawnPoint.parent).GetComponent<Customer>();
            previousCustomer = newCustomer;
        }
        
        public IEnumerator Ordering()
        {
            SO_Quest quest = questManager.questDatabase.GetRamdomQuest();
            
            Talk(quest);
            
            yield return new WaitForSeconds(1f);
            
            questManager.InitializeQuest(quest);
        }

        public void Talk(SO_Quest quest)
        {
            dialogueBoxRoot.SetActive(true);
            
            dialogueBoxRoot.transform.localScale = new Vector3(0.8f, 0.8f, 0.8f);
            dialogueBoxRoot.transform.DOScale(1f, 0.3f);
            dialogueBox.SetText(quest.characterDialogue);
        }

        public void UnTalk()
        {
            dialogueBoxRoot.transform.DOScale(0.8f, 0.3f);
            dialogueBoxRoot.SetActive(false);
        }

        public void OnComplete()
        {
            currentCustomer.PlayExitAnimation();
            UnTalk();
            
            currentCustomer = null;
            
            Invoke(nameof(SpawningCharacter), 5f);
        }
    }
}