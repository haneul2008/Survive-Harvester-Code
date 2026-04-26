using System;
using Code.Core.EventBus;
using Code.HN.Events;
using Code.HN.Events.WeaponInfoUIPopU;
using Code.HN.Weapons;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace Code.HN.UI
{
    public class WeaponInfoUI : MonoBehaviour
    {
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private TextMeshProUGUI weaponName;
        [SerializeField] private Image icon;
        [SerializeField] private TextMeshProUGUI attackDesc;
        [SerializeField] private TextMeshProUGUI skillDesc;
        [SerializeField] private float hideX;
        [SerializeField] private float activeX;
        [SerializeField] private float duration;

        private RectTransform _rectTrm;
        private WeaponDataSO _currentWeapon;
        
        private void Awake()
        {
            _rectTrm = transform as RectTransform;
            _rectTrm.anchoredPosition = new Vector2(hideX, 0);

            Bus<WeaponInfoUIPopUpEvent>.OnEvent += HandlePopUp;
            Bus<WeaponChangeEvent>.OnEvent += _ => Disable();
        }

        private void OnDestroy()
        {
            Bus<WeaponInfoUIPopUpEvent>.OnEvent -= HandlePopUp;
            Bus<WeaponChangeEvent>.OnEvent += _ => Disable();
        }

        private void HandlePopUp(WeaponInfoUIPopUpEvent evt)
        {
            if (evt.IsActive)
            {
                _currentWeapon = evt.WeaponData;
                Enable();
            }
            else
                Disable();
        }

        private void Enable()
        {
            canvasGroup.alpha = 1;
            
            weaponName.SetText(_currentWeapon.displayName);
            icon.sprite = _currentWeapon.icon;
            attackDesc.SetText(_currentWeapon.passiveDescription);
            skillDesc.SetText(_currentWeapon.activeSkillDescription);
            
            _rectTrm.DOAnchorPosX(activeX, duration);
        }

        public void Disable()
        {
            _rectTrm.DOAnchorPosX(hideX, duration).OnComplete(() => canvasGroup.alpha = 0);
        }
    }
}