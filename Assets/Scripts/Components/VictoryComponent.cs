using Components.LevelManagement;
using UI.Windows;
using UnityEngine;

namespace Components
{
    public class VictoryComponent : MonoBehaviour
    {
        private VictoryWindow victoryWindow;

        public void Win()
        {
            if (victoryWindow != null) return;

            var window = Resources.Load<VictoryWindow>("UI/VictoryWindow");
            var canvas = GameObject.FindWithTag("MainUICanvas");
            victoryWindow = Instantiate(window, canvas.transform);
            victoryWindow.Show(GetComponent<ExitLevelComponent>());
        }
    }
}
