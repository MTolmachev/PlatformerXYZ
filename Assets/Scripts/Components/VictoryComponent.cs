using Components.LevelManagement;
using UI.Windows;
using UnityEngine;

namespace Components
{
    public class VictoryComponent : MonoBehaviour
    {
        [SerializeField] private VictoryWindow customWindow;
        private VictoryWindow victoryWindow;

        public void Win()
        {
            if (victoryWindow != null) return;

            var window = customWindow != null ? customWindow : Resources.Load<VictoryWindow>("UI/VictoryWindow");
            var canvas = GameObject.FindWithTag("MainUICanvas");
            victoryWindow = Instantiate(window, canvas.transform);
            victoryWindow.Show(GetComponent<ExitLevelComponent>());
        }
    }
}
