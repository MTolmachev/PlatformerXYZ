using UnityEngine;

using System.Linq;

namespace Model.Definitions
{
    [CreateAssetMenu(menuName = "Defs/PlayerDef", fileName = "PlayerDef")]
    public class PlayerDef : ScriptableObject
    {
        [SerializeField] private int inventorySize;
        [SerializeField] private int maxHealth;
        [SerializeField] private StatDef[] stats;

        public int InventorySize => inventorySize;
        public int MaxHealth => maxHealth;
        public StatDef[] Stats => stats;

        public StatDef GetStat(StatId id)
        {
            return stats.FirstOrDefault(x => x.Id == id);
        }
    }
}
