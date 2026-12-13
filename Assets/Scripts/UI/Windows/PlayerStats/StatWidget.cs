using System.Globalization;
using Model;
using Model.Definitions;
using Model.Definitions.Localization;
using UI.Widgets;
using UnityEngine;
using UnityEngine.UI;

namespace UI.Windows.PlayerStats
{
    public class StatWidget : MonoBehaviour, IItemRenderer<StatDef>
    {
        [SerializeField] private Image icon;
        [SerializeField] private Text nameText;
        [SerializeField] private Text currentValue;
        [SerializeField] private Text increaseValue;
        [SerializeField] private ProgressBarWidget progress;
        [SerializeField] private GameObject selector;

        private GameSession session;
        private StatDef data;

        private void Start()
        {
            session = FindObjectOfType<GameSession>();
            UpdateView();
        }

        public void SetData(StatDef stat, int index)
        {
            data = stat;
            if (session != null)
                UpdateView();
        }

        public void OnSelect()
        {
            session.StatsModel.InterfaceSelectedStat.Value = data.Id;
        }

        private void UpdateView()
        {
            var statsModel = session.StatsModel;

            icon.sprite = data.Icon;
            nameText.text = LocalizationManager.I.Localize(GetNameKey(data.Id));

            var culture = CultureInfo.GetCultureInfo(LocalizationManager.I.LocaleKey);
            var currentLevel = statsModel.GetCurrentLevel(data.Id);
            var current = statsModel.GetValue(data.Id, currentLevel).ToString(culture);
            currentValue.text = current;

            var hasNextLevel = statsModel.TryGetLevelDef(data.Id, currentLevel + 1, out var nextLevelDef);
            increaseValue.text = hasNextLevel
                ? string.Format(LocalizationManager.I.Localize("stats_next_value"), nextLevelDef.Value.ToString(culture))
                : LocalizationManager.I.Localize("stats_max");
            increaseValue.gameObject.SetActive(true);
            var maxLevel = Mathf.Max(1, data.Levels == null ? 0 : data.Levels.Length - 1);
            progress.SetProgress(currentLevel / (float) maxLevel);
            selector.SetActive(statsModel.InterfaceSelectedStat.Value == data.Id);
        }

        private static string GetNameKey(StatId id)
        {
            switch (id)
            {
                case StatId.Hp: return "stats_hp";
                case StatId.Speed: return "stats_speed";
                case StatId.RangeDamage: return "stats_damage";
                default: return string.Empty;
            }
        }
    }
}
