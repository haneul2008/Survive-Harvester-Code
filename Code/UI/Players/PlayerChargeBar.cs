using System;
using Code.Core.EventBus;
using Code.HN.Events;
using Code.HN.Weapons;
using UnityEngine;

namespace Code.HN.UI.Players
{
    public class PlayerChargeBar : MonoBehaviour
    {
        [SerializeField] private WeaponDataSO targetWeapon;
        [SerializeField] private Transform fillTrm;
        
        private void Awake()
        {
            Bus<PlayerBatChargeEvent>.OnEvent += HandleChargeBar;
            Bus<WeaponChangeEvent>.OnEvent += HandleWeaponChange;
            
            gameObject.SetActive(false);
        }

        private void OnDestroy()
        {
            Bus<PlayerBatChargeEvent>.OnEvent -= HandleChargeBar;
            Bus<WeaponChangeEvent>.OnEvent -= HandleWeaponChange;
        }

        private void HandleWeaponChange(WeaponChangeEvent evt)
        {
            gameObject.SetActive(evt.WeaponName == targetWeapon.weaponName);
        }

        private void HandleChargeBar(PlayerBatChargeEvent evt)
        {
            fillTrm.localScale = new Vector3(1, evt.NormalizedTime, 1);
        }
    }
}