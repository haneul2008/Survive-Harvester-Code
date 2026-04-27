using System;
using System.Collections.Generic;
using Code.Core.EventBus;
using Code.Core.GameEvents;
using Code.HN.Events;
using Code.HN.Players;
using Code.HN.Weapons;
using Code.HN.Weapons.Upgrades;
using Code.San232.ResourceSystem;
using DG.Tweening;
using GondrLib.Dependencies;
using GondrLib.ObjectPool.RunTime;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

namespace Code.HN.UI
{
    public class WeaponUpgradeUI : MonoBehaviour
    {
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private TextMeshProUGUI weaponNameText;
        [SerializeField] private float hideX;
        [SerializeField] private float activeX;
        [SerializeField] private float duration;
        [SerializeField] private PoolItemSO infoUIItem;
        [SerializeField] private Sprite maxIcon;
        [SerializeField] private Transform resourceTrm;
        [SerializeField] private Transform contentTrm;
        [SerializeField] private GameObject upgradeBtn;
        [SerializeField] private Image weaponIcon;

        [SerializeField] private Image background;
        [SerializeField] private Color statColor;
        [SerializeField] private Color specialColor;

        [Inject] private UpgradeManager _upgradeManager;
        [Inject] private ResourceManager _resourceManager;
        [Inject] private PoolManagerMono _poolManager;
        [Inject] private Player _player;

        private PlayerWeaponHolder _weaponHolder;
        private UpgradeListSO _currentInfo;
        private RectTransform _rectTrm;
        private readonly List<WeaponUpgradeInfoUI> _infoUIs = new List<WeaponUpgradeInfoUI>();
        private UpgradeType _upgradeType;

        private void Awake()
        {
            _rectTrm = transform as RectTransform;
            _rectTrm.anchoredPosition = new Vector2(hideX, 0);
            canvasGroup.alpha = 0;
            Bus<WeaponUpgradePopUpEvent>.OnEvent += HandlePopUpUI;
            Bus<NightStartEvent>.OnEvent += HandleNightStart;
        }

        private void Start()
        {
            _weaponHolder = _player.GetCompo<PlayerWeaponHolder>();
        }

        private void OnDestroy()
        {
            Bus<WeaponUpgradePopUpEvent>.OnEvent -= HandlePopUpUI;
            Bus<NightStartEvent>.OnEvent -= HandleNightStart;
        }

        private void HandleNightStart(NightStartEvent evt) => Disable();

        private void HandlePopUpUI(WeaponUpgradePopUpEvent evt)
        {
            if (evt.IsActive)
                Enable(evt.UpgradeType);
            else
                Disable();
        }

        private void Enable(UpgradeType upgradeType)
        {
            _upgradeType = upgradeType;

            ClearInfoUI();

            background.color = upgradeType == UpgradeType.Stat ? statColor : specialColor;
            canvasGroup.alpha = 1;
            _rectTrm.DOAnchorPosX(activeX, duration);

            SetInfo();
        }

        private void Disable()
        {
            _rectTrm.DOAnchorPosX(hideX, duration).OnComplete(() => canvasGroup.alpha = 0);

            ClearInfoUI();
        }

        private void ClearInfoUI()
        {
            foreach (WeaponUpgradeInfoUI infoUI in _infoUIs)
                infoUI.GoToPool();

            _infoUIs.Clear();
        }

        public void OnUpgradeBtnClick()
        {
            if(_weaponHolder.CurrentWeapon == null) return;
            
            foreach (NeedResource needResource in _currentInfo.needResources)
            {
                if (_resourceManager.HasResource(needResource.targetResource, needResource.amount) == false)
                    return;
            }
            
            _upgradeManager.Upgrade(_upgradeType, _weaponHolder.CurrentWeapon);
            SetInfo();
        }
        
        public void OnCloseBtnClick() => Disable();

        private void SetInfo()
        {
            if (_weaponHolder.CurrentWeapon == null) return;

            ClearInfoUI();
            
            weaponIcon.sprite = _weaponHolder.CurrentWeapon.WeaponData.icon;
            
            weaponNameText.SetText(_weaponHolder.CurrentWeapon.WeaponData.displayName);
            _currentInfo = _upgradeManager.GetNextUpgradeInfo(_upgradeType, _weaponHolder.CurrentWeapon.WeaponData);

            bool isMax = _currentInfo == null;

            upgradeBtn.SetActive(!isMax);

            if (isMax)
            {
                WeaponUpgradeInfoUI infoUI = _poolManager.Pop<WeaponUpgradeInfoUI>(infoUIItem);
                infoUI.transform.SetParent(contentTrm);
                infoUI.SetUI(maxIcon, "무기가 만렙입니다.");
                _infoUIs.Add(infoUI);
                return;
            }

            foreach (UpgradeSO info in _currentInfo.upgrades)
            {
                WeaponUpgradeInfoUI infoUI = _poolManager.Pop<WeaponUpgradeInfoUI>(infoUIItem);
                infoUI.transform.SetParent(contentTrm);
                infoUI.SetUI(info.upgradeIcon, info.upgradeDesc);
                _infoUIs.Add(infoUI);
            }

            foreach (NeedResource resource in _currentInfo.needResources)
            {
                WeaponUpgradeInfoUI infoUI = _poolManager.Pop<WeaponUpgradeInfoUI>(infoUIItem);
                infoUI.transform.SetParent(resourceTrm);
                infoUI.SetUI(resource.resourceSprite, $"x {resource.amount}");
                _infoUIs.Add(infoUI);
            }
        }
    }
}