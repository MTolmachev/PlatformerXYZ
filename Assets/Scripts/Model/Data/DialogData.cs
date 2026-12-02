using System;
using UnityEngine;
using UnityEngine.Serialization;

namespace Model.Data
{
    [Serializable]
    public class DialogData
    {
        [FormerlySerializedAs("sentences")]
        [SerializeField] private string[] sentenceKeys;
        [SerializeField] private Sprite[] speakerIcons;
        [SerializeField] private bool[] speakerOnRight;

        public string[] SentenceKeys => sentenceKeys;

        public Sprite GetSpeakerIcon(int index)
        {
            return speakerIcons != null && index < speakerIcons.Length ? speakerIcons[index] : null;
        }

        public bool IsSpeakerOnRight(int index)
        {
            return speakerOnRight != null && index < speakerOnRight.Length && speakerOnRight[index];
        }
    }
}
