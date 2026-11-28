using UI.Windows.Shop;
using UnityEngine;
using Utils;

namespace Components.Interaction
{
    public class ShowShopComponent : MonoBehaviour
    {
        public void Show()
        {
            if (Time.timeScale == 0f || FindObjectOfType<ShopWindow>() != null) return;

            WindowUtils.CreateWindow("UI/ShopWindow");
        }
    }
}
