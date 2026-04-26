using Code.Core.EventBus;

namespace Code.HN.Events
{
    public struct WeaponChangeEvent : IEvent
    {
        public string WeaponName { get; private set; }
        
        public WeaponChangeEvent(string weaponName)
        {
            WeaponName = weaponName;
        }
    }
}