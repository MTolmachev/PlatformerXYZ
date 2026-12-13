using Components.Interaction;
using Model.Definitions.Localization;
using Model;
using Model.Definitions;
using UI.Localization;
using UI.Widgets;
using UnityEngine;
using UnityEngine.UI;
using Utils;

namespace UI.Hud
{
    public class HudController : MonoBehaviour
    {
        [SerializeField] private ProgressBarWidget healthBar;
        [SerializeField] private Image perkIcon;
        [SerializeField] private Image perkCooldown;

        private GameSession session;
        private Text hint;
        private ShowShopComponent trader;
        private float rewardUntil;
        private string shownPerk;
        private bool nearCheckpoint;
        private bool nearTrader;
        private int lastGems = -1;

        private void Start()
        {
            session = FindObjectOfType<GameSession>();
            trader = FindObjectOfType<ShowShopComponent>();
            CreateHint();
            LocalizationManager.I.OnLocaleChanged += RefreshHintLanguage;
            session.Data.Hp.OnChanged += OnHealthChanged;
            OnHealthChanged(session.Data.Hp.Value, 0);
        }

        private void CreateHint()
        {
            var panel = new GameObject("ProgressHint", typeof(RectTransform), typeof(Image));
            var rect = panel.GetComponent<RectTransform>();
            rect.SetParent(GameObject.FindWithTag("MainUICanvas").transform, false);
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0f);
            rect.anchoredPosition = new Vector2(0f, 29f);
            rect.sizeDelta = new Vector2(238f, 16f);
            var background = panel.GetComponent<Image>();
            background.color = new Color(0.07f, 0.06f, 0.13f, 0.88f);
            background.raycastTarget = false;
            hint = new GameObject("Message", typeof(Text)).GetComponent<Text>();
            hint.transform.SetParent(rect, false);
            hint.rectTransform.sizeDelta = rect.sizeDelta;
            hint.font = LocaleFont.Select();
            hint.fontSize = 9;
            hint.resizeTextForBestFit = true;
            hint.resizeTextMinSize = 6;
            hint.resizeTextMaxSize = 9;
            hint.alignment = TextAnchor.MiddleCenter;
            hint.color = new Color32(255, 228, 155, 255);
            hint.raycastTarget = false;
        }

        private void RefreshHintLanguage()
        {
            hint.font = LocaleFont.Select();
            lastGems = -1;
            if (!string.IsNullOrEmpty(shownPerk) && Time.time < rewardUntil)
                hint.text = LocalizationManager.I.Localize("got_" + shownPerk);
        }

        private void UpdateHint()
        {
            if (!string.IsNullOrEmpty(session.NewPerk) && session.NewPerk != shownPerk)
            {
                shownPerk = session.NewPerk;
                hint.text = LocalizationManager.I.Localize("got_" + shownPerk);
                rewardUntil = Time.time + 4f;
                lastGems = -1;
            }
            if (hint.transform.parent.gameObject.activeSelf && Time.timeScale == 0f)
            {
                hint.transform.parent.gameObject.SetActive(false);
                lastGems = -1;
            }
            if (Time.timeScale == 0f) return;
            if (Time.time < rewardUntil)
            {
                if (!hint.transform.parent.gameObject.activeSelf) hint.transform.parent.gameObject.SetActive(true);
                return;
            }
            var atCheckpoint = session.CanUpgrade;
            var atTrader = !atCheckpoint && trader != null && session.IsNear(trader.transform, 0.7f);
            var gems = session.Data.Inventory.Count("Gem");
            if (nearCheckpoint == atCheckpoint && nearTrader == atTrader && lastGems == gems) return;
            nearCheckpoint = atCheckpoint;
            nearTrader = atTrader;
            lastGems = gems;
            hint.transform.parent.gameObject.SetActive(atCheckpoint || atTrader);
            hint.text = atTrader ? LocalizationManager.I.Localize("trader_hint")
                : string.Format(LocalizationManager.I.Localize("checkpoint_hint"), gems);
        }

        private void Update()
        {
            if (session == null) return;

            UpdateHint();
            var usedPerk = session.PerksModel.Used;
            var isVisible = !string.IsNullOrEmpty(usedPerk);
            perkIcon.enabled = isVisible;
            perkCooldown.enabled = isVisible;

            if (!isVisible) return;

            var perk = DefsFacade.I.Perks.Get(usedPerk);
            perkIcon.sprite = perk.Icon;
            perkCooldown.sprite = perk.Icon;
            perkCooldown.fillAmount = session.PerksModel.GetCooldownProgress(usedPerk);
        }

        private void OnHealthChanged(int newValue, int oldValue)
        {
            var maxHealth = session.StatsModel.GetValue(StatId.Hp);
            var value = (float) newValue / maxHealth;
            healthBar.SetProgress(value);
        }

        public void OnSettings()
        {
            Components.PauseComponent.Pause();
        }

        public void OnHeroLevels()
        {
            if (Time.timeScale == 0f) return;
            WindowUtils.CreateWindow("UI/PlayerStatsWindow");
        }

        public void OnPerks()
        {
            if (Time.timeScale == 0f) return;
            WindowUtils.CreateWindow("UI/ManagePerksWindow");
        }

        private void OnDestroy()
        {
            LocalizationManager.I.OnLocaleChanged -= RefreshHintLanguage;
            if (session != null)
                session.Data.Hp.OnChanged -= OnHealthChanged;
        }
    }
}
