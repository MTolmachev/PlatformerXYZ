using System;
using Model.Data;
using Model.Data.Properties;
using Model.Definitions;
using Utils.Disposables;

namespace Model.Models
{
    public class StatsModel : IDisposable
    {
        private readonly PlayerData data;
        private readonly Func<bool> canUpgrade;
        private readonly CompositeDisposable trash = new CompositeDisposable();

        public readonly ObservableProperty<StatId> InterfaceSelectedStat =
            new ObservableProperty<StatId>();

        public event Action OnChanged;
        public event Action<StatId> OnUpgraded;

        public StatsModel(PlayerData data, Func<bool> canUpgrade)
        {
            this.data = data;
            this.canUpgrade = canUpgrade;
            trash.Retain(InterfaceSelectedStat.Subscribe((newValue, oldValue) => OnChanged?.Invoke()));
        }

        public IDisposable Subscribe(Action callback)
        {
            OnChanged += callback;
            return new ActionDisposable(() => OnChanged -= callback);
        }

        public bool LevelUp(StatId id)
        {
            if (canUpgrade == null || !canUpgrade()) return false;

            var nextLevel = GetCurrentLevel(id) + 1;
            if (!TryGetLevelDef(id, nextLevel, out var nextLevelDef)) return false;
            if (!data.Inventory.IsEnough(nextLevelDef.Price)) return false;

            data.Inventory.Remove(nextLevelDef.Price.ItemId, nextLevelDef.Price.Count);
            data.Levels.LevelUp(id);

            OnChanged?.Invoke();
            OnUpgraded?.Invoke(id);
            return true;
        }

        public float GetValue(StatId id, int level = -1)
        {
            return TryGetLevelDef(id, level, out var levelDef) ? levelDef.Value : 0f;
        }

        public bool TryGetLevelDef(StatId id, int level, out StatLevelDef levelDef)
        {
            if (level < 0)
                level = GetCurrentLevel(id);

            var levels = DefsFacade.I.Player.GetStat(id).Levels;
            if (levels != null && level >= 0 && level < levels.Length)
            {
                levelDef = levels[level];
                return true;
            }

            levelDef = default;
            return false;
        }

        public int GetCurrentLevel(StatId id)
        {
            return data.Levels.GetLevel(id);
        }

        public void Dispose()
        {
            trash.Dispose();
        }
    }
}
