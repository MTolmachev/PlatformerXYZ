using System;
using Model.Data;
using Model.Data.Properties;
using Model.Definitions;
using Model.Definitions.Repositories;
using Utils.Disposables;

namespace Model.Models
{
    public enum ShopBuyResult
    {
        Success,
        NotEnoughMoney,
        InventoryFull,
        Unavailable
    }

    public class ShopModel : IDisposable
    {
        private readonly PlayerData data;
        private readonly CompositeDisposable trash = new CompositeDisposable();

        public readonly StringProperty InterfaceSelection = new StringProperty();
        public event Action OnChanged;

        public ShopModel(PlayerData data)
        {
            this.data = data;
            var offers = DefsFacade.I.Shop.All;
            if (offers.Length > 0)
                InterfaceSelection.Value = offers[0].Id;

            trash.Retain(InterfaceSelection.Subscribe((newValue, oldValue) => OnChanged?.Invoke()));
            data.Inventory.OnChanged += OnInventoryChanged;
            trash.Retain(new ActionDisposable(() => data.Inventory.OnChanged -= OnInventoryChanged));
        }

        public IDisposable Subscribe(Action callback)
        {
            OnChanged += callback;
            return new ActionDisposable(() => OnChanged -= callback);
        }

        private void OnInventoryChanged(string id, int value)
        {
            OnChanged?.Invoke();
        }

        public bool CanBuy(string id)
        {
            var def = DefsFacade.I.Shop.Get(id);
            return IsAvailable(def) && data.Inventory.IsEnough(def.Price)
                   && data.Inventory.CanAdd(def.Item.ItemId, def.Item.Count);
        }

        public ShopBuyResult Buy(string id)
        {
            var def = DefsFacade.I.Shop.Get(id);
            if (!IsAvailable(def)) return ShopBuyResult.Unavailable;
            if (!data.Inventory.IsEnough(def.Price)) return ShopBuyResult.NotEnoughMoney;
            if (!data.Inventory.CanAdd(def.Item.ItemId, def.Item.Count)) return ShopBuyResult.InventoryFull;
            if (!data.Inventory.Add(def.Item.ItemId, def.Item.Count)) return ShopBuyResult.InventoryFull;

            data.Inventory.Remove(def.Price.ItemId, def.Price.Count);
            return ShopBuyResult.Success;
        }

        private bool IsAvailable(ShopDef def)
        {
            return !string.IsNullOrEmpty(def.Id) && def.Item.Count > 0 && def.Price.Count > 0
                   && def.Item.ItemId != def.Price.ItemId
                   && !DefsFacade.I.Items.Get(def.Item.ItemId).IsVoid
                   && !DefsFacade.I.Items.Get(def.Price.ItemId).IsVoid;
        }

        public void Dispose()
        {
            trash.Dispose();
        }
    }
}
