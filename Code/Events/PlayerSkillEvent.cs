using Code.Core.EventBus;

namespace Code.HN.Events
{
    public struct PlayerSkillEvent : IEvent
    {
        public float Cooldown { get; private set; }

        public PlayerSkillEvent(float cooldown)
        {
            Cooldown = cooldown;
        }
    }
}