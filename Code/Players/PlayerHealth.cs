using Code.Core.EventBus;
using Code.GondrLib.Entities;
using Code.HN.Events;
using UnityEngine;

namespace Code.HN.Players
{
    public class PlayerHealth : EntityHealth
    {
        public override void SetUpHealth(int maxHealth)
        {
            base.SetUpHealth(maxHealth);
            
            Bus<PlayerHealthChangedEvent>.Raise(new PlayerHealthChangedEvent(MaxHealth, CurrentHealth));
        }

        public override void TakeDamage(int damage, Vector2 hitPosition)
        {
            base.TakeDamage(damage, hitPosition);
            
            Bus<PlayerHealthChangedEvent>.Raise(new PlayerHealthChangedEvent(MaxHealth, CurrentHealth));
        }

        public void Heal(int amount)
        {
            CurrentHealth = Mathf.Clamp(CurrentHealth + amount, 0, MaxHealth);
            
            Bus<PlayerHealthChangedEvent>.Raise(new PlayerHealthChangedEvent(MaxHealth, CurrentHealth));
        }
    }
}