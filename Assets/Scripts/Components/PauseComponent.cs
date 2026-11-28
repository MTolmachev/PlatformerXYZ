using UI.PauseMenu;
using UnityEngine;
using UI.Windows.Shop;

namespace Components
{
    public class PauseComponent : MonoBehaviour
    {
        public static void Pause()
        {
            var shop = FindObjectOfType<ShopWindow>();
            if (shop != null)
            {
                shop.Close();
                return;
            }

            if (FindObjectsOfType<PauseMenuWindow>().Length != 0) return;

            var window = Resources.Load<GameObject>("UI/ManagePerksWindow");
            var canvas = FindObjectOfType<Canvas>();
            Instantiate(window, canvas.transform);
        }
    }
}
