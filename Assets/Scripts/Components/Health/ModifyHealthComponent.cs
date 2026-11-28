using System;
using UnityEngine;

namespace Components.Health
{
    public class ModifyHealthComponent : MonoBehaviour
    {
        [SerializeField] private int amount;
        [SerializeField] private ChangeHealthType type;

        public void SetAmount(int value)
        {
            amount = Mathf.Max(0, value);
        }

        public void ApplyHealthChange(GameObject target)
        {
            var healthComponent = target.GetComponentInParent<HealthComponent>();
            if (healthComponent == null) return;
            switch (type)
            {
                case ChangeHealthType.Damage:
                    var healthBeforeDamage = healthComponent.CurrentHealth;
                    healthComponent.TakeDamage(amount);

                    if (target.CompareTag("Enemy"))
                    {
                        var damageDealt = healthBeforeDamage - healthComponent.CurrentHealth;
                        Debug.Log(
                            $"[Damage] {healthComponent.gameObject.name}: dealt {damageDealt} HP, " +
                            $"remaining {healthComponent.CurrentHealth} HP.",
                            healthComponent.gameObject);
                    }
                    break;
                case ChangeHealthType.Heal:
                    healthComponent.TryHeal(amount);
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
        
        private enum ChangeHealthType
        {
            Damage,
            Heal
        }
    }

    
}
