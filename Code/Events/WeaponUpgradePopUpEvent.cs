using Code.Core.EventBus;
using Code.HN.Weapons.Upgrades;

namespace Code.HN.Events
{
    public struct WeaponUpgradePopUpEvent : IEvent
    {
        public bool IsActive { get; private set; }
        public UpgradeType UpgradeType { get; private set; }
        
        public WeaponUpgradePopUpEvent(bool isActive, UpgradeType upgradeType)
        {
            IsActive = isActive;
            UpgradeType = upgradeType;
        }
    }
}