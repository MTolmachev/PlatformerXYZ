using System;
using UnityEngine;

namespace Model.Definitions.Repositories
{
    [CreateAssetMenu(menuName = "Defs/Repository/Shop", fileName = "Shop")]
    public class ShopRepository : DefRepository<ShopDef>
    {
    }

    [Serializable]
    public struct ShopDef : IHaveId
    {
        [SerializeField] private string id;
        [SerializeField] private ItemWithCount item;
        [SerializeField] private ItemWithCount price;
        [SerializeField] private string info;

        public string Id => id;
        public ItemWithCount Item => item;
        public ItemWithCount Price => price;
        public string Info => info;
    }
}
