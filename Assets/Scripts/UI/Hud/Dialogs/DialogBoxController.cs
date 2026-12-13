using System;
using System.Collections;
using Model.Data;
using Model.Definitions.Localization;
using UI.Localization;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using Utils;

namespace UI.Hud.Dialogs
{
    public class DialogBoxController : MonoBehaviour
    {
        [SerializeField] private Text text;
        [SerializeField] private GameObject container;
        [SerializeField] private Animator animator;

        [Space] [SerializeField] private float textSpeed = 0.09f;
        
        [Header("Sounds")]
        [SerializeField] private AudioClip typing;
        [SerializeField] private AudioClip open;
        [SerializeField] private AudioClip close;

        private DialogData data;
        private int currentSentence;
        private AudioSource sfxSource;
        private Coroutine typingRoutine;
        private UnityEvent onComplete;
        private Image speakerIcon;
        
        private static readonly int IsOpen = Animator.StringToHash("IsOpen");

        private void Start()
        {
            sfxSource = AudioUtils.FindSfxSource();
            text.font = LocaleFont.Select();
            LocalizationManager.I.OnLocaleChanged += RefreshSentence;
        }

        private void OnDestroy()
        {
            LocalizationManager.I.OnLocaleChanged -= RefreshSentence;
        }

        private void RefreshSentence()
        {
            text.font = LocaleFont.Select();
            if (data == null || !container.activeSelf || currentSentence >= data.SentenceKeys.Length) return;
            StopTypeAnimation();
            text.text = GetCurrentSentence();
        }

        public void ShowDialog(DialogData data, UnityEvent onComplete = null)
        {
            this.data = data;
            this.onComplete = onComplete;
            currentSentence = 0;
            text.text = string.Empty;
            UpdateSpeakerIcon();
            
            container.SetActive(true);
            sfxSource.PlayOneShot(open);
            animator.SetBool(IsOpen, true);
        }

        private IEnumerator TypeDialogText()
        {
            text.text = string.Empty;
            var sentence = GetCurrentSentence();
            
            foreach (var letter in sentence)
            {
                text.text += letter;
                sfxSource.PlayOneShot(typing);
                yield return new WaitForSeconds(textSpeed);
            }
            
            typingRoutine = null;
        }

        public void OnSkip()
        {
            if(typingRoutine == null) return;

            StopTypeAnimation();
            text.text = GetCurrentSentence();
        }

        private void StopTypeAnimation()
        {
            if(typingRoutine != null) 
                StopCoroutine(typingRoutine);
            typingRoutine = null;
        }

        public void OnContinue()
        {
            StopTypeAnimation();
            currentSentence++;
            
            var isDialogCompleted = currentSentence >= data.SentenceKeys.Length;
            if (isDialogCompleted)
            {
                HideDialogBox();
            }
            else
            {
                OnStartDialogAnimation();
            }
        }

        private void HideDialogBox()
        {
            animator.SetBool(IsOpen, false);
            sfxSource.PlayOneShot(close);
        }

        private void OnStartDialogAnimation()
        {
            UpdateSpeakerIcon();
            typingRoutine = StartCoroutine(TypeDialogText());
        }

        private void UpdateSpeakerIcon()
        {
            var sprite = data.GetSpeakerIcon(currentSentence);
            if (sprite != null && speakerIcon == null)
            {
                var iconObject = new GameObject("SpeakerIcon", typeof(RectTransform), typeof(Image));
                iconObject.layer = container.layer;
                iconObject.transform.SetParent(container.transform, false);
                speakerIcon = iconObject.GetComponent<Image>();
                speakerIcon.raycastTarget = false;
                speakerIcon.preserveAspect = true;
                speakerIcon.rectTransform.sizeDelta = new Vector2(24, 24);
            }

            if (speakerIcon == null) return;
            speakerIcon.gameObject.SetActive(sprite != null);
            speakerIcon.sprite = sprite;
            var right = data.IsSpeakerOnRight(currentSentence);
            var rect = speakerIcon.rectTransform;
            rect.anchorMin = rect.anchorMax = new Vector2(right ? 1 : 0, 1);
            rect.pivot = new Vector2(right ? 1 : 0, 0);
            rect.anchoredPosition = new Vector2(0, 2);
        }

        private string GetCurrentSentence()
        {
            var key = data.SentenceKeys[currentSentence];
            return LocalizationManager.I.Localize(key);
        }

        private void OnCloseAnimationComplete()
        {
            container.SetActive(false);
            var completed = onComplete;
            onComplete = null;
            completed?.Invoke();
        }
    }
}
