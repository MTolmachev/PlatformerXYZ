using System;
using Model;
using Model.Definitions;
using UnityEngine;
using Utils.Disposables;

namespace Effects.CameraRelated
{
    [RequireComponent(typeof(Animator))]
    public class BloodSplashOverlay : MonoBehaviour
    {
        private static readonly int Health = Animator.StringToHash("Health");
        [SerializeField] private Transform overlay;
        
        private Animator animator;
        private Vector3 overScale;
        private GameSession session;
        
        private readonly CompositeDisposable trash = new CompositeDisposable();

        private void Start()
        {
            overScale = overlay.localScale - Vector3.one;
            animator = GetComponent<Animator>();

            session = FindObjectOfType<GameSession>();
            trash.Retain(session.Data.Hp.SubscribeAndInvoke(OnHpChanged));
        }

        private void OnHpChanged(int newValue, int _)
        {
            var maxHp = session.StatsModel.GetValue(StatId.Hp);
            var hpNormalized = newValue / maxHp;
            
            animator.SetFloat(Health, hpNormalized);
            
            var overlayModifier = Mathf.Max(hpNormalized - 0.3f, 0f);
            overlay.localScale = Vector3.one + overScale * overlayModifier;
        }

        private void OnDestroy()
        {
            trash.Dispose();
        }
    }
}