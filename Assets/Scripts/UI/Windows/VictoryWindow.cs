using Components.LevelManagement;
using Model;
using UnityEngine;
using UnityEngine.UI;

namespace UI.Windows
{
    public class VictoryWindow : AnimatedWindow
    {
        [SerializeField] private Text coins;
        [SerializeField] private Text gems;
        [SerializeField] private Button continueButton;

        public void Show(ExitLevelComponent exit)
        {
            var inventory = FindObjectOfType<GameSession>().Data.Inventory;
            coins.text = inventory.Count("Coin").ToString();
            gems.text = inventory.Count("Gem").ToString();
            continueButton.onClick.AddListener(() =>
            {
                continueButton.interactable = false;
                exit.ExitLevel();
            });

            Time.timeScale = 0f;
        }
    }
}
