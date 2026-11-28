using Model;
using Model.Definitions;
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

        private readonly CompositeDisposable trash = new CompositeDisposable();
        private DataGroup<StatDef, StatWidget> dataGroup;
        private GameSession session;

        protected override void Start()
        {
            base.Start();

            dataGroup = new DataGroup<StatDef, StatWidget>(prefab, statsContainer);
            session = FindObjectOfType<GameSession>();

            var stats = DefsFacade.I.Player.Stats;
            if (stats.Length > 0)
                session.StatsModel.InterfaceSelectedStat.Value = stats[0].Id;

            trash.Retain(session.StatsModel.Subscribe(OnStatsChanged));
            trash.Retain(upgradeButton.onClick.Subscribe(OnUpgrade));

            OnStatsChanged();
        }

        private void OnUpgrade()
        {
            session.StatsModel.LevelUp(session.StatsModel.InterfaceSelectedStat.Value);
        }

        private void OnStatsChanged()
        {
            dataGroup.SetData(DefsFacade.I.Player.Stats);

            var selected = session.StatsModel.InterfaceSelectedStat.Value;
            var nextLevel = session.StatsModel.GetCurrentLevel(selected) + 1;
            var hasNextLevel = session.StatsModel.TryGetLevelDef(selected, nextLevel, out var nextLevelDef);

            price.gameObject.SetActive(hasNextLevel);
            upgradeButton.gameObject.SetActive(hasNextLevel);

            if (hasNextLevel)
                price.SetData(nextLevelDef.Price);
        }

        private void OnDestroy()
        {
            trash.Dispose();
        }
    }
}
