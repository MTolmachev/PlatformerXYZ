using UI.PauseMenu;
using UnityEngine;
using UI.Windows.Shop;

namespace Components
{
    public class PauseComponent : MonoBehaviour
    {
        public static void Pause()
        {
            if (FindObjectOfType<UI.Windows.VictoryWindow>() != null) return;

            var shop = FindObjectOfType<ShopWindow>();
            if (shop != null)
            {
                shop.Close();
                return;
            }

            if (FindObjectsOfType<PauseMenuWindow>().Length != 0) return;

            Utils.WindowUtils.CreateWindow("UI/ManagePerksWindow");
        }
    }
}
