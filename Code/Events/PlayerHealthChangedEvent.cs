using Code.Core.EventBus;

namespace Code.HN.Events
{
    public struct PlayerHealthChangedEvent : IEvent
    {
        public int MaxHealth { get; private set; }
        public int CurrentHealth { get; private set; }
        
        public PlayerHealthChangedEvent(int maxHealth, int currentHealth)
        {
            MaxHealth = maxHealth;
            CurrentHealth = currentHealth;
        }
    }
}