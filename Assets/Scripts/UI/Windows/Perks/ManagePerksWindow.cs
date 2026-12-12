using Model;
using Model.Definitions;
using Model.Definitions.Localization;
using Model.Definitions.Repositories;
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
                label.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
                label.text = LocalizationManager.I.Localize(useButton.interactable ? "perk_equip" : "perk_equipped");
            }

            info.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            info.resizeTextForBestFit = true;
            info.resizeTextMinSize = 5;
            info.resizeTextMaxSize = 8;
            info.text = LocalizationManager.I.Localize(def.Info) + "\n" +
                        LocalizationManager.I.Localize(def.IsPassive ? "perk_type_passive" : "perk_type_active") + "\n" +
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
            trash.Dispose();
        }
    }
}
