using Code.Core.EventBus;

namespace Code.HN.Events
{
    public struct PlayerBatChargeEvent : IEvent
    {
        public float NormalizedTime { get; private set; }
        
        public PlayerBatChargeEvent(float normalizedTime)
        {
            NormalizedTime = normalizedTime;
        }
    }
}