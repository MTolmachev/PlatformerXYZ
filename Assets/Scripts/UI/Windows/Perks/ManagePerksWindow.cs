using Model;
using Model.Definitions;
using Model.Definitions.Localization;
using Model.Definitions.Repositories;
using UI.Localization;
using UI.Widgets;
using UnityEngine;
using UnityEngine.UI;
using Utils.Disposables;

namespace UI.Windows.Perks
{
    public class ManagePerksWindow : AnimatedWindow
    {
        [SerializeField] private Button useButton;
        [SerializeField] private Text info;
        [SerializeField] private Transform container;

        private PredefinedDataGroup<PerkDef, PerkWidget> dataGroup;
        private readonly CompositeDisposable trash =  new CompositeDisposable();

        private GameSession session;

        protected override void Start()
        {
            base.Start();
            PauseGame();

            dataGroup = new PredefinedDataGroup<PerkDef, PerkWidget>(container);
            session = FindObjectOfType<GameSession>();

            trash.Retain(session.PerksModel.Subscribe(OnPerksChanged));
            trash.Retain(useButton.onClick.Subscribe(OnUse));
            LocalizationManager.I.OnLocaleChanged += OnPerksChanged;

            OnPerksChanged();
        }

        private void OnPerksChanged()
        {
            dataGroup.SetData(DefsFacade.I.Perks.All);
            var selected = session.PerksModel.InterfaceSelection.Value;

            var unlocked = session.PerksModel.IsUnlocked(selected);
            var def = DefsFacade.I.Perks.Get(selected);
            useButton.gameObject.SetActive(unlocked && !def.IsPassive);
            useButton.interactable = unlocked && !def.IsPassive && session.PerksModel.Used != selected;

            foreach (var label in useButton.GetComponentsInChildren<Text>(true))
            {
                label.font = LocaleFont.Select();
                label.text = LocalizationManager.I.Localize(useButton.interactable ? "perk_equip" : "perk_equipped");
            }

            info.font = LocaleFont.Select();
            info.resizeTextForBestFit = true;
            info.resizeTextMinSize = 5;
            info.resizeTextMaxSize = 8;
            var perkType = def.IsPassive
                ? LocalizationManager.I.Localize("perk_type_passive")
                : string.Format(LocalizationManager.I.Localize("perk_type_active"), def.Cooldown);
            info.text = LocalizationManager.I.Localize(def.Info) + "\n" + perkType + "\n" +
                        LocalizationManager.I.Localize(unlocked ? "perk_learned" : def.UnlockHint);
        }

        private void OnUse()
        {
            var selected = session.PerksModel.InterfaceSelection.Value;
            session.PerksModel.UsePerk(selected);
            session.SavePreparation();
        }

        private void OnDestroy()
        {
            LocalizationManager.I.OnLocaleChanged -= OnPerksChanged;
            trash.Dispose();
        }
    }
}
