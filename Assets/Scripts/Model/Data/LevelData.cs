using System;
using System.Collections.Generic;
using System.Linq;
using Model.Definitions;
using UnityEngine;

namespace Model.Data
{
    [Serializable]
    public class LevelData
    {
        [SerializeField] private List<LevelProgress> progress = new List<LevelProgress>();

        public int GetLevel(StatId id)
        {
            var statProgress = progress.FirstOrDefault(x => x.Id == id);
            return statProgress?.Level ?? 0;
        }

        public void LevelUp(StatId id)
        {
            var statProgress = progress.FirstOrDefault(x => x.Id == id);
            if (statProgress == null)
                progress.Add(new LevelProgress(id, 1));
            else
                statProgress.Level++;
        }
    }

    [Serializable]
    public class LevelProgress
    {
        public StatId Id;
        public int Level;

        public LevelProgress(StatId id, int level)
        {
            Id = id;
            Level = level;
        }
    }
}
