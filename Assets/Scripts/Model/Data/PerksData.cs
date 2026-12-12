using System;
using System.Collections.Generic;
using Model.Data.Properties;
using Model.Definitions;
using UnityEngine;

namespace Model.Data
{
    [Serializable]
    public class PerksData
    {
        [SerializeField, PerkId] private StringProperty used = new StringProperty();
        [SerializeField, PerkId] private List<string> unlocked;
        
        public StringProperty Used => used;

        public void AddPerk(string id)
        {
            if (unlocked == null)
                unlocked = new List<string>();
            if(!unlocked.Contains(id))
                unlocked.Add(id);
        }

        public bool IsUnlocked(string id)
        {
            return unlocked != null && unlocked.Contains(id);
        }
    }
}
