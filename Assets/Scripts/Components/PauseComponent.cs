using UI;
using UI.Windows;
using UnityEngine;
using Utils;

namespace Components
{
    public class PauseComponent : MonoBehaviour
    {
        public static void Pause()
        {
            var canvas = GameObject.FindWithTag("MainUICanvas");
            if (canvas == null) return;

            var windows = canvas.GetComponentsInChildren<AnimatedWindow>();
            if (windows.Length == 0)
            {
                WindowUtils.CreateWindow("UI/PauseMenuWindow");
                return;
            }

            var topWindow = windows[windows.Length - 1];
            if (!(topWindow is VictoryWindow))
                topWindow.Close();
        }
    }
}
