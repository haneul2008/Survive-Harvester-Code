using Code.Core.EventBus;
using Code.HN.Weapons;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Code.HN.Events.WeaponInfoUIPopU
{
    public struct WeaponInfoUIPopUpEvent : IEvent
    {
        public WeaponDataSO WeaponData { get; private set; }
        public bool IsActive { get; private set; }

        public WeaponInfoUIPopUpEvent(WeaponDataSO weaponData, bool isActive)
        {
            WeaponData = weaponData;
            IsActive = isActive;
        }
    }
}