using System;
using UI.LevelsLoader;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace UI.Windows.MainMenu
{
    public class MainManuWindow : AnimatedWindow
    {
        private Action closeAction;
        
        public void OnShowSettings()
        {
            Utils.WindowUtils.CreateWindow("UI/SettingsWindow");
        }

        public void OnLanguages()
        {
            Utils.WindowUtils.CreateWindow("UI/LocalizationWindow");
        }

        public void OnStartGame()
        {
            closeAction = () =>
            {
                var loader = FindObjectOfType<LevelLoader>();
                loader.LoadLevel("Level 1");
            };
            Close();
        }

        public void OnExit()
        {
            closeAction = () =>
            {
                Application.Quit();
            
#if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
#endif
            };
            Close();
        }

        public override void OnCloseAnimationComplete()
        {
            base.OnCloseAnimationComplete();
            closeAction?.Invoke();
        }
    }
}
