using System;
using Model.Definitions.Localization;
using UnityEngine;
using UnityEngine.UI;

namespace UI.Localization
{
    [RequireComponent(typeof(Text))]
    public class LocalizeText : MonoBehaviour
    {
        [SerializeField] private string key;
        [SerializeField] private bool capitalize;

        private Text text;

        private void Awake()
        {
            text = GetComponent<Text>();
        }

        private void OnEnable()
        {
            LocalizationManager.I.OnLocaleChanged += Localize;
            Localize();
        }

        private void Localize()
        {
            var localized = LocalizationManager.I.Localize(key);
            localized = capitalize ? localized.ToUpperInvariant() : localized;
            text.font = LocaleFont.Select();
            text.text = localized;
        }

        private void OnDisable()
        {
            LocalizationManager.I.OnLocaleChanged -= Localize;
        }
    }
}
