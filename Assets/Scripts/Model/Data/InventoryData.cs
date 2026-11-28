using System;
using System.Collections.Generic;
using System.Linq;
using Model.Definitions;
using Model.Definitions.Repositories;
using Model.Definitions.Repositories.Items;
using UnityEngine;

namespace Model.Data
{
    [Serializable]
    public class InventoryData
    {
        [SerializeField] private List<InventoryItemData> inventory = new List<InventoryItemData>();

        public delegate void OnInventoryChanged(string id, int value);
        
        public OnInventoryChanged OnChanged;
        
        public bool Add(string id, int value)
        {
            if (value <= 0) return false;

            var itemDef = DefsFacade.I.Items.Get(id);
            if (itemDef.IsVoid) return false;

            var isAdded = itemDef.HasTag(ItemTag.Stackable)
                ? AddToStack(id, value)
                : AddNonStack(id, value);

            if (!isAdded) return false;

            OnChanged?.Invoke(id, Count(id));
            return true;
        }

        public InventoryItemData[] GetAll(params ItemTag[] tags)
        {
            var retValue = new List<InventoryItemData>();
            foreach (var item in inventory)
            {
                var itemDef = DefsFacade.I.Items.Get(item.Id);
                var isAllRequirementsMet = tags.All(x => itemDef.HasTag(x));
                if(isAllRequirementsMet)
                    retValue.Add(item);
            }
            return retValue.ToArray();
        }

        private bool AddToStack(string id, int value)
        {
            if (!CanAdd(id, value)) return false;
            var item = GetItem(id);
            if (item == null)
            {
                item = new InventoryItemData(id);
                inventory.Add(item);
            }

            item.Value += value;
            return true;
        }

        private bool AddNonStack(string id, int value)
        {
            var itemDef = DefsFacade.I.Items.Get(id);
            if (itemDef.HasTag(ItemTag.Usable))
            {
                var itemsLeft = DefsFacade.I.Player.InventorySize - GetOccupiedSlots();
                value = Mathf.Min(itemsLeft, value);
            }
            if (value <= 0) return false;

            for (var i = 0; i < value; i++)
            {
                var item = new InventoryItemData(id) { Value = 1 };
                inventory.Add(item);
            }

            return true;
        }

        public bool CanAdd(string id, int value)
        {
            if (value <= 0) return false;

            var itemDef = DefsFacade.I.Items.Get(id);
            if (itemDef.IsVoid) return false;
            if (!itemDef.HasTag(ItemTag.Usable)) return true;

            if (itemDef.HasTag(ItemTag.Stackable) && GetItem(id) != null)
                return true;

            var slotsRequired = itemDef.HasTag(ItemTag.Stackable) ? 1 : value;
            return GetOccupiedSlots() + slotsRequired <= DefsFacade.I.Player.InventorySize;
        }

        private int GetOccupiedSlots()
        {
            var count = 0;
            foreach (var item in inventory)
            {
                if (DefsFacade.I.Items.Get(item.Id).HasTag(ItemTag.Usable))
                    count++;
            }
            return count;
        }

        public void Remove(string id, int value)
        {
            var itemDef = DefsFacade.I.Items.Get(id);
            if (itemDef.IsVoid) return;

            if (itemDef.HasTag(ItemTag.Stackable))
            {
                RemoveFromStack(id, value);
            }
            else
            {
                RemoveNonStack(id, value);
            }

            OnChanged?.Invoke(id, Count(id));
        }

        private void RemoveFromStack(string id, int value)
        {
            var item = GetItem(id);
            if (item == null) return;

            item.Value -= value;
            if (item.Value <= 0)
                inventory.Remove(item);
        }

        private void RemoveNonStack(string id, int value)
        {
            for (var i = 0; i < value; i++)
            {
                var item = GetItem(id);
                if (item == null) return;

                inventory.Remove(item);
            }
        }

        private InventoryItemData GetItem(string id)
        {
            foreach (var item in inventory)
            {
                if (item.Id == id)
                    return item;
            }

            return null;
        }

        public int Count(string id)
        {
            var count = 0;
            foreach (var item in inventory)
            {
                if (item.Id == id)
                    count += item.Value;
            }
            return count;
        }

        public bool IsEnough(params ItemWithCount[] items)
        {
            var requiredItems = new Dictionary<string, int>();

            foreach (var item in items)
            {
                if (requiredItems.ContainsKey(item.ItemId))
                    requiredItems[item.ItemId] += item.Count;
                else
                    requiredItems.Add(item.ItemId, item.Count);
            }

            foreach (var requiredItem in requiredItems)
            {
                if (Count(requiredItem.Key) < requiredItem.Value)
                    return false;
            }

            return true;
        }

    }

    [Serializable]
    public class InventoryItemData
    {
        [InventoryId] public string Id;
        public int Value;

        public InventoryItemData(string id)
        {
            Id = id;
        }
    }
}
