using System;
using System.Collections.Generic;
using Model.Data;
using Model.Data.Properties;
using Model.Definitions;
using Model.Definitions.Repositories.Items;
using UnityEngine;
using Utils.Disposables;

namespace Model.Models
{
    public class QuickInventoryModel : IDisposable
    {
        private readonly PlayerData data;
        
        private readonly List<InventoryItemData> inventory = new List<InventoryItemData>();
        public IReadOnlyList<InventoryItemData> Inventory => inventory;
        
        public readonly IntProperty SelectedIndex =  new IntProperty();

        public event Action OnChanged;

        public InventoryItemData SelectedItem =>
            TryGetSelectedItem(out var selectedItem) ? selectedItem : null;

        public ItemDef SelectedDef => DefsFacade.I.Items.Get(SelectedItem?.Id);

        public QuickInventoryModel(PlayerData data)
        {
            this.data = data;

            data.Inventory.GetAll(ItemTag.Usable, inventory);
            data.Inventory.OnChanged += OnChangedInventory;
        }

        public IDisposable Subscribe(Action call)
        {
            OnChanged += call;
            return new ActionDisposable(() => OnChanged -= call);
        }

        private void OnChangedInventory(string id, int value)
        {
            var changedItemDef = DefsFacade.I.Items.Get(id);
            if (!changedItemDef.HasTag(ItemTag.Usable)) return;

            var selectedId = TryGetSelectedItem(out var selectedItem) ? selectedItem.Id : null;
            data.Inventory.GetAll(ItemTag.Usable, inventory);

            if (Inventory.Count == 0)
            {
                SelectedIndex.Value = 0;
            }
            else
            {
                var previousItemIndex = -1;
                for (var i = 0; i < inventory.Count; i++)
                {
                    if (inventory[i].Id != selectedId) continue;
                    previousItemIndex = i;
                    break;
                }
                SelectedIndex.Value = previousItemIndex >= 0
                    ? previousItemIndex
                    : Mathf.Clamp(SelectedIndex.Value, 0, Inventory.Count - 1);
            }

            OnChanged?.Invoke();
        }

        public void SetNextItem()
        {
            if (Inventory.Count <= 1) return;

            SelectedIndex.Value = (int) Mathf.Repeat(SelectedIndex.Value + 1, Inventory.Count);
        }

        public bool TryGetSelectedItem(out InventoryItemData item)
        {
            if (Inventory.Count == 0 || SelectedIndex.Value < 0 || SelectedIndex.Value >= Inventory.Count)
            {
                item = null;
                return false;
            }

            item = Inventory[SelectedIndex.Value];
            return true;
        }

        public void Dispose()
        {
            data.Inventory.OnChanged -= OnChangedInventory;
        }
    }
}
