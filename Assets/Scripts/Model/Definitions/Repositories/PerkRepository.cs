using System;
using Model.Definitions.Repositories.Items;
using UnityEngine;

namespace Model.Definitions.Repositories
{
    [CreateAssetMenu(menuName = "Defs/Repository/Perks", fileName = "Perks")]

    public class PerkRepository : DefRepository<PerkDef>
    {
        
    }

    [Serializable]
    public struct PerkDef : IHaveId
    {
        [SerializeField] private string id;
        [SerializeField] private Sprite icon;
        [SerializeField] private string info;
        [SerializeField] private float cooldown;
        [SerializeField] private bool isPassive;
        [SerializeField] private string unlockHint;

        
        public string Id => id;
        public Sprite Icon => icon;
        public string Info => info;
        public float Cooldown => cooldown;
        public bool IsPassive => isPassive;
        public string UnlockHint => unlockHint;
    }

    [Serializable]
    public struct ItemWithCount
    {
        [InventoryId] [SerializeField] private string itemId;
        [SerializeField] private int count;
        
        public string ItemId => itemId;
        public int Count => count;
    }
}
