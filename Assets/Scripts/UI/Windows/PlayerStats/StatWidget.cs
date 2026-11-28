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
            nameText.text = LocalizationManager.I.Localize(data.Name);
            currentValue.text = statsModel.GetValue(data.Id).ToString(CultureInfo.InvariantCulture);

            var currentLevel = statsModel.GetCurrentLevel(data.Id);
            var hasNextLevel = statsModel.TryGetLevelDef(data.Id, currentLevel + 1, out var nextLevelDef);
            increaseValue.text = hasNextLevel ? $"+ {nextLevelDef.Value}" : string.Empty;
            increaseValue.gameObject.SetActive(hasNextLevel);

            var maxLevel = Mathf.Max(1, data.Levels.Length - 1);
            progress.SetProgress(currentLevel / (float) maxLevel);
            selector.SetActive(statsModel.InterfaceSelectedStat.Value == data.Id);
        }
    }
}
