using Model.Definitions.Localization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI.Localization
{
    [DisallowMultipleComponent]
    public class LocaleFont : MonoBehaviour
    {
        [SerializeField] private string englishWorldText;

        private static TMP_FontAsset courneuf;
        private static TMP_FontAsset departureMono;
        private static Font fallback;
        private Text label;
        private TMP_Text worldLabel;
        private TMP_FontAsset originalWorldFont;
        private Material originalWorldMaterial;
        private string originalWorldText;

        private static TMP_FontAsset Courneuf
        {
            get
            {
                if (courneuf == null)
                    courneuf = Resources.Load<TMP_FontAsset>("UI/Courneuf Bitmap");
                return courneuf;
            }
        }

        private static TMP_FontAsset DepartureMono
        {
            get
            {
                if (departureMono == null)
                    departureMono = Resources.Load<TMP_FontAsset>("UI/Departure Mono Bitmap");
                return departureMono;
            }
        }

        public static Font Select()
        {
            var font = LocalizationManager.I.LocaleKey == "ru" ? DepartureMono : Courneuf;
            if (font != null && font.sourceFontFile != null)
                return font.sourceFontFile;
            if (fallback == null)
                fallback = Resources.GetBuiltinResource<Font>("Arial.ttf");
            return fallback;
        }

        private void Awake()
        {
            label = GetComponent<Text>();
            if (label != null) return;

            worldLabel = GetComponent<TMP_Text>();
            if (worldLabel == null) return;
            originalWorldFont = worldLabel.font;
            originalWorldMaterial = worldLabel.fontSharedMaterial;
            originalWorldText = worldLabel.text;
        }

        private void OnEnable()
        {
            LocalizationManager.I.OnLocaleChanged += Apply;
            Apply();
        }

        private void OnDisable()
        {
            LocalizationManager.I.OnLocaleChanged -= Apply;
        }

        private void Apply()
        {
            if (label != null)
            {
                label.font = Select();
                return;
            }

            if (worldLabel == null) return;
            var isRussian = LocalizationManager.I.LocaleKey == "ru";
            var font = isRussian ? DepartureMono : Courneuf;
            worldLabel.font = font != null ? font : originalWorldFont;
            worldLabel.fontSharedMaterial = font != null ? font.material : originalWorldMaterial;
            worldLabel.text = isRussian ? originalWorldText : englishWorldText;
        }
    }
}
