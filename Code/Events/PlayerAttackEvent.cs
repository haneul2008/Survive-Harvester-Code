using Code.Core.EventBus;

namespace Code.HN.Events
{
    public struct PlayerAttackEvent : IEvent
    {
        public float Cooldown { get; private set; }

        public PlayerAttackEvent(float cooldown)
        {
            Cooldown = cooldown;
        }
    }
}