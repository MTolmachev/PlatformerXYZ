using Components.LevelManagement;
using UnityEngine;
using UnityEngine.UI;

namespace Components
{
    public class VictoryComponent : MonoBehaviour
    {
        public void Win()
        {
            var window = Resources.Load<GameObject>("UI/VictoryWindow");
            var canvas = GameObject.FindWithTag("MainUICanvas");
            var victoryWindow = Instantiate(window, canvas.transform);
            victoryWindow.SetActive(true);

            var exit = GetComponent<ExitLevelComponent>();
            var button = victoryWindow.GetComponentInChildren<Button>();
            button.onClick.AddListener(exit.ExitLevel);
            Time.timeScale = 0f;
        }
    }
}
