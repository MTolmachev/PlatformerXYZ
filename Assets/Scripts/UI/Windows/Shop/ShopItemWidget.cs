using Model;
using Model.Definitions;
using Model.Definitions.Repositories;
using UI.Widgets;
using UnityEngine;
using UnityEngine.UI;

namespace UI.Windows.Shop
{
    public class ShopItemWidget : MonoBehaviour, IItemRenderer<ShopDef>
    {
        [SerializeField] private Image icon;
        [SerializeField] private GameObject isSelected;

        private GameSession session;
        private ShopDef data;

        private void Start()
        {
            session = FindObjectOfType<GameSession>();
            UpdateView();
        }

        public void SetData(ShopDef data, int index)
        {
            this.data = data;
            if (session != null)
                UpdateView();
        }

        public void OnSelect()
        {
            session.ShopModel.InterfaceSelection.Value = data.Id;
        }

        private void UpdateView()
        {
            icon.sprite = DefsFacade.I.Items.Get(data.Item.ItemId).Icon;
            isSelected.SetActive(session.ShopModel.InterfaceSelection.Value == data.Id);
        }
    }
}
