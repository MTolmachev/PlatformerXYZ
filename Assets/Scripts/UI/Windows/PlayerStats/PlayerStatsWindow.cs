using Model;
using Model.Definitions;
using Model.Definitions.Localization;
using UI.Widgets;
using UnityEngine;
using UnityEngine.UI;
using Utils.Disposables;

namespace UI.Windows.PlayerStats
{
    public class PlayerStatsWindow : AnimatedWindow
    {
        [SerializeField] private Transform statsContainer;
        [SerializeField] private StatWidget prefab;
        [SerializeField] private Button upgradeButton;
        [SerializeField] private ItemWidget price;
        [SerializeField] private Text priceLabel;
        [SerializeField] private Text balance;

        private readonly CompositeDisposable trash = new CompositeDisposable();
        private DataGroup<StatDef, StatWidget> dataGroup;
        private GameSession session;

        protected override void Start()
        {
            base.Start();
            PauseGame();

            dataGroup = new DataGroup<StatDef, StatWidget>(prefab, statsContainer);
            session = FindObjectOfType<GameSession>();

            var stats = DefsFacade.I.Player.Stats;
            if (stats.Length > 0)
                session.StatsModel.InterfaceSelectedStat.Value = stats[0].Id;

            trash.Retain(session.StatsModel.Subscribe(OnStatsChanged));
            trash.Retain(upgradeButton.onClick.Subscribe(OnUpgrade));
            LocalizationManager.I.OnLocaleChanged += OnStatsChanged;

            OnStatsChanged();
        }

        private void OnUpgrade()
        {
            if (session.StatsModel.LevelUp(session.StatsModel.InterfaceSelectedStat.Value))
                session.SavePreparation();
        }

        private void OnStatsChanged()
        {
            dataGroup.SetData(DefsFacade.I.Player.Stats);

            var selected = session.StatsModel.InterfaceSelectedStat.Value;
            var nextLevel = session.StatsModel.GetCurrentLevel(selected) + 1;
            var hasNextLevel = session.StatsModel.TryGetLevelDef(selected, nextLevel, out var nextLevelDef);
            var canUpgrade = session.CanUpgrade;

            balance.text = string.Format(LocalizationManager.I.Localize("stats_gems"),
                session.Data.Inventory.Count("Gem"));
            price.ShowItem(hasNextLevel && canUpgrade);
            upgradeButton.gameObject.SetActive(hasNextLevel);
            upgradeButton.interactable = hasNextLevel && canUpgrade
                                         && session.Data.Inventory.IsEnough(nextLevelDef.Price);

            if (hasNextLevel && canUpgrade)
            {
                price.SetData(nextLevelDef.Price);
                priceLabel.text = LocalizationManager.I.Localize("shop_price");
            }
            else if (!hasNextLevel)
            {
                priceLabel.text = LocalizationManager.I.Localize("stats_max");
            }
            else
            {
                priceLabel.text = LocalizationManager.I.Localize("stats_checkpoint");
            }
        }

        private void OnDestroy()
        {
            LocalizationManager.I.OnLocaleChanged -= OnStatsChanged;
            trash.Dispose();
        }
    }
}
