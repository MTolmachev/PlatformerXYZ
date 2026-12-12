using Components.GOBased;
using Model;
using Model.Definitions;
using UnityEngine;
using UnityEngine.Events;

namespace Components.LevelManagement
{
    [RequireComponent(typeof(SpawnComponent))]
    public class CheckPointComponent : MonoBehaviour
    {
        [SerializeField] private string id;
        [SerializeField, PerkId] private string rewardPerk;
        [SerializeField] private UnityEvent setChecked;
        [SerializeField] private UnityEvent setUnchecked;
        [SerializeField] private SpawnComponent heroSpawner;
        public string Id => id;
        public string RewardPerk => rewardPerk;
        
        private GameSession gameSession;
        

        private void Start()
        {
            gameSession = FindObjectOfType<GameSession>();
            if(gameSession.IsChecked(id))
                setChecked?.Invoke();
            else
                setUnchecked?.Invoke();
        }

        public void Check()
        {
            gameSession.SetChecked(this);
            setChecked?.Invoke();
        }

        public Transform SpawnHero()
        {
            return heroSpawner.SpawnAndGet().transform;
        }
        
    }
}