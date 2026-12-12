using System;
using System.Collections.Generic;
using Model.Data;
using Model.Data.Properties;
using Model.Definitions;
using Utils;
using Utils.Disposables;

namespace Model.Models
{
    public class PerksModel : IDisposable
    {
        private readonly PlayerData data;
        public readonly StringProperty InterfaceSelection = new StringProperty();

        private readonly CompositeDisposable trash = new CompositeDisposable();
        private readonly Dictionary<string, Cooldown> cooldowns = new Dictionary<string, Cooldown>();
        public event Action OnChanged;
        public PerksModel(PlayerData data)
        {
            this.data = data;
            var perks = DefsFacade.I.Perks.All;
            if (perks.Length > 0) InterfaceSelection.Value = perks[0].Id;
            
            trash.Retain(data.Perks.Used.Subscribe((x,y) => OnChanged?.Invoke()));
            trash.Retain(InterfaceSelection.Subscribe((x,y) => OnChanged?.Invoke()));

            var used = data.Perks.Used.Value;
            if (!string.IsNullOrEmpty(used) &&
                (!data.Perks.IsUnlocked(used) || DefsFacade.I.Perks.Get(used).IsPassive))
                data.Perks.Used.Value = string.Empty;
        }

        public IDisposable Subscribe(Action call)
        {
            OnChanged += call;
            return new ActionDisposable(() => OnChanged -= call);
        }

        public string Used => data.Perks.Used.Value;
        public bool IsSuperThrowSupported => IsUsed("super-throw");
        public bool IsDoubleJumpSupported => IsUnlocked("double-jump");
        public bool TryUse(string id)
        {
            if (!IsUsed(id) || DefsFacade.I.Perks.Get(id).IsPassive) return false;

            var cooldown = GetCooldown(id);
            if (!cooldown.IsReady) return false;

            cooldown.Reset();
            return true;
        }

        public float GetCooldownProgress(string id)
        {
            var cooldown = GetCooldown(id);
            return cooldown.Value <= 0f ? 0f : cooldown.TimeLasts / cooldown.Value;
        }

        private Cooldown GetCooldown(string id)
        {
            if (cooldowns.TryGetValue(id, out var cooldown))
                return cooldown;

            var def = DefsFacade.I.Perks.Get(id);
            cooldown = new Cooldown {Value = def.Cooldown};
            cooldowns.Add(id, cooldown);
            return cooldown;
        }

        public bool Grant(string id)
        {
            if (data.Perks.IsUnlocked(id)) return false;
            var def = DefsFacade.I.Perks.Get(id);
            if (string.IsNullOrEmpty(def.Id)) return false;
            data.Perks.AddPerk(id);
            InterfaceSelection.Value = id;
            if (!def.IsPassive && string.IsNullOrEmpty(data.Perks.Used.Value))
                data.Perks.Used.Value = id;
            OnChanged?.Invoke();
            return true;
        }
        
        public void UsePerk(string id)
        {
            if (IsUnlocked(id) && !DefsFacade.I.Perks.Get(id).IsPassive)
                data.Perks.Used.Value = id;
        }
        

        public bool IsUsed(string perkId)
        {
            return data.Perks.Used.Value == perkId;
        }

        public bool IsUnlocked(string perkId)
        {
            return data.Perks.IsUnlocked(perkId);
        }

        public void Dispose()
        {
            trash.Dispose();
        }
    }
}
