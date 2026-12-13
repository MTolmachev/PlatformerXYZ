using Model;
using Model.Definitions;
using Model.Definitions.Localization;
using Model.Definitions.Repositories;
using Model.Models;
using UI.Localization;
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
        private string statusKey;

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
            LocalizationManager.I.OnLocaleChanged += RefreshText;
            OnShopChanged();
        }

        private void OnShopChanged()
        {
            dataGroup.SetData(DefsFacade.I.Shop.All);
            var selected = session.ShopModel.InterfaceSelection.Value;
            var def = DefsFacade.I.Shop.Get(selected);
            price.SetData(def.Price);
            buyButton.interactable = session.ShopModel.CanBuy(selected);
            statusKey = null;
            RefreshText();
        }

        private void RefreshText()
        {
            var font = LocaleFont.Select();
            info.font = font;
            coins.font = font;
            status.font = font;
            var def = DefsFacade.I.Shop.Get(session.ShopModel.InterfaceSelection.Value);
            info.text = string.Format(LocalizationManager.I.Localize("shop_item_details"),
                LocalizationManager.I.Localize(def.Info), def.Item.Count);
            coins.text = string.Format(LocalizationManager.I.Localize("shop_coins"),
                session.Data.Inventory.Count("Coin"));
            status.text = statusKey == null ? string.Empty : LocalizationManager.I.Localize(statusKey);
        }

        private void OnBuy()
        {
            var result = session.ShopModel.Buy(session.ShopModel.InterfaceSelection.Value);
            OnShopChanged();

            switch (result)
            {
                case ShopBuyResult.Success:
                    session.SavePreparation();
                    statusKey = "shop_purchased";
                    break;
                case ShopBuyResult.InventoryFull:
                    statusKey = "shop_inventory_full";
                    break;
                case ShopBuyResult.NotEnoughMoney:
                    statusKey = "shop_not_enough_money";
                    break;
                default:
                    statusKey = "shop_unavailable";
                    break;
            }
            RefreshText();
        }

        private void OnDestroy()
        {
            LocalizationManager.I.OnLocaleChanged -= RefreshText;
            trash.Dispose();
            Time.timeScale = defaultTimeScale;
        }
    }
}
