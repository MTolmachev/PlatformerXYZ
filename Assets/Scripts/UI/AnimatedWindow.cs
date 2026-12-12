using System;
using UnityEngine;

namespace UI
{
    public class AnimatedWindow : MonoBehaviour
    {
        private static readonly int Show = Animator.StringToHash("Show");
        private static readonly int Hide = Animator.StringToHash("Hide");
        private Animator animator;

        private bool pausedGame;

        protected void PauseGame()
        {
            if (Time.timeScale == 0f) return;
            pausedGame = true;
            Time.timeScale = 0f;
        }

        private void OnDisable()
        {
            if (pausedGame) Time.timeScale = 1f;
        }

        protected virtual void Start()
        {
            // Close can be called before Start; do not show the window again.
            if (animator != null) return;

            animator = GetComponent<Animator>();
            animator.updateMode = AnimatorUpdateMode.UnscaledTime;
            animator.SetTrigger(Show);
        }

        public void Close()
        {
            if (animator == null)
            {
                animator = GetComponent<Animator>();
                animator.updateMode = AnimatorUpdateMode.UnscaledTime;
            }

            animator.SetTrigger(Hide);
        }

        public virtual void OnCloseAnimationComplete()
        {
            Destroy(gameObject);
        }
    }
}
