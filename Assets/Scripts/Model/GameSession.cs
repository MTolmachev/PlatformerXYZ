using System.Collections.Generic;
using Components.LevelManagement;
using Model.Data;
using Model.Definitions;
using Model.Models;
using UnityEngine;
using UnityEngine.SceneManagement;
using Utils.Disposables;

namespace Model
{
    public class GameSession : MonoBehaviour
    {
        [SerializeField] private PlayerData playerData;
        [SerializeField] private string defaultCheckPoint;
        [SerializeField, PerkId] private string rewardPerk;
        [SerializeField] private bool restoreHealth;

        public string NewPerk { get; private set; }
        private Transform hero;
        private CheckPointComponent activeCheckpoint;
        public bool CanUpgrade => activeCheckpoint != null && IsNear(activeCheckpoint.transform, 1.6f);

        public bool IsNear(Transform target, float radius)
        {
            return hero != null && Vector2.Distance(hero.position, target.position) <= radius;
        }

        public PlayerData Data => playerData;

        private PlayerData _savedData;
        private readonly CompositeDisposable trash =  new CompositeDisposable();
        public QuickInventoryModel QuickInventory { get; private set; }
        public PerksModel PerksModel { get; private set; }
        public StatsModel StatsModel { get; private set; }
        public ShopModel ShopModel { get; private set; }
        private bool _isReloading;
        
        private readonly List<string>  checkPoints = new List<string>();

        private void Awake()
        {
            var existsSession = GetExistsSession();
            
            if (existsSession != null)
            {
                existsSession.StartSession(this);
                Destroy(gameObject);
                return;
            }
        
            InitModels();
            Data.Hp.Value = (int) StatsModel.GetValue(StatId.Hp);
            DontDestroyOnLoad(this);
            SceneManager.sceneLoaded += OnSceneLoaded;
            StartSession(this);
        }

        private void StartSession(GameSession level)
        {
            NewPerk = null;
            if (!_isReloading)
            {
                checkPoints.Clear();
                Data.CollectedGems.Clear();
                checkPoints.Add(level.defaultCheckPoint);
                GrantReward(level.rewardPerk);

                if (level.restoreHealth)
                    Data.Hp.Value = (int) StatsModel.GetValue(StatId.Hp);
                Save();
            }

            _isReloading = false;
            LoadHud();
            var lastId = checkPoints[checkPoints.Count - 1];
            foreach (var checkpoint in FindObjectsOfType<CheckPointComponent>())
            {
                if (checkpoint.Id != lastId) continue;
                activeCheckpoint = checkpoint;
                hero = checkpoint.SpawnHero();
                break;
            }
        }

        private void InitModels()
        {
            QuickInventory = new QuickInventoryModel(Data);
            trash.Retain(QuickInventory);

            PerksModel = new PerksModel(Data);
            trash.Retain(PerksModel);

            StatsModel = new StatsModel(Data, () => CanUpgrade);
            trash.Retain(StatsModel);

            ShopModel = new ShopModel(Data);
            trash.Retain(ShopModel);
        }

        

        private void LoadHud()
        {
            SceneManager.LoadScene("Hud",  LoadSceneMode.Additive);
        }

        private void OnDestroy()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            trash.Dispose();
        }

        public void ResetToLevelStart()
        {
            _isReloading = true;
            trash.Dispose();
            playerData = _savedData.Clone();
            InitModels();
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (mode == LoadSceneMode.Single && scene.name == "MainMenu")
                Destroy(gameObject);
        }

        public void SavePreparation()
        {
            if (CanUpgrade) Save();
        }

        public void Save()
        {
            _savedData = playerData.Clone();
        }

        private GameSession GetExistsSession()
        {
            var sessions = FindObjectsOfType<GameSession>();
            foreach (var session in sessions)
            {
                if (session != this)
                {
                    return session;
                }
            }
            return null;
        }

        public bool IsChecked(string id)
        {
            return checkPoints.Contains(id);
        }
        
        private void GrantReward(string perkId)
        {
            if (!string.IsNullOrEmpty(perkId) && PerksModel.Grant(perkId))
                NewPerk = perkId;
        }

        public void SetChecked(CheckPointComponent checkpoint)
        {
            var id = checkpoint.Id;
            if (IsChecked(id)) return;
            activeCheckpoint = checkpoint;
            GrantReward(checkpoint.RewardPerk);
            Save();
            checkPoints.Add(id);
        }
    }
}
