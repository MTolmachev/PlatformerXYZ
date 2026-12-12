using Model;
using Model.Definitions;
using Model.Definitions.Localization;
using Model.Definitions.Repositories;
using Model.Models;
using UI.Widgets;
using UnityEngine;
using UnityEngine.UI;
using Utils.Disposables;

namespace UI.Windows.Shop
{
    public class ShopWindow : AnimatedWindow
    {
        [SerializeField] private Button buyButton;
        [SerializeField] private ItemWidget price;
        [SerializeField] private Text info;
        [SerializeField] private Text coins;
        [SerializeField] private Text status;
        [SerializeField] private Transform container;
        [SerializeField] private ShopItemWidget prefab;

        private readonly CompositeDisposable trash = new CompositeDisposable();
        private DataGroup<ShopDef, ShopItemWidget> dataGroup;
        private GameSession session;
        private float defaultTimeScale;

        private void Awake()
        {
            defaultTimeScale = Time.timeScale;
            Time.timeScale = 0f;
        }

        protected override void Start()
        {
            base.Start();
            session = FindObjectOfType<GameSession>();
            dataGroup = new DataGroup<ShopDef, ShopItemWidget>(prefab, container);

            trash.Retain(session.ShopModel.Subscribe(OnShopChanged));
            trash.Retain(buyButton.onClick.Subscribe(OnBuy));
            OnShopChanged();
        }

        private void OnShopChanged()
        {
            dataGroup.SetData(DefsFacade.I.Shop.All);
            var selected = session.ShopModel.InterfaceSelection.Value;
            var def = DefsFacade.I.Shop.Get(selected);
            price.SetData(def.Price);
            info.text = LocalizationManager.I.Localize(def.Info) + "\n\nx " + def.Item.Count;
            coins.text = string.Format(LocalizationManager.I.Localize("shop_coins"),
                session.Data.Inventory.Count("Coin"));
            buyButton.interactable = session.ShopModel.CanBuy(selected);
            status.text = string.Empty;
        }

        private void OnBuy()
        {
            var result = session.ShopModel.Buy(session.ShopModel.InterfaceSelection.Value);
            OnShopChanged();

            switch (result)
            {
                case ShopBuyResult.Success:
                    session.SavePreparation();
                    status.text = LocalizationManager.I.Localize("shop_purchased");
                    break;
                case ShopBuyResult.InventoryFull:
                    status.text = LocalizationManager.I.Localize("shop_inventory_full");
                    break;
                case ShopBuyResult.NotEnoughMoney:
                    status.text = LocalizationManager.I.Localize("shop_not_enough_money");
                    break;
                default:
                    status.text = LocalizationManager.I.Localize("shop_unavailable");
                    break;
            }
        }

        private void OnDestroy()
        {
            trash.Dispose();
            Time.timeScale = defaultTimeScale;
        }
    }
}
